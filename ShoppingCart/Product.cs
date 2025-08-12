using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingCart
{
    internal class Product
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public double OriginalPrice { get; set; }
        public double DiscountRate { get; set; }

        public Product(int id, string name, double price, double discountRate)
        {
            ProductId = id;
            Name = name;
            OriginalPrice = price;
            DiscountRate = discountRate;
        }

        public double GetDiscountPrice()
        {
            return OriginalPrice - (OriginalPrice * DiscountRate / 100);
        }
    }

}

