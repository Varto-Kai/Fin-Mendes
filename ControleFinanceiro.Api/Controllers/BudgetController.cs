using Microsoft.AspNetCore.Mvc;
using ControleFinanceiro.Api.Data;
using ControleFinanceiro.Api.Models;
using ControleFinanceiro.Domain; // Importa as regras do Domínio

namespace ControleFinanceiro.Api.Controllers;

[ApiController]
[Route("api/budget")]
public class BudgetController : ControllerBase
{
    private readonly AppDbContext _context;

    public BudgetController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost("setup")]
    public IActionResult SetupBudget([FromBody] BudgetRequest request)
    {
        // 1. Validação básica de entrada
        if (request.DaysLeft <= 0)
        {
            return BadRequest("Os dias restantes devem ser maiores que zero.");
        }

        // 2. Aciona o motor do Domínio (A classe Budget que testamos no TDD)
        var budgetService = new Budget();
        var budgetResult = budgetService.Calculate(request.Income, request.FixedCosts, request.DaysLeft);

        // 3. Busca se já existe uma carteira no banco de dados
        var wallet = _context.Wallets.FirstOrDefault();

        if (wallet == null)
        {
            // Se não existir, criamos a primeira
            wallet = new Wallet
            {
                DailyLimit = budgetResult.DailyLimit,
                DailySpent = 0.00m,
                ProjectedBalance = budgetResult.Available
            };
            _context.Wallets.Add(wallet);
        }
        else
        {
            // Se já existir, atualizamos o planejamento para o novo mês
            wallet.DailyLimit = budgetResult.DailyLimit;
            wallet.DailySpent = 0.00m; // Reseta os gastos para o novo ciclo
            wallet.ProjectedBalance = budgetResult.Available;
            _context.Wallets.Update(wallet);
        }

        // 4. Salva as alterações fisicamente no PostgreSQL
        _context.SaveChanges();

        return Ok(new
        {
            Mensagem = "Orçamento configurado e salvo com sucesso!",
            SaldoDisponivelTotal = wallet.ProjectedBalance,
            LimiteDiarioCalculado = wallet.DailyLimit
        });
    }
}