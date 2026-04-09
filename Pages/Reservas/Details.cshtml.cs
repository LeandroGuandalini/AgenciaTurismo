using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.Reservas;

[Authorize]
public class DetailsModel : PageModel
{
    private readonly AgenciaTurismoContext _ctx;
    public Reserva? Reserva { get; set; }
    public DetailsModel(AgenciaTurismoContext ctx) => _ctx = ctx;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Reserva = await _ctx.Reservas
            .Include(r => r.Cliente)
            .Include(r => r.PacoteTuristico)
            .FirstOrDefaultAsync(r => r.Id == id);
        if (Reserva == null) return NotFound();
        return Page();
    }
}