using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Pages;

[Authorize]
public class ViewNotesModel : PageModel
{
    private readonly IWebHostEnvironment _env;
    public List<string> Arquivos { get; set; } = new();
    public string ConteudoSelecionado { get; set; } = string.Empty;
    public string ArquivoSelecionado { get; set; } = string.Empty;
    public string Mensagem { get; set; } = string.Empty;

    public ViewNotesModel(IWebHostEnvironment env) => _env = env;

    private string PastaFiles => Path.Combine(_env.WebRootPath, "files");

    public void OnGet(string? arquivo)
    {
        Directory.CreateDirectory(PastaFiles);
        Arquivos = Directory.GetFiles(PastaFiles, "*.txt")
            .Select(Path.GetFileName).Where(f => f != null && f != "log.txt")
            .Select(f => f!).ToList();

        if (!string.IsNullOrEmpty(arquivo))
        {
            ArquivoSelecionado = arquivo;
            var caminho = Path.Combine(PastaFiles, arquivo);
            if (System.IO.File.Exists(caminho))
                ConteudoSelecionado = System.IO.File.ReadAllText(caminho);
        }
    }

    public IActionResult OnPost(string nomeArquivo, string conteudo)
    {
        Directory.CreateDirectory(PastaFiles);
        var nome = Path.GetFileNameWithoutExtension(nomeArquivo) + ".txt";
        var caminho = Path.Combine(PastaFiles, nome);
        System.IO.File.WriteAllText(caminho, conteudo);
        Mensagem = $"Arquivo '{nome}' salvo com sucesso!";
        OnGet(null);
        return Page();
    }
}