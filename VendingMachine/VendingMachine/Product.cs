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
        private string name;
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        private string description;

        public string Description
        {
            get { return description; }
            set { description = value; }
        }

        private int price;
        public int Price
        {
            get { return price; }
            set { price = value < 0 ? 0 : value; }
        }

        private int productNumber;

        public int ProductNumber
        {
            get { return productNumber; }
            set { productNumber = value; }
        }


        public Product(string inputName, int inputPrice, string description, int productnumber)
        {
            Name = inputName;
            Price = inputPrice;
            Description = description;
            ProductNumber = productnumber;
            
        }

        public virtual void Use()
        {
            Console.WriteLine("Du har ingen produkt att använda");
        }

        public virtual void Examine()
        {
            Console.WriteLine("Du har ingen produkt att examinera");
        }
    }
}
