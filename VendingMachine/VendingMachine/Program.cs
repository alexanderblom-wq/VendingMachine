using System.Runtime.InteropServices;
using System;
using System.Runtime.CompilerServices;
using System.Threading;

namespace VendingMachine
{
    class Program
    {
        // Skapar en ny vendingmachine och loadingscreen
        static Vendingmachine vm = new Vendingmachine();
        static LoadingScreen load = new LoadingScreen();

        public static void Main(string[] args)
        {

            // Skapar 4 olika drickor, snacks och toys
            vm.AddProduct(new Drink("Cola", 15, "Classic fizzy soda", 1));
            vm.AddProduct(new Drink("Fanta", 15, "Orange flavored soda", 2));
            vm.AddProduct(new Drink("Water", 10, "Still mineral water", 3));
            vm.AddProduct(new Drink("Energy Drink", 20, "Boosts your energy", 4));

            vm.AddProduct(new Snack("Chips", 20, "Crispy salted potato chips", 5));
            vm.AddProduct(new Snack("Chocolate Bar", 18, "Sweet milk chocolate", 6));
            vm.AddProduct(new Snack("Cookies", 22, "Crunchy chocolate chip cookies", 7));
            vm.AddProduct(new Snack("Nuts", 25, "Roasted mixed nuts", 8));

            vm.AddProduct(new Toy("Teddy Bear", 25, "Soft plush teddy bear", 9));
            vm.AddProduct(new Toy("Toy Car", 30, "Small racing car toy", 10));
            vm.AddProduct(new Toy("Action Figure", 35, "Superhero action figure", 11));
            vm.AddProduct(new Toy("Puzzle", 28, "500-piece puzzle", 12));

            // Startar menyn
            ShowMenu();

        }

        // Funktion för att starta upp main menyn
        public static void ShowMenu()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Welcome to Alexanders vending machine" +
                "\nPlease choose one of the actions below" +
                "\n 1: Show all products" +
                "\n 2: Deposit money" +
                "\n 3: Purchase a product" +
                "\n 4. Inventory" +
                "\n 5: Exit the program");

            //funktion för att fråga använderan (förklaring av argument kommer vid funktionen)
            int userRequest = RequestUserAction(1, 5, false);

            // switch case för val i start menyn med funktioner för de andra menyerna
            switch (userRequest) {

                case 1:
                    ShowAllProducts(true);
                    break;

                case 2:
                    HandleMoney();
                    break;

                case 3:
                    HandlePurchase();
                    break;

                case 4:

                    HandleInventory();
                    break;

                case 5:
                    vm.ExitAndGiveChange();
                    Console.WriteLine("Press any key to continue");
                    Console.ReadKey();
                    return;
                   
            }
        }

        // funktion för att visa vad som finns i vendingmachinen. Argumentet menuOnly är en bool
        // för att antingen visa menyn med en readkey för att gå vidare eller att bara visa menyn.
        public static void ShowAllProducts(bool menuOnly)
        {
            // loadingscreen för lite realism
            LoadingScreen.LoadingScreenFunc(120);
            Console.Clear();

            // class funktion för att visa alla producter
            vm.ShowProducts();


            // här används argumentet menuOnly ifall du bara vill visa meny eller med readkey
            if (menuOnly)
            {

                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("\nPress any key to go back");
                Console.ReadKey();
                ShowMenu();
            }

        }

        // funktion för att hantera insättning av pengar.
        public static void HandleMoney()
        {
            
                    Console.Clear();
                    vm.InsertMoney();
             ShowMenu();
            
        }

        // Funktion för att hantera menyn som har med köp att göra
        public static void HandlePurchase()
        {
            Console.WriteLine(
                "\nPlease choose one of the actions below" +
                "\n 1: Add product to cart" +
                "\n 2: Checkout" +
                "\n 3: Go back");

            // frågar användaren om ett val
            int userRequest = RequestUserAction(1, 3, false);

            // switch case som använder valet som användaren skrivit in.
            switch (userRequest)
            {
                case 1:
                    while (true)
                    {
                        Console.Clear();
                        ShowAllProducts(false);
                        Console.WriteLine("Which product do you want to add to your cart? [1-12]");
                        Console.WriteLine("Type 0 to go back");

                        // frågar användaren vilken produkt den vill köpa
                        int userRequestProduct = RequestUserAction(1,12,true);

                        // kollar ifall användaren skrev 0 och i såfall går tillbaka
                        if (userRequestProduct == 0)
                        {
                            break;
                        }

                        // använder produkt valet och skickar in i purchase funktionen
                        vm.Purchase(userRequestProduct);

                    }

                    // till slut skickas du tillbaka till starten av köp menyn
                    HandlePurchase();

                    break;

                case 2:
                    vm.ShowProductsInCart();
                    Console.WriteLine(
                        "\nPlease choose one of the actions below" +
                        "\n 1: Confirm payment" +
                        "\n 2: Go Back");

                    // frågar användare om val
                    int userRequestCart = RequestUserAction(1, 2, false);

                    // switch case för om användaren vill betala eller gå tillbaka
                    switch (userRequestCart)
                    {
                        case 1:
                            vm.EndTransaction();
                            HandlePurchase();
                    
                            break;
                        case 2:
                            HandlePurchase();
                            break;
                    }
                    break;

                case 3:
                    ShowMenu();
                    break;
            }


        }


        // funktion för att hantera invetory där alla köpta varor sparas
        public static void HandleInventory()
        {
            vm.ShowInventory();
            Console.WriteLine("----------------");

            // Om inventory är tomt gå tillbaka direkt
            if (vm.productsInventory.Count == 0)
            {
                Console.WriteLine("Press any key to go back");
                Console.ReadKey();
                ShowMenu();
                return;
            }

            // frågar om värdet mellan 1 och listanst count eftersom den uppdateras när du köper något.
            int userRequest = RequestUserAction(1, vm.productsInventory.Count + 1, true);

            if (userRequest == 0)
            {
                ShowMenu();
            }
            else if (userRequest > 0)
            {
                var selectedProduct = vm.productsInventory[userRequest - 1];
                Console.WriteLine($"{selectedProduct.Use()} {selectedProduct.Name}");
                Console.WriteLine("Press any key to continue");
                Console.ReadKey();
                ShowMenu();
            }
        }

        // funktionen som hanterar användar input. Argument förklaring: int start är det minsta värdet som
        // användaren kan skriva och int end är det största värdet som kan skrivas in. bool ableToZero används
        // ifall du vill kunna skriva 0 för att gå tillbaka. Detta kommer endast funka i detta falet då start värdet alltid kommer vara 1
        public static int RequestUserAction(int start, int end, bool ableToZero)
        {

            // initialisering av variabler
            int userRequest = 0;
            bool validInput = false;

            // loop som körs tills ett validerat input skrivits.
            while (!validInput)
            {
                try
                {
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.WriteLine("Input: ");
                    userRequest = int.Parse(Console.ReadLine());

                    // sätter start värdet till 0. Detta kommer endast funka i detta falet eller fal där start är 1.
                    if (ableToZero)
                    {
                        start -= 1;
                    }

                    // kollar ifall input är mellan start och slut värdet.
                    if (userRequest >= start && userRequest <= end)
                    {
                        // ändrar värdet på validInput för att stoppa loopen och sedan returna det validerade värdet.
                        validInput = true;
                        return userRequest;
                    }
                    else
                    {
                        // fel meddelanden
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"Skriv ett nummer mellan {start}-{end}");
                    }
                }
                catch (Exception)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine($"Ogiltigt. Skriv ett nummer mellan {start}-{end}");
                }
            }

            return userRequest;
        }
    }
}
