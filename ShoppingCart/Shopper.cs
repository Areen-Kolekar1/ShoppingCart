using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingCart
{
    internal class Shopper
    {
        public int ShopperId { get; set; }
        public string ShopperName { get; set; }
        public List<Purchase> Orders { get; set; }

        public Shopper(int id, string name)
        {
            ShopperId = id;
            ShopperName = name;
            Orders = new List<Purchase>();
        }

        public void RegisterOrder(Purchase purchase)
        {
            Orders.Add(purchase);
        }
    }
}
