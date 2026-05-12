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
        public static List<ActivityLog> ActivityLogs { get; set; } = new List<ActivityLog>();
        public static List<User> Users { get; set; } = new List<User>
        {
            new User { Id = 1, Username = "owner", Password = "owner123", Role = "Owner" },
            new User { Id = 2, Username = "secretary", Password = "secretary123", Role = "Secretary" },
            new User { Id = 3, Username = "staff", Password = "staff123", Role = "Staff" }
        };

        public static string CurrentUsername { get; set; } = "";
        public static string CurrentRole { get; set; } = "";

        public static int NextProductId = 1;
        public static int NextScheduleId = 1;
        public static int NextCustomerId = 1;
        public static int NextOrderId = 1;
        public static int NextExpenseId = 1;
        public static int NextLogId = 1;
        public static int NextUserId = 4;

        public static void LogActivity(string action)
        {
            ActivityLogs.Add(new ActivityLog
            {
                Id = NextLogId++,
                Username = CurrentUsername,
                Role = CurrentRole,
                Action = action,
                Timestamp = DateTime.Now
            });
        }
    }
}
