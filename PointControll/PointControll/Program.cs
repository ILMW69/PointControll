namespace PointControll
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Kirjuta oma punktid.");

            int points = int.Parse(Console.ReadLine());

            if (points >= 50)
            {
                Console.WriteLine("Tulmus: arvestatud.");
            }
            else
            {
                Console.WriteLine("Tulemus: harjuta veel.");
            }
        }
    }
}
