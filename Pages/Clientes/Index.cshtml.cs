using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.Clientes;

[Authorize]
public class IndexModel : PageModel
{
    private readonly AgenciaTurismoContext _ctx;
    public IndexModel(AgenciaTurismoContext ctx) => _ctx = ctx;
    public List<Cliente> Clientes { get; set; } = new();
    public async Task OnGetAsync() =>
        Clientes = await _ctx.Clientes.Include(c => c.Reservas).ToListAsync();
}