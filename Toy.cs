using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vending_Machine
{
    /// Represents a toy product.
    internal class Toy : Product
    {
        /// Simulates using the toy.
        public override void Use()
        {
            Console.WriteLine("No sound");
        }

        /// Describes the toy.
        public override void Examine()
        {
            Console.WriteLine("A toy");
        }

        /// Constructor for a toy product.

        public Toy(string prodName, int price)
        {
            this.productName = prodName;
            this.price = price;
        }
    }
}