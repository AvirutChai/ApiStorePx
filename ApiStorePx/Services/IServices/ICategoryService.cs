using ApiStorePx.Models;

namespace ApiStorePx.Services.IServices
{
    public interface ICategoryService
    {
        Task<List<Category>> GetAllAsync();
    }
}
