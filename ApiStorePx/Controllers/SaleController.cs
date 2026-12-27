using ApiStorePx.DTOs.Checkout;
using ApiStorePx.Services.IServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiStorePx.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class SaleController : ControllerBase
    {
        private readonly ISaleService _saleService;

        public SaleController(ISaleService saleService)
        {
            _saleService = saleService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllSales()
        {
            return Ok(await _saleService.GetAllAsync());
        }

        [HttpPost]
        public async Task<IActionResult> CheckOut(CheckoutDto dto)
        {
            try
            {
                var sale = await _saleService.Checkout(dto);
                return Ok(new
                {
                    message = "Checkout สำเร็จ",
                    saleId = sale.Id,
                    total = sale.Total,
                    cost = sale.Cost,
                    profit = sale.Profit,
                    paymentMethod =
                    sale.PaymentMethod,
                    items = sale.Items
                });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
