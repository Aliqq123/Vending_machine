using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vending_Machine
{
    /// Base class for all vending machine products.
    internal class Product
    {
        protected string productName;
        protected int price;

        /// Virtual method to describe how to use the product.
        public virtual void Use()
        {
            Console.WriteLine("");
        }

        /// Virtual method to examine the product.
        public virtual void Examine()
        {
            Console.WriteLine("");
        }

        /// Gets the product name.
        public string ProductName
        {
            get { return productName; }
        }

        /// Gets the product price.
        public int Price
        {
            get { return price; }
        }
    }
}