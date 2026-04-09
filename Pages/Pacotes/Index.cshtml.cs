using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.Pacotes;

[Authorize]
public class IndexModel : PageModel
{
    private readonly AgenciaTurismoContext _ctx;
    public List<PacoteTuristico> Pacotes { get; set; } = new();
    public IndexModel(AgenciaTurismoContext ctx) => _ctx = ctx;
    public async Task OnGetAsync() =>
        Pacotes = await _ctx.PacotesTuristicos.Include(p => p.Reservas).Include(p => p.Destinos).ToListAsync();
}