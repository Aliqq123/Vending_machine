using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vending_Machine
{
    /// Represents an energy drink (inherits from Drinks).
    internal class EnergiDrinks : Drinks
    {
        /// Constructor for an energy drink.

        public EnergiDrinks(string prodName, int price) : base(prodName, price)
        {
        }
    }
}