namespace IfAndElseNestingTest
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Sisesta oma vanus. \nAlkoholi ostmiseks peate olema 18+. \nTubaka ostmiseks peate olema 21+");

            string input = Console.ReadLine();
            bool isAge = int.TryParse(input, out int age);
            if (isAge)
            {
                if (age < 18  )
                {
                    Console.WriteLine("Teie olete noorem kui 18 aastat");
                }
                else if (age >= 18)
                {
                    if (age >= 21)
                    {
                        Console.WriteLine($"Teie olete {age} aastat vana ja teie saate osta tubakat. ");
                    }
                    else
                    {
                        Console.WriteLine($"Teie olete {age} aastat vana ja teie saate osta alkoholi");
                    }
                }
            }
            else
            {
                Console.WriteLine("Teie pole sisestanud numbri");
            }
            Thread.Sleep(5000);

        }
    }
}
