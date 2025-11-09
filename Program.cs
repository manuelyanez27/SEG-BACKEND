using Microsoft.EntityFrameworkCore;
using SEG_BACKEND; // Ensure this is included for service collection extensions

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

// Ensure the Microsoft.EntityFrameworkCore.SqlServer package is installed
// If not, install it using the following command:
// dotnet add package Microsoft.EntityFrameworkCore.SqlServer

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowIonic",
        policy =>
        {
            policy.WithOrigins("http://localhost:8100") // origen de tu app Ionic
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Empleados API",
        Version = "v1",
        Description = "API para gestionar empleados"
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        // ?? Aquí indicas explícitamente la ruta del JSON
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Empleados API v1");

        // Opcional: define la ruta base de Swagger UI
        c.RoutePrefix = "swagger"; // URL final: https://localhost:7296/swagger
    });
}

app.UseCors("AllowIonic");
app.UseHttpsRedirection();

app.UseAuthorization();

app.UseMiddleware<ApiKeyMiddleware>();

app.MapControllers();
app.Run();

app.MapControllers();

app.Run();