using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using JobTracker.Data;
using JobTracker.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Controllers, and send/accept the status as words ("Interview") instead of numbers (2).
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// The database.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// CORS: allow our React app (running on port 5173) to call this API from the browser.
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// Our own services ("when someone asks for the interface, give them the real class").
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IJobApplicationService, JobApplicationService>();
builder.Services.AddScoped<IProfileService, ProfileService>();
builder.Services.AddScoped<IAiService, FakeAiService>(); // <- the swap point for a real AI later
builder.Services.AddScoped<IAnalysisService, AnalysisService>();

// STEP 20 - RATE LIMITING
// AI calls cost real money once a real AI is connected, so we cap how often one user can run them.
// Policy "ai": each logged-in user gets a fixed number of analyses per hour.
// Change AiPerHour in appsettings.json ("RateLimits": { "AiPerHour": 10 }) without touching the code.
var aiPerHour = builder.Configuration.GetValue<int?>("RateLimits:AiPerHour") ?? 10;

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    options.AddPolicy("ai", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            // The "partition" decides WHO gets their own counter: the user's id (from their token),
            // or their IP address if for some reason there is no user.
            partitionKey: httpContext.User.FindFirstValue(ClaimTypes.NameIdentifier)
                          ?? httpContext.Connection.RemoteIpAddress?.ToString()
                          ?? "anonymous",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = aiPerHour,
                Window = TimeSpan.FromHours(1),
                QueueLimit = 0 // don't queue extra requests, reject them straight away
            }));

    // A friendly message that our React app shows as it is.
    options.OnRejected = async (context, cancellationToken) =>
    {
        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        await context.HttpContext.Response.WriteAsync(
            "You have reached the hourly limit for AI analyses. Please try again later.",
            cancellationToken);
    };
});

// LOGIN (JWT) SETUP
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

// CORS must come BEFORE authentication.
app.UseCors("Frontend");

// ORDER MATTERS: first work out WHO you are (Authentication)...
app.UseAuthentication();

// ...then count requests per user (the rate limiter needs to know who you are)...
app.UseRateLimiter();

// ...then decide WHAT you may do (Authorization).
app.UseAuthorization();

app.MapControllers();

app.Run();