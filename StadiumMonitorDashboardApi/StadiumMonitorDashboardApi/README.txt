KEY FEATURES:
==============

•	POST /events: Stores a new gate event (e.g., entry/exit) with details like gate name, timestamp, number of people, and event type.
•	GET /analytics: Retrieves aggregated analytics (e.g., total people per gate/type) with optional filters for gate, type, and time range.
Technical Details & Packages:
•	.NET 8 Minimal API: Uses the latest .NET minimal API approach for lightweight HTTP endpoints.
•	Entity Framework Core (EF Core): For database access and ORM, configured with SQLite (AddDbContext<StadiumDBContext>(options => options.UseSqlite(...))).
•	Swagger/OpenAPI: For API documentation and testing (AddEndpointsApiExplorer(), AddSwaggerGen()).
•	Dependency Injection: Built-in DI for services like the database context.
•	Database Initialization: Ensures the SQLite database is created at startup.
•	(Commented) Kafka Integration: Code is prepared for Kafka event streaming, but currently commented out.


#HOW TO RUN : 
1. Ensure you have .NET 8 SDK installed on your machine.
2. Clone the repository and navigate to the project directory.
3. Open the terminal and run the following command to restore dependencies and run the application:
   dotnet run
 4. The API will be available at http://localhost:9092 (or the specified port in your configuration).
 5. Use tools like Postman or Swagger UI (http://localhost:9092/swagger) to test the endpoints:
   - POST /events to create new gate events.
   - GET /analytics to retrieve aggregated analytics based on the stored events.
   #Note:
   - Ensure that the SQLite database file is created in the specified location (e.g., "Data Source=stadium.db") and that the application has write permissions to that location.
   - If you want to enable Kafka integration, uncomment the relevant code sections and ensure you have a Kafka broker running and properly configured.

#UNIT TEST CREATED CAN BE EXTENDED FOR OTHER FUNCTIONALITY

#DEPLOYMENT FILES CREATED CAN BE USED TO DEPLOY THE APPLICATION ON ANY CLOUD PROVIDER LIKE AZURE, AWS, GCP ETC.

#LOGGING IMPLEMENTED USING BUILT-IN LOGGING FRAMEWORK OF .NET, CAN BE CONFIGURED TO LOG TO CONSOLE, FILES, OR EXTERNAL LOGGING SERVICES BASED ON REQUIREMENTS.