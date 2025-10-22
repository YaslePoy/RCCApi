using Mapster;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RCCApi.Models;

namespace RCCApi.Controllers;

[ApiController]
[Route("[controller]")]
public class AuthController(RccContext context) : Controller
{
    [HttpPost]
    public async Task<ActionResult<UserDTO>> Authenticate([FromBody] AuthRequest authRequest)
    {
        if (await context.Users.FirstAsync(i => i.Email == authRequest.Email && i.Password == authRequest.Password) is
            { } user)
        {
            return Ok(user.Adapt<UserDTO>());
        }

        return Unauthorized();
    }

    [HttpPost("register")]
    public async Task<ActionResult<UserDTO>> Authenticate([FromBody] RegisterReqeust data)
    {
        if (await context.Users.AnyAsync(i => i.Email == data.Email))
        {
            return BadRequest("Email already exists");
        }
        
        var user = data.Adapt<User>();
        context.Users.Add(user);
        await context.SaveChangesAsync();
        return Ok(user.Adapt<UserDTO>());
    }
}

public class AuthRequest
{
    public string Email { get; set; }
    public string Password { get; set; }
}

public class RegisterReqeust
{
    public string Username { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public string About { get; set; }
    public string Region { get; set; }
}