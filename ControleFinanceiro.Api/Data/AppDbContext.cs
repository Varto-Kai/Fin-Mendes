using Microsoft.EntityFrameworkCore;
using ControleFinanceiro.Domain;

namespace ControleFinanceiro.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Estas propriedades representam as tabelas reais no banco de dados
    public DbSet<Pix> Pixes { get; set; }
    public DbSet<Wallet> Wallets { get; set; }
}