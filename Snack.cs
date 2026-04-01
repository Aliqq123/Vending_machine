using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vending_Machine
{
    /// Represents a snack product.
    internal class Snack : Product
    {
        /// Simulates using the snack.
        public override void Use()
        {
            Console.WriteLine("crump crump");
        }

        /// Describes the snack.
        public override void Examine()
        {
            Console.WriteLine("A snack in a bag");
        }

        /// Constructor for a snack product.
        /// Name of the snack.
        /// Price in SEK.
        public Snack(string prodName, int price)
        {
            this.productName = prodName;
            this.price = price;
        }
    }
}