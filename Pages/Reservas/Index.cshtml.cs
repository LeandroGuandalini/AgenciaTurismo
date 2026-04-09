using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.Reservas;

[Authorize]
public class IndexModel : PageModel
{
    private readonly AgenciaTurismoContext _ctx;
    public List<Reserva> Reservas { get; set; } = new();
    public IndexModel(AgenciaTurismoContext ctx) => _ctx = ctx;
    public async Task OnGetAsync() =>
        Reservas = await _ctx.Reservas
            .Include(r => r.Cliente)
            .Include(r => r.PacoteTuristico)
            .ToListAsync();
}