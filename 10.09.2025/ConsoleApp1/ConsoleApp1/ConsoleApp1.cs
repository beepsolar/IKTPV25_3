namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Kirjuta enda nimi!"); 

            string name = Console.ReadLine();

            if (name != null) {

                Console.WriteLine("Sisestasid enda nime");
                Console.WriteLine(name);

            }
            else {
                Console.WriteLine("Ei sisestanud enda nime");
            }
            

            Thread.Sleep(3000);


        }
    }
}
