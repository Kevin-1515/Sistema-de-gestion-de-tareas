using TodoApi.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Servicios
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Configuración de CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular",
        policy =>
        {
            policy.WithOrigins("http://localhost:4200") // Angular frontend
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

var app = builder.Build();

// Middleware
app.UseSwagger();
app.UseSwaggerUI();

// Usar CORS ANTES de autorización
app.UseCors("AllowAngular");

app.UseAuthorization();
app.UseTokenMiddleware(); // Protege endpoints de tareas

app.MapControllers();

app.Run();



/*using Microsoft.OpenApi.Models;
var builder = WebApplication.CreateBuilder(args);

// 🚀 Agregamos controladores y Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 🚀 Habilitamos Swagger
app.UseSwagger();
app.UseSwaggerUI();

// Middleware
app.UseAuthorization();

// Mapeamos los controladores
app.MapControllers();

app.Run();*/