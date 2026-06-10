using BookingHotel.API.Extensions;
using BookingHotel.Application;
using BookingHotel.Infrastructure;
using BookingHotel.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddWebServices(builder.Configuration);
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await db.Database.MigrateAsync();
    await SeedData.InitializeAsync(db);
}

app.UseMiddleware<BookingHotel.API.Middlewares.ExceptionMiddleware>();
app.UseCors("AllowAll");
app.ConfigurePipeline();

app.Run();
