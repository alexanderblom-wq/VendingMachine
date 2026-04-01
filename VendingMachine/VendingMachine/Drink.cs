using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VendingMachine
{
    internal class Drink : Product
    {
        public Drink(string name, int price, string description, int productnumber) : base(name, price, description, productnumber)
        {
        }

        public override void Use()
        {
            Console.WriteLine("Du dricker");
        }

        public override void Examine()
        {
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($"Dryck:  {ProductNumber}  {Name}, pris: {Price} kr");
        }
    }
}
