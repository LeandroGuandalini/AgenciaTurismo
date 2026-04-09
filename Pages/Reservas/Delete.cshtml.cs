using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.Reservas;

[Authorize]
public class DeleteModel : PageModel
{
    private readonly AgenciaTurismoContext _ctx;
    public Reserva? Reserva { get; set; }
    public DeleteModel(AgenciaTurismoContext ctx) => _ctx = ctx;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Reserva = await _ctx.Reservas
            .Include(r => r.Cliente)
            .Include(r => r.PacoteTuristico)
            .FirstOrDefaultAsync(r => r.Id == id);
        if (Reserva == null) return NotFound();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var r = await _ctx.Reservas.FindAsync(id);
        if (r != null)
        {
            r.IsDeleted = true;
            r.DeletedAt = DateTime.Now;
            await _ctx.SaveChangesAsync();
        }
        return RedirectToPage("Index");
    }
}