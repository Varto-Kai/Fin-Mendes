using Microsoft.EntityFrameworkCore;
using ControleFinanceiro.Api.Data;
using ControleFinanceiro.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Ensina a API a se conectar no PostgreSQL usando a senha do appsettings.json
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddSingleton<InterBankService>(); 
builder.Services.AddSingleton<MercadoPagoService>(); 
// 2. Configurações que já tínhamos feito
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 3. Ativa a interface
app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();