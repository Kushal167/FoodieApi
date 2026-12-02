using System.Text;
using FoodieApi.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;


// Starting point of the app
// start app and register everything: controller, swagger, database and JWT checking

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();   // lets the app discover all the endpoints
builder.Services.AddSwaggerGen();  // generates documentation page from them
builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite("Data Source=foodie.db"));
// use Sqlite as database type (registers database)

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
        };
    });
builder.Services.AddAuthorization();

var app = builder.Build();

// own computer ma develop garda enable swagger
if (app.Environment.IsDevelopment())  
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication(); // checks if request have token
app.UseAuthorization();  // checks if person is allowed to access what they are asking for
app.MapControllers();  // connects URL to controllers (eg: /api/auth/login --> Login)
app.Run();   // listens to requests forever