using System.Diagnostics.Metrics;

namespace ConsoleApp6
{
    internal class Program
    {
        static void Main(string[] args)

        {
            
            Console.Write("Avtomobilin markasini daxil edin: ");
            string carBrand = Console.ReadLine();

            Console.Write("Modeli: ");
            string carModel = Console.ReadLine();

            Console.Write("İli: ");
            int carYear = int.Parse(Console.ReadLine());

            Console.Write("Yanacaq novu (Benzin/Dizel): ");
            string carFuel = Console.ReadLine();

            Console.Write("Qapi sayi: ");
            int doors = int.Parse(Console.ReadLine());

            Car car = new Car(carBrand, carModel, carYear, carFuel, doors);
           

            Console.WriteLine();

            // --- Motorcycle ---
            Console.Write("Motosiklet markasi: ");
            string mBrand = Console.ReadLine();

            Console.Write("Modeli: ");
            string mModel = Console.ReadLine();

            Console.Write("İli: ");
            int mYear = int.Parse(Console.ReadLine());

            Console.Write("Yanacaq novu: ");
            string mFuel = Console.ReadLine();

            Console.Write("Motor həcmi (L): ");
            double engine = double.Parse(Console.ReadLine());

            Motorcycle moto = new Motorcycle(mBrand, mModel, mYear, mFuel, engine);
           

            Console.WriteLine();

            // --- Truck ---
            Console.Write("Yuklu masin markasi: ");
            string tBrand = Console.ReadLine();

            Console.Write("Modeli: ");
            string tModel = Console.ReadLine();

            Console.Write("İli: ");
            int tYear = int.Parse(Console.ReadLine());

            Console.Write("Yuk gotürmə qabiliyyeti (ton): ");
            double load = double.Parse(Console.ReadLine());

            Truck truck = new Truck(tBrand, tModel, tYear, load);
            

            
        }
    }
}
