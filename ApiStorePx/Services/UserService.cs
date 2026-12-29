using ApiStorePx.Data;
using ApiStorePx.Response;
using ApiStorePx.Services.IServices;
using Microsoft.EntityFrameworkCore;

namespace ApiStorePx.Services
{
    public class UserService : IUserService
    {
        private readonly DataContext _context;

        public UserService(DataContext context)
        {
            _context = context;
        }

        public async Task<List<UserResponseDto>> GetAllAsync(int currentUserId)
        {
            var users = await _context.Users.AsNoTracking().OrderBy(x => x.Username).ToListAsync();

            return users.Select(x => new UserResponseDto
            {
                Id = x.Id,
                Username = x.Username,
                CreatedAt = DateTime.SpecifyKind(x.CreatedAt, DateTimeKind.Utc),
                IsMe = x.Id == currentUserId
            }).ToList();
        }

        public async Task DeleteAsync(int id, int currentUserId)
        {
            // กันไม่ให้เหลือ 0 บัญชี ซึ่งจะทำให้ระบบเปิดรับสมัครอีกครั้ง
            if (id == currentUserId)
                throw new ArgumentException("ลบบัญชีของตัวเองไม่ได้");

            var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == id);
            if (user == null)
                throw new ArgumentException("ไม่พบผู้ใช้");

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
        }
    }
}
