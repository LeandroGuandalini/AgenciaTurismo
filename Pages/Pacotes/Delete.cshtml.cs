using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages.Pacotes;

[Authorize]
public class DeleteModel : PageModel
{
    private readonly AgenciaTurismoContext _ctx;
    public PacoteTuristico? Pacote { get; set; }
    public DeleteModel(AgenciaTurismoContext ctx) => _ctx = ctx;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Pacote = await _ctx.PacotesTuristicos.FindAsync(id);
        if (Pacote == null) return NotFound();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var p = await _ctx.PacotesTuristicos.FindAsync(id);
        if (p != null)
        {
            p.IsDeleted = true;
            p.DeletedAt = DateTime.Now;
            await _ctx.SaveChangesAsync();
        }
        return RedirectToPage("Index");
    }
}