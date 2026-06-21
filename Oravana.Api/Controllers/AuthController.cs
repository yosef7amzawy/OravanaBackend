using Microsoft.AspNetCore.Mvc;
using Oravana.Application.Common;
using Oravana.Application.DTOs.Auth;
using Oravana.Application.Interfaces;

namespace Oravana.Api.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<string>.Fail("بيانات غير صحيحة"));

        var result = await _authService.LoginAsync(request);

        if (result == null)
            return Unauthorized(ApiResponse<string>.Fail("الإيميل أو كلمة المرور غلط"));

        return Ok(ApiResponse<AuthResponse>.Ok(result, "تم تسجيل الدخول بنجاح"));
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        if (!ModelState.IsValid)
            return BadRequest(ApiResponse<string>.Fail("بيانات غير صحيحة"));

        var result = await _authService.RegisterAsync(request);

        if (result == null)
            return BadRequest(ApiResponse<string>.Fail("الإيميل ده موجود بالفعل"));

        return Ok(ApiResponse<AuthResponse>.Ok(result, "تم إنشاء الحساب بنجاح"));
    }
}