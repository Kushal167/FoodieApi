using System.ComponentModel.DataAnnotations;

namespace FoodieApi.Models;

// data transfer object
public class SignupDto
{
    [Required] public string Name { get; set; } = "";
    [Required, MinLength(3)] public string Username { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, MinLength(6)] public string Password { get; set; } = "";
}

public class LoginDto
{
    // can be the username OR the email
    [Required] public string Identifier { get; set; } = "";
    [Required] public string Password { get; set; } = "";
}