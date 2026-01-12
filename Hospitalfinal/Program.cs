using Hospital.Models;

namespace Hospital
{
    class Program
    {
        static void Main(string[] args)
        {


            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            Console.BackgroundColor = ConsoleColor.DarkBlue;
            Console.ForegroundColor = ConsoleColor.White;
            Console.Clear();

            HospitalManager hospitalManager = new HospitalManager();
            hospitalManager.Run();
        }
    }
}