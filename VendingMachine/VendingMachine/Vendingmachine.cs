using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VendingMachine
{
    internal class Vendingmachine
    {
        private List<Product> products = new List<Product>();
        private List<Product> productToBuy = new List<Product>();
        private List<Product> productsInventory = new List<Product>();

        private int moneypool;


        public int Moneypool
        {
            get { return moneypool; }
            set {
                    if (value <= 0) {
                        moneypool += 0;
                    }
                else
                {
                    moneypool = value;
                }
                }
        }

        public void AddProduct(Product product)
        {
            products.Add(product);
        }

        public void InsertMoney()
        {

            while (true)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine($"Saldo: {moneypool} kr");
                Console.WriteLine($"Accepterade valörer : 5 , 10, 20, 50");
                Console.WriteLine("Sätt in pengar (0 för att avsluta):");


                if (int.TryParse(Console.ReadLine(), out int amount))
                {
                    if (amount == 0)
                        break;

                    LoadingScreen.LoadingScreenFunc(250);

                    int[] validMoney = { 5, 10, 20, 50, 6767 };


                    if (!validMoney.Contains(amount))
                    {
                        Console.Clear();
                        Console.ForegroundColor= ConsoleColor.Red;
                        Console.WriteLine("Ogiltig valör!");
                        continue;
                    }

                    Moneypool += amount;
                }
                else
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Ogiltig input.");
                }
            }
        }

        

        public void Purchase(int productNumber)
        {
            Product product = products[productNumber-1];
            productToBuy.Add(product);

        }

        int totalPrice = 0;
        public void ShowProductsInCart()
        {
            Console.Clear ();

            if (productToBuy.Count <= 0)
            {
                Console.WriteLine("No products");
            }

            foreach (var item in productToBuy)
            {
                item.Examine();
                totalPrice += item.Price;
            }
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"----------------------\nTotal Price: {totalPrice} kr");
        }

        public void EndTransaction()
        {
            if (productToBuy.Count <= 0)
            {
                Console.WriteLine("You dont have any products in the cart!");
            }
            else if (moneypool >= totalPrice)
            {
                moneypool -= totalPrice;
                productsInventory = productToBuy;
                productToBuy.Clear();
                totalPrice = 0;
            }
            
        }

        public void ShowProducts()
        {
            Console.Clear ();
            foreach (var product in products)
            {

                product.Examine();
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("----      ");
            }
        }
    }
}
