using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RiceFlow_Management_System
{
    public class Expense
    {
        public int Id { get; set; }
        public string Type { get; set; } 
        public double Amount { get; set; }
        public DateTime Date { get; set; }
        public string Notes { get; set; }
        public int MillingScheduleId { get; set; }
    }
}
