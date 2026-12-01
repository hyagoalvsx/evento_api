using eventos_api.Data;
using eventos_api.Profiles;
using eventos_api.Services;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Configuração do Entity Framework Core com MySQL (MySql.EntityFrameworkCore)
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySQL(connectionString!)
);

// Configuração do AutoMapper
builder.Services.AddAutoMapper(cfg =>
{
    cfg.AddProfile<AppProfile>();
});

// Registro dos Services
builder.Services.AddScoped<ArtistaService>();
builder.Services.AddScoped<ClienteService>();
builder.Services.AddScoped<EventoService>();
builder.Services.AddScoped<IngressoService>();
builder.Services.AddScoped<LocalService>();

// Adiciona os controllers e tratamento de ciclos no JSON
builder.Services.AddControllers().AddJsonOptions(options =>
{
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    options.JsonSerializerOptions.WriteIndented = true;
});

// Configuração do Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();