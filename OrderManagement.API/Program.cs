using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using OrderManagement.Data;
using OrderManagement.Data.EntitiesNew;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

#region Service Configuration - Start
// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

Log.Logger = new LoggerConfiguration()
    .WriteTo.File("logs/log.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddDbContext<ValetProductionContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DBContext"),
    providerOptions => providerOptions.EnableRetryOnFailure())
    );

//builder.Services.AddDbContext<OrderDbContext>(options =>
//    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
// Register Swagger generator
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Order Management API",
        Version = "v1",
        Description = "API for managing orders, customers, and products",
        Contact = new OpenApiContact
        {
            Name = "Support Team",
            Email = "support@ordermanagement.com"
        }
    });
});
builder.Services.AddProblemDetails();
#endregion Service Configuration - End

#region Middleware Configuration - Start
var app = builder.Build();
app.UseExceptionHandler();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    //app.UseSwagger();
    //app.UseSwaggerUI(c =>
    //{
    //    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Order Management API v1");
    //    //c.RoutePrefix = string.Empty; // Swagger at root URL
    //});
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();

#endregion Middleware Configuration - End