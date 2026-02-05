using DgiiFacturacionApi.Middleware;
using DgiiFacturacionApi.Data;

var builder = WebApplication.CreateBuilder(args);


// =====================
// Servicios
// =====================
builder.Services.AddControllers();   // OBLIGATORIO
builder.Services.AddOpenApi();

// =====================
// App
// =====================
var app = builder.Build();


// =====================
// BASE DE DATOS
// =====================

DatabaseInitializer.Initialize();
DatabaseInitializer.DGGI_table();


// =====================
// Middleware
// =====================
app.UseMiddleware<ApiKeyMiddleware>();

// =====================
// Pipeline
// =====================
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// HTTPS
// app.UseHttpsRedirection();

// =====================
// Endpoints
// =====================
app.MapControllers();   // OBLIGATORIO

app.Run();
