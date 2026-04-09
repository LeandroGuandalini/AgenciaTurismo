using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Models;

public class PaisDestino
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nome do país é obrigatório")]
    [MinLength(3, ErrorMessage = "Nome deve ter pelo menos 3 caracteres")]
    public string Nome { get; set; } = string.Empty;

    public List<CidadeDestino> Cidades { get; set; } = new();
}