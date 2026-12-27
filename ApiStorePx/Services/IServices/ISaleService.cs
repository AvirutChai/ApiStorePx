using ApiStorePx.DTOs.Checkout;
using ApiStorePx.Response;

namespace ApiStorePx.Services.IServices
{
    public interface ISaleService
    {
        public Task<List<SaleResponseDto>> GetAllAsync();
        public Task<SaleResponseDto> Checkout(CheckoutDto dto);
    }
}
