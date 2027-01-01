using AirlineAdmin.Lobby.API.DAL;
using AirlineAdmin.Lobby.API.Repositories;
using AirlineAdmin.Lobby.API.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.AddMongoDbContext<LobbyDbContext>(connectionName:"lobbyDb");

builder.Services.AddScoped<ILobbyRepository, LobbyRepository>();
builder.Services.AddScoped<LobbyService>();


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

builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();