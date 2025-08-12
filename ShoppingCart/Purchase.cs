using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingCart
{
    internal class Purchase
    {
        public int PurchaseId { get; set; }
        public DateTime PurchaseDate { get; set; }
        public List<CartItem> ProductList { get; set; }

        public Purchase(int id, DateTime date)
        {
            PurchaseId = id;
            PurchaseDate = date;
            ProductList = new List<CartItem>();
        }

        public void InsertItem(CartItem item)
        {
            ProductList.Add(item);
        }

        public double GetTotalPrice()
        {
            double sum = 0;
            foreach (var itm in ProductList)
            {
                sum += itm.CalculateLineCost();
            }
            return sum;
        }
    }
}
