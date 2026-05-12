using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RiceFlow_Management_System
{
    public class ActivityLog
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Role { get; set; }
        public string Action { get; set; }
        public DateTime Timestamp { get; set; }
    }
}