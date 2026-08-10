using Lumel_Backend.Service;
using Microsoft.AspNetCore.Mvc;


namespace Lumel_Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RevenueCalculationsController : ControllerBase
    {
        private readonly IRevenueCalculationService _revenueCalculationService;
        public RevenueCalculationsController(IRevenueCalculationService revenueCalculationService)
        {
           _revenueCalculationService = revenueCalculationService;
        }

        [HttpGet("total-revenue")]
        public async Task<ActionResult<decimal>> GetTotalRevenue(DateTime startDate, DateTime endDate)
        {
            var totalRevenue = await _revenueCalculationService.CalculateTotalRevenue(startDate, endDate);
            return Ok(totalRevenue);
        }

        [HttpGet("total-revenue-by-product")]
        public async Task<ActionResult<decimal>> GetTotalRevenueByProduct(DateTime startDate, DateTime endDate, int productId)
        {
            var totalRevenue = await _revenueCalculationService.CalculateTotalRevenueByProduct(startDate, endDate, productId);
            return Ok(totalRevenue);
        }

        [HttpGet("total-revenue-by-category")]
        public async Task<ActionResult<decimal>> GetTotalRevenueByCategory(DateTime startDate, DateTime endDate, int categoryId)
        {
            var totalRevenue = await _revenueCalculationService.CalculateTotalRevenueByCategory(startDate, endDate, categoryId);
            return Ok(totalRevenue);
        }

        [HttpGet("total-revenue-by-region")]
        public async Task<ActionResult<decimal>> GetTotalRevenueByRegion(DateTime startDate, DateTime endDate, int regionId)
        {
            var totalRevenue = await _revenueCalculationService.CalculateTotalRevenueByRegion(startDate, endDate, regionId);
            return Ok(totalRevenue);
        }
    }
}
