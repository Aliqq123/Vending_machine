using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vending_Machine
{
    /// Handles money transactions: checks if enough money is inserted and returns change.
    internal class MoneyPool
    {
        /// Calculates remaining money after a purchase.
        /// Money currently in the machine.
        /// Cost of the selected product.
        /// returns Remaining money (unchanged if insufficient funds).
        public int MoneyCalc(int currentMoney, int productCost)
        {
            if (currentMoney < productCost)
            {
                // Not enough money, return unchanged amount.
                return currentMoney;
            }
            else
            {
                // Subtract product cost and return change.
                int change = currentMoney - productCost;
                return change;
            }
        }
    }
}