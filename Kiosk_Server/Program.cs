using Kiosk_Server.Data;
using Microsoft.EntityFrameworkCore;
using Kiosk_Server.Services;

var builder = WebApplication.CreateBuilder(args);



builder.Services.AddControllers();

builder.Services.AddOpenApi();

var connectionString = builder.Configuration.GetConnectionString("KioskDb");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySQL(connectionString!));

builder.Services.AddScoped<IMenuService, MenuService>();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<IOrderService, OrderService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Kiosk_Server"));
}

app.UseAuthorization();

app.MapControllers();

app.Run();
