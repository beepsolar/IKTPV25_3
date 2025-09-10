namespace IfAndElseNesting
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            double y;
            string read = Console.ReadLine();   
            y = int.Parse(read);


            if (y < 20)
            {
                if (y == 11)
                {
                    Console.WriteLine("Vastus on 11");
                }
                else
                {
                    Console.WriteLine("Vastus oli 0 kuni 10 ja 12 kuni 19");
                }
            }
            else if (y == 20.5)
            {
                Console.WriteLine("Vastus on 20.5");
            }
            else if (y == 30)
            {
                Console.WriteLine("Vastus on 30");
            }
            else
            {
                Console.WriteLine("Mingu muu väärtus");
            }

            Thread.Sleep(5000);
     
        }
    }
}
