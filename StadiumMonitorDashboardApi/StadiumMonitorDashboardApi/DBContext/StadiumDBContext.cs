

namespace StadiumMonitorDashboardApi.DBContext
{
    public class StadiumDBContext(DbContextOptions<StadiumDBContext> options) : DbContext(options)
    {
        public DbSet<GateTrafficEventDTO> GateEvents => Set<GateTrafficEventDTO>();
        }
}
