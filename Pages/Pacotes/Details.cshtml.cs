using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.Pacotes;

[Authorize]
public class DetailsModel : PageModel
{
    private readonly AgenciaTurismoContext _ctx;
    public PacoteTuristico? Pacote { get; set; }
    public DetailsModel(AgenciaTurismoContext ctx) => _ctx = ctx;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Pacote = await _ctx.PacotesTuristicos
            .Include(p => p.Reservas)
            .Include(p => p.Destinos)
            .FirstOrDefaultAsync(p => p.Id == id);
        if (Pacote == null) return NotFound();
        return Page();
    }
}