using KudretCvSite.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;
using System.Linq;

namespace KudretCvSite.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly ITokenService _tokenService;
    private readonly IUnitOfWork _unitOfWork;

    public AuthController(ITokenService tokenService, IUnitOfWork unitOfWork)
    {
        _tokenService = tokenService;
        _unitOfWork = unitOfWork;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        var admin = (await _unitOfWork.Repository<KudretCvSite.Core.Entities.AdminUser>().GetAllAsync())
                    .FirstOrDefault(x => x.Username == loginDto.Username);

        if (admin != null && BCrypt.Net.BCrypt.Verify(loginDto.Password, admin.PasswordHash))
        {
            var token = _tokenService.CreateToken(admin.Username);
            return Ok(new { success = true, data = new { token }, message = "Giriş başarılı." });
        }

        return Unauthorized(new { success = false, message = "Geçersiz kullanıcı adı veya şifre." });
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] LoginDto loginDto)
    {
        var existingUser = (await _unitOfWork.Repository<KudretCvSite.Core.Entities.AdminUser>().GetAllAsync())
                           .FirstOrDefault(x => x.Username == loginDto.Username);
        
        if (existingUser != null)
        {
            return BadRequest(new { success = false, message = "Bu kullanıcı adı zaten alınmış." });
        }

        var adminUser = new KudretCvSite.Core.Entities.AdminUser
        {
            Username = loginDto.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(loginDto.Password)
        };

        await _unitOfWork.Repository<KudretCvSite.Core.Entities.AdminUser>().AddAsync(adminUser);
        await _unitOfWork.CompleteAsync();

        return Ok(new { success = true, message = "Admin kaydı başarıyla oluşturuldu. Artık bu bilgilerle giriş yapabilirsiniz." });
    }
}

public class LoginDto
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
