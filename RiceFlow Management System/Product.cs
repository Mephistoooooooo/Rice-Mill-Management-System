using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RiceFlow_Management_System
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string RiceType { get; set; }
        public double Stock { get; set; }
        public double Price { get; set; }
        public double InitialPrice { get; set; }
        public double Threshold { get; set; }
    }
}
