namespace StadiumMonitorDashboardApi.Models
{

    public record GateEntryActivitySummary
    (
        string Gate,
        string Type,
        int NumberOfPeople
    );

}
