public class Program
{
    public static void Main(string[] args)
    {
        double number1 = 6;
        double number2 = 3;

        double sum = number1 + number2;
        double sub = number1 - number2;
        double mult = number1 * number2;
        double div = number1 / number2;
        double med = (number1 + number2) / 2;
        Console.WriteLine($"A soma é {sum}");
        Console.WriteLine($"A subtração é {sub}");
        Console.WriteLine($"A multiplicação é {mult}");
        Console.WriteLine($"A divisão é {div}");
        Console.WriteLine($"A média é {med}");
    }
}