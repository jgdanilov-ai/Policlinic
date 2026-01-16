using PolyclinicDB.UI;
using System;

namespace PolyclinicDB
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.Title = "Поликлиника - система управления";
                var ui = new ConsoleUI();
                ui.Run();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
                Console.ReadKey();
            }
        }
    }
}