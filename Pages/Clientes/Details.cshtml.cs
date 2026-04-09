using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.Clientes;

[Authorize]
public class DetailsModel : PageModel
{
    private readonly AgenciaTurismoContext _ctx;
    public Cliente? Cliente { get; set; }
    public DetailsModel(AgenciaTurismoContext ctx) => _ctx = ctx;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Cliente = await _ctx.Clientes.Include(c => c.Reservas).FirstOrDefaultAsync(c => c.Id == id);
        if (Cliente == null) return NotFound();
        return Page();
    }
}