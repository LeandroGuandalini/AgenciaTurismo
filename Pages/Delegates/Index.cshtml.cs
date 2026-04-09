using AgenciaTurismo.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages.Delegates;

[Authorize]
public class IndexModel : PageModel
{
    public decimal PrecoOriginal { get; set; }
    public decimal PrecoComDesconto { get; set; }
    public int Qtd { get; set; }
    public decimal PrecoPessoa { get; set; }
    public decimal Total { get; set; }

    public void OnGet() { }

    public IActionResult OnPostDesconto(decimal preco)
    {
        PrecoOriginal = preco;
        ReservaService.CalculateDelegate calc = ReservaService.Desconto10Porcento;
        PrecoComDesconto = new ReservaService().AplicarDesconto(preco, calc);
        return Page();
    }

    public IActionResult OnPostTotal(int qtd, decimal precoPessoa)
    {
        Qtd = qtd;
        PrecoPessoa = precoPessoa;
        Total = ReservaService.CalcularTotal(qtd, precoPessoa);
        return Page();
    }

    public IActionResult OnPostLog(string mensagem)
    {
        ReservaService.ObterLogDelegate()(mensagem);
        return Page();
    }
}