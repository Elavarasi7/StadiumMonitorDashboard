namespace StadiumMonitorDashboardApi.Models
{
    public record class GateEntryEventRequest

    (
        string Gate,
        DateTime Timestamp,
        int NumberOfPeople,
        string Type
    );


}
