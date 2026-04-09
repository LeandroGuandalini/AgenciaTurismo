using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages.Clientes;

[Authorize]
public class DeleteModel : PageModel
{
    private readonly AgenciaTurismoContext _ctx;
    public Cliente? Cliente { get; set; }
    public DeleteModel(AgenciaTurismoContext ctx) => _ctx = ctx;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Cliente = await _ctx.Clientes.FindAsync(id);
        if (Cliente == null) return NotFound();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var c = await _ctx.Clientes.FindAsync(id);
        if (c != null)
        {
            c.IsDeleted = true;
            c.DeletedAt = DateTime.Now;
            await _ctx.SaveChangesAsync();
        }
        return RedirectToPage("Index");
    }
}