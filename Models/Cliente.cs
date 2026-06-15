using System.ComponentModel.DataAnnotations;

namespace LojaApi.Models;

public class Cliente
{
    [Key]
    public int Codigo { get; set; }
    
    public required string Nome { get; set; }
    public required string Email { get; set; }
    public required string Telefone { get; set; }
}