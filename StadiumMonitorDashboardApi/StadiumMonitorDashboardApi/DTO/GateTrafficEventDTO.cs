namespace StadiumMonitorDashboardApi.DTO

{
    public class GateTrafficEventDTO
    {

        public int Id { get; set; }
        [Required]
        public string Gate { get; set; } = default!;
        public DateTime Timestamp { get; set; }
        public int NumberOfPeople { get; set; }
        [Required]
        public string Type { get; set; } = default!;

    }
}
