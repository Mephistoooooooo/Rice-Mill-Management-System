using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RiceFlow_Management_System
{
    public class MillingSchedule
    {
        public int Id { get; set; }
        public Customer Customer { get; set; }
        public DateTime ScheduleDate { get; set; }
        public DateTime DeliveryDate { get; set; }
        public string MillingType { get; set; }
        public double QuantityKg { get; set; }
        public string Status { get; set; }
    }
}
