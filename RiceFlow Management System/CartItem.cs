using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RiceFlow_Management_System
{
    public class CartItem
    {
        public Product Product { get; set; }
        public double QuantityKg { get; set; }
        public double Price { get; set; }
        public double Total => QuantityKg * Price;
    }
}
