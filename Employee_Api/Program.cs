using Employee_Api.Data;
using Employee_Api.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ================================
// 1️⃣ Add DbContext configuration
// ================================
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ================================
// 2️⃣ Add Repository (Dependency Injection)
// ================================
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();

// ================================
// 3️⃣ Add Controller support
// ================================
builder.Services.AddControllers();

// ================================
// 4️⃣ Add Swagger / OpenAPI configuration
// ================================
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Employee API",
        Version = "v1",
        Description = "API documentation for Employee Management System"
    });
});

var app = builder.Build();

// ================================
// 5️⃣ Configure HTTP request pipeline
// ================================
if (app.Environment.IsDevelopment())
{
    // Enable Swagger only in Development environment
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Employee API v1");
        c.RoutePrefix = string.Empty; // Swagger opens at root URL (optional)
    });
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
