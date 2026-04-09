using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages.Clientes;

[Authorize]
public class EditModel : PageModel
{
    private readonly AgenciaTurismoContext _ctx;
    [BindProperty] public Cliente Cliente { get; set; } = new();
    public EditModel(AgenciaTurismoContext ctx) => _ctx = ctx;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var c = await _ctx.Clientes.FindAsync(id);
        if (c == null) return NotFound();
        Cliente = c;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        _ctx.Clientes.Update(Cliente);
        await _ctx.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}