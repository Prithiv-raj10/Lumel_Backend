namespace Lumel_Backend.Service
{
    public interface IRevenueCalculationService
    {
        Task UpdateFromCsv();

        Task<decimal> CalculateTotalRevenue(DateTime startDate , DateTime endDate);
        Task<decimal> CalculateTotalRevenueByProduct(DateTime startDate, DateTime endDate, int productId);
        Task<decimal> CalculateTotalRevenueByCategory(DateTime startDate, DateTime endDate, int categoryId);
        Task<decimal> CalculateTotalRevenueByRegion(DateTime startDate, DateTime endDate, int regionId);
    }
}
