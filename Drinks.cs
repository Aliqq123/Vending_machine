using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vending_Machine
{
    /// Represents a drink product.
    internal class Drinks : Product
    {
        /// Simulates using the drink.
        public override void Use()
        {
            Console.WriteLine("Clump clump");
        }

        /// Describes the drink.
        public override void Examine()
        {
            Console.WriteLine("A fizzy bottle can");
        }

        /// Constructor for a drink product.
        /// Name of the drink.
        /// Price in SEK.
        public Drinks(string prodName, int price)
        {
            this.productName = prodName;
            this.price = price;
        }
    }
}