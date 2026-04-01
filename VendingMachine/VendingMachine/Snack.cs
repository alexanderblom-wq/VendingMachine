using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VendingMachine
{
    internal class Snack : Product
    {
        public Snack(string name, int price, string description, int productnumber) : base(name, price, description, productnumber)
        {
        }

        public override void Use()
        {
            Console.WriteLine("Du äter");
        }

        public override void Examine()
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Snack:  {ProductNumber}  {Name}, pris: {Price} kr");
        }
    }
}
