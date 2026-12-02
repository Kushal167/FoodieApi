using System.Security.Claims;
using FoodieApi.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FoodieApi.Controllers;


// returns logged in user's details [to use in profile_page]
[ApiController]  // auto validation
[Route("api/profile")]
[Authorize]   // only logged-in users (with a valid token) can use this
public class ProfileController : ControllerBase
{
    private readonly AppDbContext _db;

    public ProfileController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]   // GET /api/profile
    public async Task<IActionResult> GetProfile()
    {
        // the token says who is asking
        // getting userId from the token
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier)
                    ?? User.FindFirstValue("nameid")
                    ?? User.FindFirstValue("sub");
        // value is string --> jwt Claims store value as String
        if (!int.TryParse(value, out var id))
            return Unauthorized();  

        var user = await _db.Users.FindAsync(id); // SELECT * FROM Users where id=X
        if (user == null)
            return NotFound(new { message = "User not found" });

        return Ok(new
        {
            name = user.Name,
            username = user.Username,
            email = user.Email
        });
    }
}