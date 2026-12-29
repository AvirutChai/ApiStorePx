using ApiStorePx.DTOs.Auth;
using ApiStorePx.Models;
using System.Security.Claims;

namespace ApiStorePx.Services.IServices
{
    public interface IAuthService
    {
        /// <summary>สมัครเองได้เฉพาะตอนที่ยังไม่มีบัญชีในระบบ</summary>
        Task<bool> CanRegisterAsync();

        Task RegisterAsync(RegisterDto dto);

        /// <summary>คืนค่า null เมื่อชื่อผู้ใช้หรือรหัสผ่านไม่ถูกต้อง</summary>
        Task<User?> LoginAsync(LoginDto dto);

        Task<User> ChangePasswordAsync(int userId, ChangePasswordDto dto);

        /// <summary>เป็น false เมื่อบัญชีถูกลบ หรือเปลี่ยนรหัสผ่านหลังเข้าสู่ระบบ</summary>
        Task<bool> IsSessionValidAsync(ClaimsPrincipal principal);
    }
}
