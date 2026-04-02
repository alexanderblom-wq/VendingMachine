using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VendingMachine
{
    // klass som ärver från Product
    // representerar en dryck i vending machine
    internal class Drink : Product
    {
        // konstruktor som skickar vidare värden till basklassen Product
        public Drink(string name, int price, string description, int productnumber) : base(name, price, description, productnumber)
        {
        }

        // override av Use() från Product
        // beskriver vad som händer när man använder en dryck
        public override string Use()
        {
            return "Du dricker";
        }

        // override av Examine() från Product
        // visar information om drycken i konsolen
        public override void Examine()
        {
            // sätter textfärg till blå för att särskilja drycker
            Console.ForegroundColor = ConsoleColor.Blue;

            // visar produktnummer, namn och pris
            Console.WriteLine($"Dryck:  {ProductNumber}  {Name}, pris: {Price} kr");
        }
    }
}