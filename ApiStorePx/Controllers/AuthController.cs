using ApiStorePx.DTOs.Auth;
using ApiStorePx.Models;
using ApiStorePx.Services;
using ApiStorePx.Services.IServices;
using Microsoft.AspNetCore.Authentication.BearerToken;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ApiStorePx.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpGet("CanRegister")]
        public async Task<IActionResult> CanRegister()
        {
            return Ok(await _authService.CanRegisterAsync());
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            // มีบัญชีแรกแล้ว ต้องให้คนที่เข้าสู่ระบบแล้วเป็นคนเพิ่มบัญชี
            var isLoggedIn = User.Identity?.IsAuthenticated == true;
            if (!isLoggedIn && !await _authService.CanRegisterAsync())
            {
                return Unauthorized("ปิดรับสมัครแล้ว กรุณาให้ผู้ที่มีบัญชีเพิ่มผู้ใช้ให้");
            }

            try
            {
                await _authService.RegisterAsync(dto);
                return Ok(new { message = "สมัครสมาชิกสำเร็จ" });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _authService.LoginAsync(dto);
            if (user == null)
            {
                return Unauthorized("ชื่อผู้ใช้หรือรหัสผ่านไม่ถูกต้อง");
            }

            return CreateToken(user);
        }

        [Authorize]
        [HttpPost("ChangePassword")]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto dto)
        {
            try
            {
                // token เดิมใช้ไม่ได้แล้ว จึงส่งอันใหม่กลับไปให้
                return CreateToken(await _authService.ChangePasswordAsync(AuthService.GetUserId(User), dto));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        private SignInResult CreateToken(User user)
        {
            var identity = new ClaimsIdentity(
                AuthService.CreateClaims(user),
                BearerTokenDefaults.AuthenticationScheme);

            // ASP.NET สร้าง accessToken แล้วส่งกลับให้เอง
            return SignIn(new ClaimsPrincipal(identity), BearerTokenDefaults.AuthenticationScheme);
        }
    }
}
