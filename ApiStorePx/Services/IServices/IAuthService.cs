using ApiStorePx.DTOs.Auth;
using ApiStorePx.Models;

namespace ApiStorePx.Services.IServices
{
    public interface IAuthService
    {
        /// <summary>สมัครเองได้เฉพาะตอนที่ยังไม่มีบัญชีในระบบ</summary>
        Task<bool> CanRegisterAsync();

        Task RegisterAsync(RegisterDto dto);

        /// <summary>คืนค่า null เมื่อชื่อผู้ใช้หรือรหัสผ่านไม่ถูกต้อง</summary>
        Task<User?> LoginAsync(LoginDto dto);
    }
}
