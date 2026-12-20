using AirlineAdmin.Aircraft.API.DAL;
using AirlineAdmin.Aircraft.API.Repositories;
using AirlineAdmin.Aircraft.API.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.AddServiceDefaults();

builder.Services.AddDbContextPool<AircraftDbContext>(options =>
    options.UseMongoDB(
        builder.Configuration.GetConnectionString("aircraftDb")!,
        "aircraftDb"));


builder.Services.AddScoped<IAircraftRepository, AircraftRepository>();
builder.Services.AddHostedService<AircraftImporterBackgroundService>();


builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(opt =>
{
    opt.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = Environment.GetEnvironmentVariable("USER_API_HTTPS"), // TODO, Ensure correct Aspire env var
        ValidAudience = Environment.GetEnvironmentVariable("ACCESS_TOKEN_AUDIENCE"), // --||-- Change this value as well.
        // IssuerSigningKey TODO, JWKS discovery and such
        RequireSignedTokens = true
    };
    
    // As we store the access token purely in cookies, we have to override where we get it from.
    opt.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            if (context.Request.Cookies.TryGetValue("AirlineAdminAccessToken", out var token))
            {
                context.Token = token;
            }
            return Task.CompletedTask;
        }
    };


});

builder.Services.AddAuthorization();

builder.Services.AddControllers();


var app = builder.Build();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();