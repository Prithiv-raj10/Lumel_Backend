using Lumel_Backend.Database;
using Lumel_Backend.Model;
using Microsoft.EntityFrameworkCore;

namespace Lumel_Backend.Service
{
    public class RevenueCalculationService : IRevenueCalculationService
    {
        private readonly AppDbContext _context;

        public RevenueCalculationService(AppDbContext context)
        {
            _context = context;
        }

        public async Task UpdateFromCsv()
        {

            using var reader = new StreamReader("data.csv"); // Reading data from csv

            reader.ReadLine();

            while (!reader.EndOfStream)
            {
                var line = reader.ReadLine();
                var values = line.Split(',');
                var rawData = new RawData
                {
                    OrderId = int.Parse(values[0]),
                    ProductId = int.Parse(values[1]),
                    CustomerId = int.Parse(values[2]),
                    ProductName = values[3],
                    Category = values[4],
                    Region = values[5],
                    DateOfSale = DateTime.Parse(values[6]),
                    QuantitySold = int.Parse(values[7]),
                    UnitPrice = decimal.Parse(values[8]),
                    Discount = decimal.Parse(values[9]),
                    ShippingCost = decimal.Parse(values[10]),
                    PaymentMethod = values[11],
                    CustomerName = values[12],
                    CustomerEmail = values[13],
                    CustomerAddress = values[14]
                };

                var product = new Product
                {
                    ProductId = rawData.ProductId,
                    Name = rawData.ProductName,
                    Description = rawData.Category,
                    Price = rawData.UnitPrice
                };

                var customer = new Customer
                {
                    CustomerId = rawData.CustomerId,
                    Name = rawData.CustomerName,
                    Email = rawData.CustomerEmail
                };

                var order = new Order
                {
                    OrderId = rawData.OrderId,
                    CustomerId = rawData.CustomerId,
                    Amount = (rawData.UnitPrice * rawData.QuantitySold) - rawData.Discount + rawData.ShippingCost,
                    ProductId = rawData.ProductId,
                    CategoryId = rawData.Category.GetHashCode(),
                    RegionId = rawData.Region.GetHashCode(),
                    OrderDate = rawData.DateOfSale
                };

                await _context.SaveChangesAsync();

            }
        }

        public async Task<decimal> CalculateTotalRevenue(DateTime startDate, DateTime endDate)
        {
            return await _context.Orders
                .Where(o => o.OrderDate >= startDate && o.OrderDate <= endDate)
                .SumAsync(o => o.Amount);
        }

        public async Task<decimal> CalculateTotalRevenueByProduct(DateTime startDate, DateTime endDate, int productId)
        {
            var productExists = await _context.Products.AnyAsync(p => p.ProductId == productId);

            if (!productExists)
            {
                throw new ArgumentException($"Product with ID {productId} does not exist.");
            }

            var totalRevenue = await _context.Orders
                .Where(o => o.OrderDate >= startDate && o.OrderDate <= endDate && o.ProductId == productId)
                .SumAsync(o => o.Amount);
            
            if (totalRevenue == 0)
            {
                throw new ArgumentException($"No revenue found for product ID {productId} in the specified date range.");
            }
            return totalRevenue;
        }

        public async Task<decimal> CalculateTotalRevenueByCategory(DateTime startDate, DateTime endDate, int categoryId)
        {
            var categoryExists = await _context.Orders.AnyAsync(o => o.CategoryId == categoryId);

            if (!categoryExists)
            {
                throw new ArgumentException($"Category ID {categoryId} does not exist.");
            }

            var totalRevenue = await _context.Orders
                .Where(o => o.OrderDate >= startDate && o.OrderDate <= endDate && o.CategoryId == categoryId)
                .SumAsync(o => o.Amount);
            
            if (totalRevenue == 0)
            {
                throw new ArgumentException($"No revenue found for category ID {categoryId} in the specified date range.");
            }
            return totalRevenue;
        }

        public async Task<decimal> CalculateTotalRevenueByRegion(DateTime startDate, DateTime endDate, int regionId)
        {
            if (regionId < 0)
            {
                throw new ArgumentException("Region ID cannot be negative.");
            }

            var regionExists = await _context.Orders.AnyAsync(o => o.RegionId == regionId);

            if (!regionExists)
            {
                throw new ArgumentException($"Region ID {regionId} does not exist.");
            }

            var totalRevenue = await _context.Orders
                .Where(o => o.OrderDate >= startDate && o.OrderDate <= endDate && o.RegionId == regionId)
                .SumAsync(o => o.Amount);
            
            if (totalRevenue == 0)
            {
                throw new ArgumentException($"No revenue found for region ID {regionId} in the specified date range.");
            }
            return totalRevenue;
        }
    }
}
