public class Program
{
    public static void Main(string[] args)
    {
        DateTime dataAtual = DateTime.Now;

        Console.WriteLine("Data completa:");
        Console.WriteLine(dataAtual.ToString("dddd, dd/MM/yyyy HH:mm:ss"));

        Console.WriteLine();

        Console.WriteLine("Apenas a data:");
        Console.WriteLine(dataAtual.ToString("dd/MM/yyyy"));

        Console.WriteLine();

        Console.WriteLine("Apenas a hora:");
        Console.WriteLine(dataAtual.ToString("HH:mm:ss"));

        Console.WriteLine();

        Console.WriteLine("Data com mês por extenso:");
        Console.WriteLine(dataAtual.ToString("dd MMMM yyyy"));
    }
}
