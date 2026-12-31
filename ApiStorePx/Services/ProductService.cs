using ApiStorePx.Data;
using ApiStorePx.DTOs.Product;
using ApiStorePx.Models;
using ApiStorePx.Services.IServices;
using Microsoft.EntityFrameworkCore;

namespace ApiStorePx.Services
{
    public class ProductService : IProductService
    {
        private readonly DataContext _context;
        private readonly IImageService _imageService;

        public ProductService(DataContext context, IImageService imageService)
        {
            _context = context;
            _imageService = imageService;
        }

        public async Task<List<Product>> GetAllAsync()
        {
            return await _context.Products.OrderBy(x => x.Name).ToListAsync();
        }

        public async Task<Product> GetByIdAsync(int id)
        {
            var product = await _context.Products.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

            if(product == null)
            {
                return null;
            }
            return product;
        }


        public async Task<Product> CreateAsync(CreateProductDto dto)
        {
            var categoryCheck = await _context.Categorys.AsNoTracking().FirstOrDefaultAsync(x=>x.Id == dto.
            CategoryId);

            if(categoryCheck == null)
            {
                throw new ArgumentException("ไม่พบประเภทสินค้านี้");
            }

            var imageUrl = dto.Image == null ? null : await _imageService.SaveProductImageAsync(dto.Image);

            var product = new Product
            {
                Name = dto.Name,
                CategoryId = dto.CategoryId,
                SellPrice = dto.SellPrice,
                ImageUrl = imageUrl,
                Stock = 0,
                AvgCost = 0
            };

            try
            {
                _context.Products.Add(product);
                await _context.SaveChangesAsync();
            }
            catch
            {
                // บันทึกสินค้าไม่สำเร็จ ไม่ต้องเก็บรูปไว้
                _imageService.Delete(imageUrl);
                throw;
            }
            return product;
        }

        public async Task<Product?> UpdateAsync(int id, UpdateProductDto dto)
        {
            var product = await _context.Products.FirstOrDefaultAsync(x => x.Id == id);
            if (product == null)
            {
                return null;
            }
            product.Name = dto.Name;
            product.CategoryId = dto.CategoryId;
            product.SellPrice = dto.SellPrice;
            product.UpdateAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return product;
        }


        public async Task DecreaseStockAsync(int id, DecreaseStockDto dto)
        {
            if (dto.Qty <= 0)
                throw new ArgumentException("จำนวนที่ลดต้องมากกว่า 0");

            // เช็กสต็อกและลดในคำสั่งเดียว กันสต็อกติดลบเมื่อมีคนขายพร้อมกัน
            var updated = await _context.Products
                .Where(x => x.Id == id && x.Stock >= dto.Qty)
                .ExecuteUpdateAsync(x => x
                    .SetProperty(p => p.Stock, p => p.Stock - dto.Qty)
                    .SetProperty(p => p.UpdateAt, DateTime.UtcNow));

            if (updated == 0)
                throw new ArgumentException("ไม่พบสินค้า หรือสต็อกไม่พอ");
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var product = _context.Products.FirstOrDefault(x => x.Id == id);
            if (product == null)
            {
                return false;
            }

            _context.Products.Remove(product);

            await _context.SaveChangesAsync();
            _imageService.Delete(product.ImageUrl);
            return true;
        }

    }
}
