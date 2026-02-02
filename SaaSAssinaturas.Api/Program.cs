using Microsoft.EntityFrameworkCore;
using SaaSAssinaturas.Infrastructure.Data;
using SaaSAssinaturas.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// =======================
// Services
// =======================

// Controllers (API tradicional)
builder.Services.AddControllers();

// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DbContext - MySQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(
            builder.Configuration.GetConnectionString("DefaultConnection")
        )
    )
);

// Dependency Injection
builder.Services.AddScoped<IUserRepository, UserRepository>();

var app = builder.Build();

// =======================
// Pipeline
// =======================

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// (Auth entra aqui depois)
// app.UseAuthentication();
app.UseAuthorization();

// Controllers
app.MapControllers();

app.Run();
