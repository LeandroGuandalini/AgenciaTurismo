using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages.Pacotes;

[Authorize]
public class EditModel : PageModel
{
    private readonly AgenciaTurismoContext _ctx;
    [BindProperty] public PacoteTuristico Pacote { get; set; } = new();
    public EditModel(AgenciaTurismoContext ctx) => _ctx = ctx;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var p = await _ctx.PacotesTuristicos.FindAsync(id);
        if (p == null) return NotFound();
        Pacote = p;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        _ctx.PacotesTuristicos.Update(Pacote);
        await _ctx.SaveChangesAsync();
        return RedirectToPage("Index");
    }
}