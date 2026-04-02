using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VendingMachine
{
    internal class LoadingScreen
    {
        // klass metod för att kunna använda loading screen överallt. int length är tid mellan varje punkt i millesekunder.
        public static void LoadingScreenFunc(int length)
        {
            for (int i = 0; i < 2; i++)
            {
                for (int y = 0; y < 3; y++)
                {
                    Console.Clear();
                    Console.WriteLine("\n     " + new string('*', y + 1));
                    Thread.Sleep(length);
                }
            }

            Console.Clear();

        }
    }
}
