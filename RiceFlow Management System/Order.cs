using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RiceFlow_Management_System
{
    public class Order
    {
        public int Id { get; set; }
        public Customer Customer { get; set; }
        public Product Product { get; set; }
        public double QuantityKg { get; set; }
        public double TotalAmount { get; set; }
        public DateTime Date { get; set; }
        public string Status { get; set; }
        public string SessionId { get; set; }
    }
}
