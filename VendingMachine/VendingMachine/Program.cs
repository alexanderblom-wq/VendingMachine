using System.Runtime.InteropServices;
using System;
using System.Runtime.CompilerServices;
using System.Threading;

namespace VendingMachine
{
    class Program
    {

        static Vendingmachine vm = new Vendingmachine();
        static LoadingScreen load = new LoadingScreen();

        public static void Main(string[] args)
        {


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

            ShowMenu();

        }

        public static void ShowMenu()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("Welcome to Alexanders vending machine" +
                "\nPlease choose one of the actions below" +
                "\n 1: Show all products" +
                "\n 2: Deposit money" +
                "\n 3: Purchase a product" +
                "\n 4: Exit the program");

            int userRequest = RequestUserAction(1, 4, false);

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
                    return;
                   
            }
        }


        public static void ShowAllProducts(bool menuOnly)
        {
            LoadingScreen.LoadingScreenFunc(120);
            Console.Clear();
            vm.ShowProducts();

            if (menuOnly)
            {

                Console.ForegroundColor = ConsoleColor.White;
                Console.WriteLine("\nPress any key to go back");
                Console.ReadKey();
                ShowMenu();
            }

        }
        public static void HandleMoney()
        {
            
                    Console.Clear();
                    vm.InsertMoney();
             ShowMenu();
            
        }

        public static void HandlePurchase()
        {
            Console.WriteLine(
                "\nPlease choose one of the actions below" +
                "\n 1: Add product to cart" +
                "\n 2: Checkout" +
                "\n 3: Go back");

            int userRequest = RequestUserAction(1, 3, false);

            switch (userRequest)
            {
                case 1:
                    while (true)
                    {
                        Console.Clear();
                        ShowAllProducts(false);
                        Console.WriteLine("Which product do you want to add to your cart? [1-12]");
                        Console.WriteLine("Type 0 to go back");
                        int userRequestProduct = RequestUserAction(1,12,true);

                        if (userRequestProduct == 0)
                        {
                            break;
                        }

                        vm.Purchase(userRequestProduct);

                    }

                    HandlePurchase();

                    break;

                case 2:
                    vm.ShowProductsInCart();
                    Console.WriteLine(
                        "\nPlease choose one of the actions below" +
                        "\n 1: Confirm payment" +
                        "\n 2: Go Back");

                    int userRequestCart = RequestUserAction(1, 2, false);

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

        public static int RequestUserAction(int start, int end, bool ableToZero)
        {

            int userRequest = 0;
            bool validInput = false;

            while (!validInput)
            {
                try
                {
                    Console.ForegroundColor = ConsoleColor.White;
                    Console.WriteLine("Input: ");
                    userRequest = int.Parse(Console.ReadLine());

                    if (ableToZero)
                    {
                        start -= 1;
                    }

                    if (userRequest >= start && userRequest <= end)
                    {
                        validInput = true;
                        return userRequest;
                    }
                    else
                    {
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
