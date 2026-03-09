using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceFlow.Application.DTOs
{
    public class ServiceUpdateDto
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public int? DurationInMinutes { get; set; }
        public decimal? Price { get; set; }
        public decimal? DiscountedPrice { get; set; }
        public bool? IsActive { get; set; }
        public bool? IsDiscounted { get; set; }
    }
}
