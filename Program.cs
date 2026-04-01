namespace Vending_Machine
{
    class Program
    {
        public static void Main(string[] args)
        {
            VendingMachine vendingMachine = new VendingMachine();
            bool running = true;

            vendingMachine.Initialize();

            while (running)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\n Welcome to Anders's Vending Machine" +
                    "\n Your current amount of money in the vending machine is " + vendingMachine.Amount + "kr" +
                    "\n Please choose one of the actions below" +
                    "\n 1: Show all products" +
                    "\n 2: Insert Money" +
                    "\n 3: Purchase a product" +
                    "\n 4: Exit the Program");

                Console.WriteLine();
                int userRequest;

                while (!int.TryParse(Console.ReadLine(), out userRequest))
                {
                    Console.Write("Please choose a valid number: ");
                }

                Console.Clear();

                switch (userRequest)
                {
                    case 1:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("All the products are below:");
                        vendingMachine.ShowProducts();
                        Console.WriteLine();
                        Console.WriteLine("Press Enter to continue");
                        Console.ReadLine();
                        break;

                    case 2:
                        // Insert money loop: keep asking until valid denomination is inserted
                        while (true)
                        {
                            int insertedAmount;

                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.Write("Insert your money: ");

                            while (!int.TryParse(Console.ReadLine(), out insertedAmount))
                            {
                                Console.Write("Please put in a valid currency: ");
                            }

                            string insertMessage = vendingMachine.InsertMoney(insertedAmount);
                            Console.WriteLine(insertMessage);

                            // "scrb scrb" is the success code from InsertMoney
                            if (insertMessage.Contains("scrb scrb"))
                            {
                                break;
                            }
                        }
                        break;

                    case 3:
                        // Purchase a product
                        string purchaseMessage = vendingMachine.Purchase();
                        Console.WriteLine(purchaseMessage);
                        Console.WriteLine("Press Enter to continue...");
                        Console.ReadLine();
                        break;

                    case 4:
                        Console.ForegroundColor = ConsoleColor.White;
                        running = false;
                        vendingMachine.Finisher();
                        break;

                    default:
                        Console.ForegroundColor = ConsoleColor.DarkRed;
                        Console.WriteLine("Please choose a valid number");
                        Console.ReadLine();
                        break;
                }
            }
        }
    }
}