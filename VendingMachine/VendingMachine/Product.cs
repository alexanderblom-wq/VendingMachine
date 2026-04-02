using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace VendingMachine
{
    internal class Product
    {
        // privat variabel för namn på produkten
        private string name;

        // property för att hämta och sätta namn
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        // privat variabel för beskrivning av produkten
        private string description;

        // property för att hämta och sätta beskrivning
        public string Description
        {
            get { return description; }
            set { description = value; }
        }

        // privat variabel för pris
        private int price;

        // property för pris
        // om värdet är mindre än 0 sätts priset till 0 istället
        public int Price
        {
            get { return price; }
            set { price = value < 0 ? 0 : value; }
        }

        // privat variabel för produktens nummer (id i listan/menyn)
        private int productNumber;

        // property för att hämta och sätta produktnummer
        public int ProductNumber
        {
            get { return productNumber; }
            set { productNumber = value; }
        }

        // konstruktor som används när en ny produkt skapas
        // tar in namn, pris, beskrivning och produktnummer
        public Product(string inputName, int inputPrice, string description, int productnumber)
        {
            Name = inputName;
            Price = inputPrice;
            Description = description;
            ProductNumber = productnumber;
        }

        // virtual metod som kan skrivas över i subklasser (t.ex Drink, Snack, Toy)
        // används när produkten "används"
        public virtual string Use()
        {
            return "Du har ingen produkt att använda";
        }

        // virtual metod som visar information om produkten
        // kan skrivas över i subklasser för mer detaljerad info
        public virtual void Examine()
        {
            Console.WriteLine("Du har ingen produkt att examinera");
        }
    }
}