namespace AgenciaTurismo.Services;

public class ReservaService
{
    public delegate decimal CalculateDelegate(decimal preco);

    public event EventHandler<string>? CapacityReached;

    public decimal AplicarDesconto(decimal preco, CalculateDelegate calcular)
    {
        return calcular(preco);
    }

    public static decimal Desconto10Porcento(decimal preco) => preco * 0.90m;

    public static Action<string> ObterLogDelegate()
    {
        Action<string> log = LogToConsole;
        log += LogToFile;
        log += LogToMemory;
        return log;
    }

    public static void LogToConsole(string msg) =>
        Console.WriteLine($"[CONSOLE] {DateTime.Now:HH:mm:ss} - {msg}");

    public static void LogToFile(string msg)
    {
        var path = Path.Combine("wwwroot", "files", "log.txt");
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.AppendAllText(path, $"[FILE] {DateTime.Now:HH:mm:ss} - {msg}{Environment.NewLine}");
    }

    public static readonly List<string> MemoryLogs = new();
    public static void LogToMemory(string msg) =>
        MemoryLogs.Add($"[MEMORY] {DateTime.Now:HH:mm:ss} - {msg}");

    public static Func<int, decimal, decimal> CalcularTotal =>
        (quantidade, preco) => quantidade * preco;


    public void VerificarCapacidade(int reservasAtuais, int capacidadeMaxima, string tituloPacote)
    {
        if (reservasAtuais >= capacidadeMaxima)
        {
            var msg = $"ALERTA: Pacote '{tituloPacote}' atingiu capacidade máxima ({capacidadeMaxima} vagas)!";
            Console.WriteLine($"[EVENTO] {msg}");
            CapacityReached?.Invoke(this, msg);
        }
    }
}