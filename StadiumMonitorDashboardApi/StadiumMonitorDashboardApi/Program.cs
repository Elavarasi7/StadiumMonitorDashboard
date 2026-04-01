var builder = WebApplication.CreateBuilder(args);

//Database
builder.Services.AddDbContext<StadiumDBContext>(options =>
    options.UseSqlite("Data Source=stadium.db"));

//Kafka
//builder.Services.AddSingleton<IGateEventProducer, GateEventProducer>();
//builder.Services.AddHostedService<GateEventConsumer>();

//Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ===============================
//BUILD APPLICATION
// ===============================
var app = builder.Build();

// ===============================
//DATABASE INITIALIZATION
// ===============================
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<StadiumDBContext>();
    db.Database.EnsureCreated();
}

// ===============================
//MIDDLEWARE
// ===============================
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// ===============================
//ENDPOINTS
// ===============================

//POST: Store sensor event
app.MapPost("/events", async (
    GateEntryEventRequest request,
    StadiumDBContext db) =>
{
    var gateEvent = new GateTrafficEventDTO
    {
        Gate = request.Gate,
        Timestamp = request.Timestamp.ToUniversalTime(),
        NumberOfPeople = request.NumberOfPeople,
        Type = request.Type.ToLower()
    };

    db.GateEvents.Add(gateEvent);
    await db.SaveChangesAsync();

    return Results.Created("/events", gateEvent);
});

// Publish Kafka Event (WRITE SIDE)
//app.MapPost("/events", async (
//    GateEntryEventRequest request,
//    IKafkaProducer producer) =>
//{
//    var evt = new GateKafkaEvents(
//        request.Gate,
//        request.Type.ToLower(),
//        request.NumberOfPeople,
//        request.Timestamp.ToUniversalTime()
//    );

//    await producer.PublishAsync("gate-events", evt);

//    return Results.Accepted();
//});

//GET → READ EVENTS
app.MapGet("/analytics", async (
    string? gate,
    string? type,
    DateTime? startTime,
    DateTime? endTime,
    StadiumDBContext db) =>
{
    var query = db.GateEvents.AsQueryable();

    if (startTime.HasValue)
        query = query.Where(e => e.Timestamp >= startTime.Value);

    if (endTime.HasValue)
        query = query.Where(e => e.Timestamp <= endTime.Value);

    if (!string.IsNullOrWhiteSpace(gate))
        query = query.Where(e => e.Gate == gate);

    if (!string.IsNullOrWhiteSpace(type))
        query = query.Where(e => e.Type == type.ToLower());

    var result = await query
        .GroupBy(e => new { e.Gate, e.Type })
        .Select(g => new GateEntryActivitySummary(
            g.Key.Gate,
            g.Key.Type,
            g.Sum(e => e.NumberOfPeople)
        ))
        .ToListAsync();

    return Results.Ok(result);
});

app.Run();