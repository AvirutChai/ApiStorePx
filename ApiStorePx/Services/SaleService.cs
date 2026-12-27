using ApiStorePx.Data;
using ApiStorePx.DTOs.Checkout;
using ApiStorePx.Models;
using ApiStorePx.Response;
using ApiStorePx.Services.IServices;
using Microsoft.EntityFrameworkCore;

namespace ApiStorePx.Services
{
    public class SaleService : ISaleService
    {
        private readonly DataContext _context;

        public SaleService(DataContext context)
        {
            _context = context;
        }

        public async Task<List<SaleResponseDto>> GetAllAsync()
        {
            var sales = await _context.Sales
                .AsNoTracking()
                .Include(x => x.Items)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

            return sales.Select(ToResponse).ToList();
        }

        public async Task<SaleResponseDto> Checkout(CheckoutDto dto)
        {
            if (dto.Items == null || dto.Items.Count == 0)
            {
                throw new Exception("ไม่มีสินค้าในตะกร้า");
            }

            //ถ้าในการทำ Checkout ถ้ามีส่วนไหนผิดพลาดจะทำการ Rollback ไม่ให้มีข้อมูลค้าง
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // รวมสินค้าที่ ProductId ซ้ำกัน
                var items = dto.Items
               .GroupBy(x => x.ProductId)
               .Select(x => new
               {
                   ProductId = x.Key,
                   Qty = x.Sum(y => y.Qty)
               })
               .ToList();

                //foreach (var item in items)
                //{
                //    if (item.Qty <= 0)
                //    {
                //        throw new Exception("จำนวนสินค้าต้องมากกว่า 0");
                //    }

                //    var productIds = items
                //    .Select(x => x.ProductId)
                //    .ToList();

                //    var products = await _context.Products
                //   .Where(x => productIds.Contains(x.Id))
                //   .ToListAsync();

                //    var sale = new Sale
                //    {
                //        Id = GenerateBillNumber(),
                //        CreatedAt = DateTime.UtcNow,
                //        PaymentMethod = dto.PaymentMethod
                //    };

                //    decimal total = 0;
                //    decimal cost = 0;

                //    foreach (var item in items)
                //    {
                //        var result =
                //            products.First(
                //                x => x.Id == item.ProductId
                //            );

                //        // Snapshot
                //        var sellPrice =
                //            result.SellPrice;

                //        var unitCost =
                //            result.AvgCost;

                //        var itemTotal =
                //            sellPrice * item.Qty;

                //        var itemCost =
                //            unitCost * item.Qty;

                //        total += itemTotal;

                //        cost += itemCost;

                //        // ตัด Stock
                //        result.Stock -= item.Qty;

                //        var saleItem = new SaleItem
                //        {
                //            SaleId = sale.Id,

                //            ProductId =
                //                result.Id,

                //            Name =
                //                result.Name,

                //            Quantity =
                //                item.Qty,

                //            SellPrice =
                //                sellPrice,

                //            UnitCost =
                //                unitCost
                //        };

                //        sale.Items.Add(saleItem);
                //    }
                //    sale.Total = Math.Round(total, 2);

                //    sale.Cost =
                //        Math.Round(cost, 2);

                //    sale.Profit =
                //        Math.Round(
                //            total - cost,
                //            2
                //        );

                //    _context.Sales.Add(sale);

                //    await _context.SaveChangesAsync();

                //    await transaction.CommitAsync();

                //    return sale;
                //}

                // ตรวจสอบจำนวนสินค้า
                foreach (var item in items)
                {
                    if (item.Qty <= 0)
                    {
                        throw new Exception("จำนวนสินค้าต้องมากกว่า 0");
                    }
                }

                // ดึงสินค้าจาก Database
                var productIds = items
                    .Select(x => x.ProductId)
                    .ToList();

                var products = await _context.Products
                    .Where(x => productIds.Contains(x.Id))
                    .ToListAsync();

                // สร้างบิล 1 ใบ
                var sale = new Sale
                {
                    Id = GenerateBillNumber(),
                    CreatedAt = DateTime.UtcNow,
                    PaymentMethod = dto.PaymentMethod
                };

                decimal total = 0;
                decimal cost = 0;

                // วนสินค้าในตะกร้า
                foreach (var item in items)
                {
                    var product = products
                        .FirstOrDefault(x => x.Id == item.ProductId);

                    if (product == null)
                    {
                        throw new Exception("ไม่พบสินค้า");
                    }

                    if (product.Stock < item.Qty)
                    {
                        throw new Exception(
                            $"สินค้า {product.Name} มี Stock ไม่พอ"
                        );
                    }

                    // Snapshot ราคา ณ เวลาขาย
                    var sellPrice = product.SellPrice;
                    var unitCost = product.AvgCost;

                    var itemTotal = sellPrice * item.Qty;
                    var itemCost = unitCost * item.Qty;

                    total += itemTotal;
                    cost += itemCost;

                    // ตัด Stock
                    product.Stock -= item.Qty;

                    // บันทึกรายการสินค้าในบิล
                    var saleItem = new SaleItem
                    {
                        Id = Guid.NewGuid().ToString(),
                        SaleId = sale.Id,
                        ProductId = product.Id,
                        Name = product.Name,
                        Quantity = item.Qty,
                        SellPrice = sellPrice,
                        UnitCost = unitCost
                    };

                    sale.Items.Add(saleItem);
                }

                // สรุปยอดบิล
                sale.Total = Math.Round(total, 2);
                sale.Cost = Math.Round(cost, 2);
                sale.Profit = Math.Round(total - cost, 2);

                // บันทึกบิล
                _context.Sales.Add(sale);

                await _context.SaveChangesAsync();

                // ยืนยัน Transaction
                await transaction.CommitAsync();

                return ToResponse(sale);
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private static SaleResponseDto ToResponse(Sale sale)
        {
            return new SaleResponseDto
            {
                Id = sale.Id,
                // SQL Server ไม่เก็บว่าเป็นเวลา UTC ต้องระบุเอง ไม่งั้นหน้าเว็บแสดงวันที่ผิด
                CreatedAt = DateTime.SpecifyKind(sale.CreatedAt, DateTimeKind.Utc),
                PaymentMethod = sale.PaymentMethod,
                Total = sale.Total,
                Cost = sale.Cost,
                Profit = sale.Profit,
                Items = sale.Items.Select(x => new SaleItemResponseDto
                {
                    ProductId = x.ProductId,
                    Name = x.Name,
                    Qty = x.Quantity,
                    SellPrice = x.SellPrice,
                    UnitCost = x.UnitCost
                }).ToList()
            };
        }

        private string GenerateBillNumber()
        {
            return
                $"B{DateTime.UtcNow:yyyyMMddHHmmssfff}";
        }
    }
}
