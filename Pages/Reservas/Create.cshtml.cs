using AgenciaTurismo.Data;
using AgenciaTurismo.Models;
using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Pages.Reservas;

[Authorize]
public class CreateModel : PageModel
{
    private readonly AgenciaTurismoContext _ctx;
    private readonly ReservaService _svc;

    [BindProperty] public Reserva Reserva { get; set; } = new();
    public SelectList Clientes { get; set; } = default!;
    public SelectList Pacotes { get; set; } = default!;
    public string Erro { get; set; } = string.Empty;

    public CreateModel(AgenciaTurismoContext ctx, ReservaService svc)
    {
        _ctx = ctx; _svc = svc;
    }

    public async Task OnGetAsync()
    {
        Clientes = new SelectList(await _ctx.Clientes.ToListAsync(), "Id", "Nome");
        Pacotes = new SelectList(await _ctx.PacotesTuristicos.ToListAsync(), "Id", "Titulo");
    }

    public async Task<IActionResult> OnPostAsync()
    {
        Clientes = new SelectList(await _ctx.Clientes.ToListAsync(), "Id", "Nome");
        Pacotes = new SelectList(await _ctx.PacotesTuristicos.ToListAsync(), "Id", "Titulo");

        if (!ModelState.IsValid) return Page();

        var pacote = await _ctx.PacotesTuristicos
            .Include(p => p.Reservas)
            .FirstOrDefaultAsync(p => p.Id == Reserva.PacoteTuristicoId);

        if (pacote == null) { Erro = "Pacote não encontrado."; return Page(); }

        if (pacote.DataInicio <= DateTime.Now)
        { Erro = "Só é possível reservar pacotes com data futura."; return Page(); }

        if (pacote.Reservas.Count >= pacote.CapacidadeMaxima)
        { Erro = "Pacote sem vagas disponíveis."; return Page(); }

        var jaExiste = await _ctx.Reservas.AnyAsync(r =>
            r.ClienteId == Reserva.ClienteId &&
            r.PacoteTuristicoId == Reserva.PacoteTuristicoId &&
            r.DataReserva.Date == DateTime.Today);
        if (jaExiste) { Erro = "Cliente já possui reserva neste pacote para hoje."; return Page(); }

        Reserva.DataReserva = DateTime.Now;
        _ctx.Reservas.Add(Reserva);
        await _ctx.SaveChangesAsync();

   
        ReservaService.ObterLogDelegate()($"Reserva criada: Cliente {Reserva.ClienteId} / Pacote {pacote.Titulo}");

   
        _svc.VerificarCapacidade(pacote.Reservas.Count + 1, pacote.CapacidadeMaxima, pacote.Titulo);

        return RedirectToPage("Index");
    }
}