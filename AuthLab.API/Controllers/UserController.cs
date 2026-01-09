using AuthLab.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AuthLab.API.Controllers;

[ApiController]
[Route("api/user")]
[Authorize]
public class UserController : ControllerBase
{

[Authorize(Roles = "Admin")]
[HttpGet("profile")]
    public IActionResult Profile()
    {
        // return Ok(new
        // {
        //     message = "You accessed a protected endpoint!",
        //     userId = User.FindFirst("Email")?.Value
        // });

        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    var email = User.FindFirst(ClaimTypes.Email)?.Value;

    return Ok(new
    {
        message = "You accessed a protected endpoint!",
        userId,
        email
    });
    }
}
