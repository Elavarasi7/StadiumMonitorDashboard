namespace StadiumMonitorDashboardApi.DTO
{
    public record GateKafkaEvents(
    string Gate,
    string Type,          
    int NumberOfPeople,
    DateTime Timestamp
    );

}
