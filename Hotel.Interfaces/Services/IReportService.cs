namespace Hotel.Interfaces.Services;


public interface IReportService
{
    Task<List<(string Label, decimal Total)>> GetRevenueAsync(DateTime from, DateTime to);
    Task<List<(string Name, int Count)>> GetServicesStatsAsync(DateTime from, DateTime to);
    Task<List<(string Name, int Count)>> GetRoomTypesStatsAsync(DateTime from, DateTime to);
}