using AirlineAdmin.Aircraft.API.DAL;
using AirlineAdmin.Aircraft.API.Repositories;
using AirlineAdmin.Aircraft.API.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.AddServiceDefaults();

builder.Services.AddDbContextPool<AircraftDbContext>(options =>
    options.UseMongoDB(
        builder.Configuration.GetConnectionString("aircraftDb")!,
        "aircraftDb"));


builder.Services.AddScoped<IAircraftRepository, AircraftRepository>();
builder.Services.AddHostedService<AircraftImporterBackgroundService>();

builder.Services.AddControllers();


var app = builder.Build();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();