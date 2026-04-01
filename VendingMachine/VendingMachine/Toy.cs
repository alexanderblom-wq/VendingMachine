using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VendingMachine
{
    internal class Toy : Product
    {

        public Toy(string name, int price, string description, int productnumber) : base(name, price, description, productnumber)
        {
        }

        public override void Use()
        {
            Console.WriteLine("Du använder leksaken");
        }

        public override void Examine()
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"Leksak: {ProductNumber}  {Name}, pris: {Price} kr");
        }
    }
}
