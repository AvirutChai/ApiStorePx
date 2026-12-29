using ApiStorePx.Data;
using ApiStorePx.DTOs.Category;
using ApiStorePx.Models;
using ApiStorePx.Services.IServices;
using Microsoft.EntityFrameworkCore;

namespace ApiStorePx.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly DataContext _context;

        public CategoryService(DataContext context)
        {
            _context = context;
        }

        public async Task<Category> CreateCategoryAsync(CreateCategoryDto dto)
        {
            var category = await _context.Categorys.AnyAsync(x => x.Name == dto.Name);
            if (category)
            {
                throw new ArgumentException("มีชื่อประเภทสินค้านี้อยู่แล้ว");
            }
            var newCategory = new Category
            {
                Name = dto.Name
            };
            _context.Categorys.Add(newCategory);
            await _context.SaveChangesAsync();
            return newCategory = new Category
            {
                Id = newCategory.Id,
                Name = newCategory.Name,
                Create = newCategory.Create,
            };
        }

        public async Task<Category> DeleteCategory(int id)
        {
            var category = await _context.Categorys.FirstOrDefaultAsync(x => x.Id == id);

            var product = await _context.Products.AnyAsync(x => x.CategoryId == id);

            if (category == null)
            {
                throw new ArgumentException("ไม่พบประเภทสินค้านี้");
            }

            if (product)
            {
                throw new ArgumentException("ไม่สามารถลบได้ เพราะมีสินค้าใช้ประเภทนี้อยู่");
            }


            _context.Categorys.Remove(category);
            await _context.SaveChangesAsync();
            return category;
        }

        public async Task<List<Category>> GetAllAsync()
        {
            return await _context.Categorys.OrderBy(x => x.Name).ToListAsync();
        }

        public async Task<Category> UpdateCategory(UpdateCategoryDto dto)
        {
            var category = await _context.Categorys.FirstOrDefaultAsync(x => x.Id == dto.Id);
            if (category == null)
            {
                throw new ArgumentException("ไม่พบประเภทสินค้านี้");
            }

            category.Name = dto.Name;
            category.UpdateAt = DateTime.UtcNow;

            _context.Categorys.Update(category);
            await _context.SaveChangesAsync();
            return category;
        }
    }
}
