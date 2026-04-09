using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages.Pacotes;

[Authorize]
public class CreateModel : PageModel
{
    private readonly AgenciaTurismoContext _ctx;
    [BindProperty] public PacoteTuristico Pacote { get; set; } = new();
    public CreateModel(AgenciaTurismoContext ctx) => _ctx = ctx;

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid) return Page();
        _ctx.PacotesTuristicos.Add(Pacote);
        await _ctx.SaveChangesAsync();
        ReservaService.ObterLogDelegate()($"Pacote '{Pacote.Titulo}' criado.");
        return RedirectToPage("Index");
    }
}