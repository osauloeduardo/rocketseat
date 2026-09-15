public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Digite uma placa de carro!");
        string plate = Console.ReadLine();

        if (plate.Length == 7)
        {
            bool firstisletter = char.IsLetter(plate[0]) && char.IsLetter(plate[1]) && char.IsLetter(plate[2]);
            bool lastisnumber = char.IsNumber(plate[3]) && char.IsNumber(plate[4]) && char.IsNumber(plate[5]) && char.IsNumber(plate[6]);
            if (firstisletter && lastisnumber)
            {
                Console.WriteLine("Verdadeiro");
            }
            else
            {
                Console.WriteLine("Falso");
            }
        }
    }
}
