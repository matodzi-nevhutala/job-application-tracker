using System.Text;
using JobTracker.Data;
using JobTracker.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// The database (Step 5).
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// STEP 10 - LOGIN (JWT) SETUP
// Register our token service: "when someone asks for ITokenService, give them a TokenService".
builder.Services.AddScoped<ITokenService, TokenService>();

// Read the secret key (from user-secrets). Stop immediately with a clear message if it's missing.
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("Jwt:Key is missing. Set it with: dotnet user-secrets set \"Jwt:Key\" \"<long random text>\"");

// Tell ASP.NET Core how to CHECK the token on every incoming request.
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],
            ValidateLifetime = true,            // reject expired tokens
            ValidateIssuerSigningKey = true,    // reject tokens not signed with OUR key
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(); // the test page at /scalar
}

app.UseHttpsRedirection();

// ORDER MATTERS: first work out WHO you are (Authentication),
// then decide WHAT you may do (Authorization).
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();