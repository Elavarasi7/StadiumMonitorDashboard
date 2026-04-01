/*FULLY EVENT DRIVEN - USE THE BELOW KAFKA CONSUMER TO READ THE MESSAGES POSTED TO THE KAKFA TOPIC*/

/*namespace StadiumMonitorDashboardApi.Infrastructure
{

    public class GateEventConsumer(IServiceScopeFactory scopeFactory) : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory = scopeFactory;

        protected override Task ExecuteAsync(CancellationToken stoppingToken)
        {
            Console.WriteLine("GateEventConsumer started");
            return Task.Run(() =>
            {
                var config = new ConsumerConfig
                {
                    BootstrapServers = "localhost:9092",
                    GroupId = "gate-events-consumer",
                    AutoOffsetReset = AutoOffsetReset.Earliest
                };

                using var consumer =
                    new ConsumerBuilder<string, string>(config).Build();

                consumer.Subscribe("gate-events");

                while (!stoppingToken.IsCancellationRequested)
                {
                    var result = consumer.Consume(stoppingToken);
                    Console.WriteLine($"Kafka message received: {result.Message.Value}");
                    var domainEvent =
                        JsonSerializer.Deserialize<GateKafkaEvents>(result.Message.Value);

                    using var scope = _scopeFactory.CreateScope();
                    var db = scope.ServiceProvider.GetRequiredService<StadiumDBContext>();

                    db.GateEvents.Add(new GateTrafficEventDTO
                    {
                        Gate = domainEvent!.Gate,
                        Type = domainEvent.Type,
                        NumberOfPeople = domainEvent.NumberOfPeople,
                        Timestamp = domainEvent.Timestamp
                    });

                    Console.WriteLine("Writing event to DB...");
                    db.SaveChanges();
                }
            }, stoppingToken);
        }
    }
}*/
