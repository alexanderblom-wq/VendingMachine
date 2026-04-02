using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VendingMachine
{
    internal class Toy : Product
    {
        // för att skapa de olika toy produkterna
        public Toy(string name, int price, string description, int productnumber) : base(name, price, description, productnumber)
        {
        }

        // metod för att använda leksaken
        public override string Use()
        {
            return "Du leker med leksaken";
        }

        // metod för att examinera produkten
        public override void Examine()
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"Leksak: {ProductNumber}  {Name}, pris: {Price} kr");
        }
    }
}
