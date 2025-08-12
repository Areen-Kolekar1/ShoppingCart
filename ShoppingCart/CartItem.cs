using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingCart
{
    internal class CartItem
    {
        public int CartItemId { get; set; }
        public int Quantity { get; set; }
        public Product ItemDetails { get; set; }

        public CartItem(int id, int qty, Product product)
        {
            CartItemId = id;
            Quantity = qty;
            ItemDetails = product;
        }

        public double CalculateLineCost()
        {
            return Quantity * ItemDetails.GetDiscountPrice();
        }
    }
}
