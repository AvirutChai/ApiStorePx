using ApiStorePx.DTOs.Category;
using ApiStorePx.Models;

namespace ApiStorePx.Services.IServices
{
    public interface ICategoryService
    {
        Task<List<Category>> GetAllAsync();
        Task<Category> CreateCategoryAsync(CreateCategoryDto dto);
        Task<Category> DeleteCategory(int id);
        Task<Category> UpdateCategory(UpdateCategoryDto dto);
    }
}
