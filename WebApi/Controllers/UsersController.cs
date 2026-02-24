using BusinessLogic.Interfaces;
using DataAccess.Entities;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    public UsersController(IUserService userService) => _userService = userService;

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] User user, [FromQuery] string password)
    {
        var result = await _userService.RegisterAsync(user, password);
        if (result == null) return BadRequest("Email уже занят");
        return Ok(result);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromQuery] string email, [FromQuery] string password)
    {
        var user = await _userService.LoginAsync(email, password);
        if (user == null) return Unauthorized();
        return Ok(user);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProfile(int id, [FromBody] User user)
    {
        if (id != user.Id) return BadRequest();
        await _userService.UpdateProfileAsync(user);
        return NoContent();
    }

    [HttpPatch("{id}/password")]
    public async Task<IActionResult> ChangePassword(int id, [FromQuery] string newPassword)
    {
        await _userService.ChangePasswordAsync(id, newPassword);
        return NoContent();
    }
}