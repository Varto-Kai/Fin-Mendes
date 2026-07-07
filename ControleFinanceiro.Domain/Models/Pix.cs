namespace ControleFinanceiro.Domain;
public class Pix 
{
    public int Id { get; set; } // Adicionado
    public decimal Amount { get; set; }
    public string Category { get; set; } = string.Empty; 
}