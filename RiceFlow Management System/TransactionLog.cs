using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RiceFlow_Management_System
{
    public class TransactionLog
    {
        public int TransactionId { get; set; }
        public int? OrderId { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; }
        public string TransactionType { get; set; }
        public DateTime Date { get; set; }
        public double QuantityKg { get; set; }
        public double PricePerKg { get; set; }
        public double TotalAmount { get; set; }
        public string Status { get; set; }
        public string SessionId { get; set; }
    }
}
