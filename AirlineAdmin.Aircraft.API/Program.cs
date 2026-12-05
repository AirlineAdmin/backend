using AirlineAdmin.Aircraft.API.DAL;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.AddServiceDefaults();

builder.Services.AddDbContextPool<AircraftDbContext>(options =>
    options.UseMongoDB(
        builder.Configuration.GetConnectionString("aircraftDb")!,
        "aircraftDb"));

builder.Services.AddControllers();


var app = builder.Build();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();