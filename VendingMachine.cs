using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vending_Machine
{
    /// <summary>
    /// Main vending machine logic: holds products, handles purchases, money insertion.
    /// </summary>
    internal class VendingMachine
    {
        protected List<Product> product = new List<Product>();
        protected MoneyPool moneyPool = new MoneyPool();
        protected List<Product> purchases = new List<Product>();

        private int amount;
        /// <summary>
        /// Current amount of money inserted into the machine.
        /// </summary>
        public int Amount
        {
            get { return amount; }
        }

        /// <summary>
        /// Initializes the vending machine with a predefined list of products.
        /// </summary>
        public void Initialize()
        {
            product.Add(new Snack("Oatly", 15));
            product.Add(new Snack("Protein Bar", 20));
            product.Add(new Snack("Kanel Bulle", 9));
            product.Add(new Drinks("Cola", 15));
            product.Add(new Drinks("Fanta Exotic", 15));
            product.Add(new EnergiDrinks("Celcius", 20));
            product.Add(new EnergiDrinks("PowerKing", 10));
            product.Add(new EnergiDrinks("RedBull", 20));
            product.Add(new Toy("Rabbit Doll", 40));
            product.Add(new Toy("Fidget Spinner", 20));
        }

        /// Displays all available products with index, name, and price.
        public void ShowProducts()
        {
            for (int i = 0; i < product.Count; i++)
            {
                Console.WriteLine($"{i + 1}: {product[i].ProductName}, {product[i].Price}kr");
            }
        }

        /// Handles the purchase process: asks for product number, checks funds, and executes purchase.
        /// returns Status message for the purchase attempt.
        public string Purchase()
        {
            int previousAmount = this.amount;

            Console.Write("Enter the product number: ");
            int productChoice;

            while (!int.TryParse(Console.ReadLine(), out productChoice))
            {
                Console.Write("Please type only the product number: ");
            }

            // Validate product number
            if (productChoice <= product.Count && 0 <= productChoice - 1)
            {
                // Show selected product
                Console.WriteLine(product[productChoice - 1].ProductName + ", " + product[productChoice - 1].Price + "kr");
                Console.WriteLine("Press Enter to continue...");
                Console.ReadLine();

                // Attempt to deduct money
                this.amount = moneyPool.MoneyCalc(this.amount, product[productChoice - 1].Price);

                // If amount hasn't changed, insufficient funds
                if (previousAmount == this.amount)
                {
                    return $"You only have {this.amount}kr";
                }
                else
                {
                    string examineChoice;

                    Console.WriteLine($"You bought a {product[productChoice - 1].ProductName}, Do you want to examine it? y/n");
                    examineChoice = Console.ReadLine()?.Trim().ToLower();

                    while (!(examineChoice == "y" || examineChoice == "n"))
                    {
                        Console.WriteLine("Please only input y/n");
                        examineChoice = Console.ReadLine()?.Trim().ToLower();
                        Console.Clear();
                    }

                    if (examineChoice == "y")
                    {
                        product[productChoice - 1].Examine();
                        Console.WriteLine("Press Enter to continue...");
                        Console.ReadLine();
                    }
                    Console.Clear();

                    // Add purchased product to list for later use
                    purchases.Add(product[productChoice - 1]);
                    return $"Now you have {this.amount}kr";
                }
            }
            else
            {
                return "This product number does not exist";
            }
        }

        /// Inserts money into the vending machine. Only accepts specific denominations.
        /// Amount to insert.
        /// returns Success message or error if invalid denomination.
        public string InsertMoney(int amount)
        {
            if (amount != 0 && amount != 5 && amount != 10 && amount != 20 && amount != 50 && amount != 100)
            {
                return "The Vending Machine can only accept 5kr or 10kr coins or 20kr, 50kr, 100kr papers";
            }
            else
            {
                this.amount = this.amount + amount;
                return "scrb scrb"; // Indicates success
            }
        }

        /// Ends the session: returns change and allows the user to "use" each purchased product.
        public void Finisher()
        {
            string useChoice;
            Console.WriteLine($"Your change is {this.amount}kr");
            Console.WriteLine("Press Enter to continue...");
            Console.ReadLine();

            foreach (Product item in purchases)
            {
                Console.WriteLine($"You bought a {item.ProductName}, Do you want to use it? y/n");
                useChoice = Console.ReadLine()?.Trim().ToLower();

                while (!(useChoice == "y" || useChoice == "n"))
                {
                    Console.WriteLine("Please only input y/n");
                    useChoice = Console.ReadLine()?.Trim().ToLower();
                    Console.Clear();
                }

                if (useChoice == "y")
                {
                    item.Use();
                    Console.WriteLine("Press Enter to continue...");
                    Console.ReadLine();
                }
                Console.Clear();
            }
        }
    }
}