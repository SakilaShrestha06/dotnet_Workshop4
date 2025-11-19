namespace Task3;

class Program
{
    static void Main(string[] args)
    {
        ParameterDemo demo = new ParameterDemo();

        int value = 20;
        demo.Increase(ref value);
        Console.WriteLine("After Increase: " + value);

        string myName;
        demo.GetFullName(out myName);
        Console.WriteLine("Full Name: " + myName);

        int total = demo.SumAll(5, 10, 15, 20);
        Console.WriteLine("Sum of all numbers: " + total);

        Console.ReadLine();
    }

}