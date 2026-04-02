using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VendingMachine
{
    internal class Vendingmachine
    {

        // listor skapas där productsInventory är public eftersom jag vill använda den i Program.cs
        // products = alla produkter som finns i maskinen
        // productToBuy = produkter som ligger i kundens varukorg
        // productsInventory = produkter som kunden har köpt
        private List<Product> products = new List<Product>();
        private List<Product> productToBuy = new List<Product>();
        public List<Product> productsInventory = new List<Product>();

        // privat variable för moneypool för säkerhet (kan inte ändras direkt utifrån)
        private int moneypool;

        // property för att hantera moneypool på ett säkert sätt
        // kollar ifall värdet är mindre än eller lika med 0
        // ifall det är mindre än 0 så ändras inte moneypool alls
        public int Moneypool
        {
            get { return moneypool; }
            set
            {
                if (value <= 0)
                {
                    moneypool += 0; // gör inget, behåller nuvarande värde
                }
                else
                {
                    moneypool = value; // sätter nytt värde om det är giltigt
                }
            }
        }

        // funktion för att lätt kunna skapa produkter och lägga till dom i listan
        public void AddProduct(Product product)
        {
            products.Add(product);
        }

        // funktion för att hantera insättning av pengar
        // while(true) körs tills användaren skriver 0
        public void InsertMoney()
        {

            while (true)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine($"Saldo: {moneypool} kr");
                Console.WriteLine($"Accepterade valörer : 5 , 10, 20, 50");
                Console.WriteLine("Sätt in pengar (0 för att avsluta):");


                // kollar ifall användaren skrivit ett giltigt input vilket är en int
                if (int.TryParse(Console.ReadLine(), out int amount))
                {
                    // 0 för att gå tillbaka
                    if (amount == 0)
                        break;

                    // loadingscreen för realism
                    LoadingScreen.LoadingScreenFunc(250);

                    // lista för de valörer du kan sätta in
                    int[] validMoney = { 5, 10, 20, 50, 6767 };

                    // fel meddelande ifall du skriver något annat än de giltiga valörerna
                    if (!validMoney.Contains(amount))
                    {
                        Console.Clear();
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Ogiltig valör!");
                        // continue för att hoppa över resten och börja om loopen
                        continue;
                    }

                    // annars så skickas pengarna in och läggs till i moneypool
                    Moneypool += amount;
                }
                else
                {
                    // för att skicka fel meddelande vid annat input än integers
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Ogiltig input.");
                }
            }
        }


        // funktion för att hantera produkter som vill köpas
        // lägger till vald produkt i cart (productToBuy)
        public void Purchase(int productNumber)
        {
            // productNumber - 1 eftersom listor börjar på index 0
            Product product = products[productNumber - 1];
            productToBuy.Add(product);

        }

        // skapar en variabel för totalPrice
        int totalPrice = 0;

        // funktion som visar alla produkter i varukorgen
        public void ShowProductsInCart()
        {
            Console.Clear();

            // ifall inga produkter finns så visas "No products"
            if (productToBuy.Count <= 0)
            {
                Console.WriteLine("No products");
            }

            // sätter alltid värdet till 0 för att det inte ska lägga på i totalprice varje gång
            totalPrice = 0;

            // loop som visar alla produkter i cart
            // samt räknar ut totalpriset
            foreach (var item in productToBuy)
            {
                item.Examine();
                totalPrice += item.Price;
            }

            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine($"----------------------\nTotal Price: {totalPrice} kr");
        }

        // funktion för att slutföra köp
        public void EndTransaction()
        {
            // kollar om cart är tom
            if (productToBuy.Count <= 0)
            {
                Console.WriteLine("You dont have any products in the cart!");
            }

            // kollar om användaren har tillräckligt med pengar
            else if (Moneypool >= totalPrice)
            {
                // drar pengar från moneypool
                moneypool -= totalPrice;

                // flyttar alla produkter från cart till inventory
                foreach (var item in productToBuy)
                {
                    productsInventory.Add(item);
                }

                Console.WriteLine("Succesful payment");

                // tömmer cart efter köp
                productToBuy.Clear();

                // återställer totalpriset
                totalPrice = 0;
            }
            else
            {
                // visas om pengar inte räcker
                Console.WriteLine("You dont have enough money!");
            }

        }

        // visar alla produkter som finns att köpa i maskinen
        public void ShowProducts()
        {
            Console.Clear();

            // loopar igenom alla produkter i maskinen
            foreach (var product in products)
            {
                product.Examine();
                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("----      ");
            }
        }

        // visar alla produkter som användaren har köpt
        public void ShowInventory()
        {

            Console.Clear();

            // ifall inventory är tomt
            if (productsInventory.Count <= 0)
            {
                Console.WriteLine("No products");
            }

            // loopar igenom inventory och visar varje produkt med nummer
            for (int i = 0; i < productsInventory.Count; i++)
            {
                Console.WriteLine($"{i + 1}: {productsInventory[i].Name}");
            }
        }

        // funktion för att avsulta och ge pengar tillbaka
        public void ExitAndGiveChange()
        {
            Console.WriteLine($"Du får {moneypool} kr tillbaka");
        }
    }
}