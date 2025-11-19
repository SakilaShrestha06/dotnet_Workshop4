namespace Task6;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter marks: ");
        string marksInput = Console.ReadLine();

        Console.Write("Enter total: ");
        string totalInput = Console.ReadLine();

        int marks, total;

        bool isMarksValid = int.TryParse(marksInput, out marks);
        bool isTotalValid = int.TryParse(totalInput, out total);

        if (!isMarksValid || !isTotalValid)
        {
            Console.WriteLine("Invalid input. Please enter integers only.");
            return;
        }

        double percentage = (double)marks / total * 100;
        
        Console.WriteLine("Percentage = " + percentage);

        Console.ReadLine();
    }

}