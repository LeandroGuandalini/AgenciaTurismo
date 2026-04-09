using System.ComponentModel.DataAnnotations;

namespace AgenciaTurismo.Models;

public class Reserva
{
    public int Id { get; set; }

    [Required]
    public int ClienteId { get; set; }
    public Cliente? Cliente { get; set; }

    [Required]
    public int PacoteTuristicoId { get; set; }
    public PacoteTuristico? PacoteTuristico { get; set; }

    public DateTime DataReserva { get; set; } = DateTime.Now;

    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedAt { get; set; }
}