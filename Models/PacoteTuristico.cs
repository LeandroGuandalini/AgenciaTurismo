using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Models;

public class PacoteTuristico
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Título é obrigatório")]
    [MinLength(3, ErrorMessage = "Título deve ter pelo menos 3 caracteres")]
    public string Titulo { get; set; } = string.Empty;

    [Required(ErrorMessage = "Data de início é obrigatória")]
    public DateTime DataInicio { get; set; }

    [Range(1, 1000, ErrorMessage = "Capacidade deve ser entre 1 e 1000")]
    public int CapacidadeMaxima { get; set; }

    [Range(0.01, 999999.99, ErrorMessage = "Preço inválido")]
    public decimal Preco { get; set; }

    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAt { get; set; }

    public List<CidadeDestino> Destinos { get; set; } = new();
    public List<Reserva> Reservas { get; set; } = new();
}