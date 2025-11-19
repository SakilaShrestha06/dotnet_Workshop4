namespace Task2;

class Program
{
    static void Main(string[] args)
    {
        Calculator calc = new Calculator();

        calc.PrintWelcome();

        int sum = calc.Add(10, 20);
        Console.WriteLine("Addition: " + sum);

        int product1 = calc.Multiply(5, 4);
        Console.WriteLine("Multiplication (5 * 4): " + product1);

        int product2 = calc.Multiply(7);
        Console.WriteLine("Multiplication (7 * default 1): " + product2);
    }
}