using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RiceFlow_Management_System
{
    public static class AppData
    {
        public static List<Product> Products { get; set; } = new List<Product>();
        public static List<MillingSchedule> Schedules { get; set; } = new List<MillingSchedule>();
        public static List<Order> Orders { get; set; } = new List<Order>();
        public static List<Expense> Expenses { get; set; } = new List<Expense>();

        public static int NextProductId = 1;
        public static int NextScheduleId = 1;
        public static int NextCustomerId = 1;
        public static int NextOrderId = 1;
        public static int NextExpenseId = 1;
    }
}
