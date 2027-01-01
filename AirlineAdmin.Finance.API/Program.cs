using AirlineAdmin.Finance.API.DAL;
using AirlineAdmin.Finance.API.Repositories;
using AirlineAdmin.Finance.API.Services;
using Asp.Versioning;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

// Add service defaults, Aspire client integrations.
builder.AddServiceDefaults();

builder.Services.AddProblemDetails();

builder.AddNpgsqlDbContext<FinanceDbContext>(connectionName:"financeDb");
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

builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();
builder.Services.AddScoped<TransactionService>();


builder.Services.AddControllers();

builder.Services.AddApiVersioning(opt => { opt.ApiVersionReader = new UrlSegmentApiVersionReader(); }
    ).AddMvc();


var app = builder.Build();

// Configure the HTTP request pipeline.
app.UseExceptionHandler();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();



// Apply migrations automatically if in development env
if (Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")!.Equals("Development"))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<FinanceDbContext>();
    if (db.Database.GetPendingMigrations().Any())
    {
        await db.Database.MigrateAsync();
    }
}

app.Run();
