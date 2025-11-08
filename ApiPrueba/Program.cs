using ApiPrueba.Infraestructura;
using ApiPrueba.Dominio;
using ApiPrueba.Infraestructura;
using Microsoft.EntityFrameworkCore;
using System;
using ApiPrueba.Aplicacion.Productos;

var builder = WebApplication.CreateBuilder(args);

// Conexión a SQL Server
builder.Services.AddDbContext<ConexionBD>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Inyección de dependencias PRODUCTOS
builder.Services.AddScoped<IRepositorioProducto, RepositorioProducto>();
builder.Services.AddScoped<ListarProductos>();
builder.Services.AddScoped<CrearProductos>();
builder.Services.AddScoped<ActualizarProductos>();
builder.Services.AddScoped<EliminarProductos>();

builder.Services.AddControllers();
var app = builder.Build();

app.MapControllers();
app.Run();