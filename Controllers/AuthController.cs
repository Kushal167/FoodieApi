using System.IdentityModel.Tokens.Jwt; //building tokens
using System.Security.Claims;  // building tokens
using System.Text;   // converts text to bytes
using FoodieApi.Data;  // gives database and classes
using FoodieApi.Models;  // gives database and classes
using Microsoft.AspNetCore.Mvc;  // controller features
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace FoodieApi.Controllers;

[ApiController]  //auto-validation
[Route("api/auth")]  //base url for all the actions inside this controller
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;   //holds database connection
    private readonly IConfiguration _config;  //holds app's settings(so you can read Jwt:Key)

    public AuthController(AppDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    [HttpPost("signup")]  // /api/auth/signup
public async Task<IActionResult> Signup(SignupDto dto)
{
    var email = dto.Email.Trim().ToLower();
    var username = dto.Username.Trim().ToLower();

    if (await _db.Users.AnyAsync(u => u.Email == email))
        return Conflict(new { message = "Email is already registered" });

    if (await _db.Users.AnyAsync(u => u.Username == username))
        return Conflict(new { message = "Username is already taken" });

    var user = new User
    {
        Name = dto.Name.Trim(),
        Username = username,
        Email = email,
        PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
    };

    _db.Users.Add(user);
    await _db.SaveChangesAsync();

    return Ok(new { token = CreateToken(user), name = user.Name });
}

[HttpPost("login")]   // /api/auth/login
public async Task<IActionResult> Login(LoginDto dto)
{
    // Identifier can be either the username or the email
    var id = dto.Identifier.Trim().ToLower();
    // FirstOrDefault--> first match in database
    var user = await _db.Users.FirstOrDefaultAsync(
        u => u.Email == id || u.Username == id);

    if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
        return Unauthorized(new { message = "Wrong username or password" });

    return Ok(new { token = CreateToken(user), name = user.Name });
}
    private string CreateToken(User user)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));

        var token = new JwtSecurityToken(
            // claims --> info about authenticated users
            claims:
            [
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email)
            ],
            expires: DateTime.UtcNow.AddDays(7),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

        return new JwtSecurityTokenHandler().WriteToken(token);   //jwt string return
        // while create token we put id inside it
    }
}