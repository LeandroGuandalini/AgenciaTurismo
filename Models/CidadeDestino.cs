using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Models;

public class CidadeDestino
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nome da cidade é obrigatório")]
    [MinLength(3, ErrorMessage = "Nome deve ter pelo menos 3 caracteres")]
    public string Nome { get; set; } = string.Empty;

    public int PaisDestinoId { get; set; }
    public PaisDestino? PaisDestino { get; set; }

    public List<PacoteTuristico> Pacotes { get; set; } = new();
}