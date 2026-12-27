using ApiStorePx.Data;
using ApiStorePx.DTOs.Auth;
using ApiStorePx.Models;
using ApiStorePx.Services.IServices;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ApiStorePx.Services
{
    public class AuthService : IAuthService
    {
        private const int MinPasswordLength = 8;

        private readonly DataContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;

        public AuthService(DataContext context, IPasswordHasher<User> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        public async Task<bool> CanRegisterAsync()
        {
            return !await _context.Users.AnyAsync();
        }

        public async Task RegisterAsync(RegisterDto dto)
        {
            var username = dto.Username.Trim();

            if (username.Length == 0 || username.Length > 50)
                throw new ArgumentException("ชื่อผู้ใช้ต้องมี 1-50 ตัวอักษร");

            if (dto.Password.Length < MinPasswordLength)
                throw new ArgumentException($"รหัสผ่านต้องมีอย่างน้อย {MinPasswordLength} ตัวอักษร");

            if (await _context.Users.AnyAsync(x => x.Username == username))
                throw new ArgumentException("ชื่อผู้ใช้นี้ถูกใช้แล้ว");

            var user = new User { Username = username };
            user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }

        public async Task<User?> LoginAsync(LoginDto dto)
        {
            var username = dto.Username.Trim();
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Username == username);
            if (user == null)
            {
                return null;
            }

            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password);
            return result == PasswordVerificationResult.Failed ? null : user;
        }
    }
}
