public class Program
{
    public static void Main(string[] args)
    {
        var name = "Digite seu nome!";
        var lastname = "Digite seu sobrenome!";
        Console.WriteLine(name);
        var nameinput = Console.ReadLine();
        Console.WriteLine(lastname);
        var lastnameinput = Console.ReadLine();
        Console.WriteLine($"{nameinput} {lastnameinput}");
    }
}
