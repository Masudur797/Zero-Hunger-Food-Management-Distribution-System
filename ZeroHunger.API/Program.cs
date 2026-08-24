
using ZeroHunger.BLL.Services;
using ZeroHunger.DAL.Repositories;


using Microsoft.EntityFrameworkCore;

using ZeroHunger.DAL.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();


builder.Services.AddDbContext<ZeroHungerDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);


builder.Services.AddScoped<RestaurantRepository>();
builder.Services.AddScoped<RestaurantService>();


builder.Services.AddScoped<CollectRequestRepository>();
builder.Services.AddScoped<CollectRequestService>();


builder.Services.AddScoped<EmployeeRepository>();
builder.Services.AddScoped<EmployeeService>();


builder.Services.AddScoped<DistributionRepository>();
builder.Services.AddScoped<DistributionService>();

var app = builder.Build();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
