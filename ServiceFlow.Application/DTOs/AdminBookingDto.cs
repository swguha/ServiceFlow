using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceFlow.Application.DTOs
{
    public class AdminBookingDto
    {
        public Guid Id { get; set; }
        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }
        public string ServiceSummary { get; set; } // e.g., "Deep Cleaning, Sofa Wash"
        public string Status { get; set; } // Pending, Confirmed, etc.
        public decimal TotalAmount { get; set; }
        public DateTime BookingDate { get; set; }
        public string Address { get; set; }
    }
}
