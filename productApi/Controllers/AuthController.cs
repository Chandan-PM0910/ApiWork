using ProductApi.Data;
using ProductApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Serilog;

namespace ProductApi.Controllers;
[Route("api/auth")]
[ApiController]
public class AuthController : ControllerBase
{

    private readonly ILogger<AuthController> _logger;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IJwtService _jwtService;

//Add Constructor
    public AuthController(
        UserManager<ApplicationUser> userManager,
        IJwtService jwtService,ILogger<AuthController> logger)
    {
        _userManager = userManager;
        _jwtService = jwtService;
        _logger=logger;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(
        RegisterDto model)
    {
        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            FirstName = model.FirstName
        };

        var result =
            await _userManager.CreateAsync(
                user,
                model.Password);

        if (!result.Succeeded)
            return BadRequest(result.Errors);

        return Ok();
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(
        LoginDto model)
    {
        

        _logger.LogInformation("LoginData {@Login}",model);
        // throw new Exception("Database Connection Failed");
        var user =
            await _userManager.FindByEmailAsync(
                model.Email);

        if (user == null)
            return Unauthorized();

        var isValid =
            await _userManager.CheckPasswordAsync(
                user,
                model.Password);

        if (!isValid)
            return Unauthorized();

        var accessToken =
            _jwtService.GenerateAccessToken(user);

        var refreshToken =
            _jwtService.GenerateRefreshToken();

        user.RefreshToken = refreshToken;
        user.RefreshTokenExpiryTime =
            DateTime.UtcNow.AddDays(7);

        await _userManager.UpdateAsync(user);

        return Ok(new
        {
            accessToken,
            refreshToken
        });
    }

[HttpPost("refresh")]
public async Task<IActionResult> Refresh(
    RefreshTokenDto dto)
{
    var user =
        _userManager.Users.FirstOrDefault(
            u => u.RefreshToken ==
                 dto.RefreshToken);

    if (user == null)
        return Unauthorized();

    if (user.RefreshTokenExpiryTime <
        DateTime.UtcNow)
        return Unauthorized();

    var accessToken =
        _jwtService.GenerateAccessToken(user);

    var refreshToken =
        _jwtService.GenerateRefreshToken();

    user.RefreshToken = refreshToken;

    await _userManager.UpdateAsync(user);

    return Ok(new
    {
        accessToken,
        refreshToken
    });
}
}