using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VendingMachine
{
    // klass som ärver från Product
    // representerar ett snacks i vending machine
    internal class Snack : Product
    {
        // konstruktor som skickar vidare värden till basklassen Product
        public Snack(string name, int price, string description, int productnumber) : base(name, price, description, productnumber)
        {
        }

        // override av Use() från Product
        // beskriver vad som händer när man använder ett snacks
        public override string Use()
        {
            return "Du äter";
        }

        // override av Examine() från Product
        // visar information om snackset i konsolen
        public override void Examine()
        {
            // sätter textfärg till gul för att särskilja snacks
            Console.ForegroundColor = ConsoleColor.Yellow;

            // visar produktnummer, namn och pris
            Console.WriteLine($"Snack:  {ProductNumber}  {Name}, pris: {Price} kr");
        }
    }
}