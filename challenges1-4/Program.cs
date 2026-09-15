public class Program
{
    public static void Main(string[] args)
    {
        Console.Write("Digite uma ou mais palavras: ");
        string texto = Console.ReadLine();

        texto = texto.Replace(" ", "");

        Console.WriteLine($"Quantidade de caracteres: {texto.Length}");
    }
}