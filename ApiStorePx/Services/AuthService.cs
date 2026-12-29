using ApiStorePx.Data;
using ApiStorePx.DTOs.Auth;
using ApiStorePx.Models;
using ApiStorePx.Services.IServices;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace ApiStorePx.Services
{
    public class AuthService : IAuthService
    {
        private const int MinPasswordLength = 8;
        private const string PasswordStampClaim = "password_stamp";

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

            CheckPasswordLength(dto.Password);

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

        public async Task<User> ChangePasswordAsync(int userId, ChangePasswordDto dto)
        {
            CheckPasswordLength(dto.NewPassword);

            var user = await _context.Users.FirstAsync(x => x.Id == userId);

            var result = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, dto.CurrentPassword);
            if (result == PasswordVerificationResult.Failed)
                throw new ArgumentException("รหัสผ่านปัจจุบันไม่ถูกต้อง");

            user.PasswordHash = _passwordHasher.HashPassword(user, dto.NewPassword);
            await _context.SaveChangesAsync();
            return user;
        }

        public async Task<bool> IsSessionValidAsync(ClaimsPrincipal principal)
        {
            var userId = GetUserId(principal);
            var user = await _context.Users.AsNoTracking().FirstOrDefaultAsync(x => x.Id == userId);
            return user != null && principal.FindFirstValue(PasswordStampClaim) == GetPasswordStamp(user);
        }

        /// <summary>ข้อมูลที่เก็บไว้ใน accessToken</summary>
        public static Claim[] CreateClaims(User user) =>
        [
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(PasswordStampClaim, GetPasswordStamp(user))
        ];

        public static int GetUserId(ClaimsPrincipal principal) =>
            int.Parse(principal.FindFirstValue(ClaimTypes.NameIdentifier)!);

        // เปลี่ยนรหัสผ่านแล้วค่านี้เปลี่ยน token เก่าจึงใช้ไม่ได้
        private static string GetPasswordStamp(User user) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(user.PasswordHash)));

        private static void CheckPasswordLength(string password)
        {
            if (password.Length < MinPasswordLength)
                throw new ArgumentException($"รหัสผ่านต้องมีอย่างน้อย {MinPasswordLength} ตัวอักษร");
        }
    }
}
