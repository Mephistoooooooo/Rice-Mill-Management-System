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

        public static List<User> Users { get; set; } = new List<User>();

        public static string CurrentUsername { get; set; } = "";
        public static string CurrentRole { get; set; } = "";
        public static int CurrentUserId { get; set; } = 0;
        public static string CurrentFullName { get; set; } = "";

        public static void LogActivity(string action)
        {
            ActivityLogs.Add(new ActivityLog
            {
                Username = CurrentUsername,
                Role = CurrentRole,
                Action = action,
                Timestamp = DateTime.Now
            });

            if (CurrentUserId > 0)
            {
                try
                {
                    DataBaseHelper.LogActivity(CurrentUserId, action, "General");
                }
                catch
                {
                }
            }
        }
    }
}
