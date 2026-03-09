using System;
using System.Collections.Generic;

namespace ServiceFlow.Domain.Entities
{
    public class ServiceProvider
    {
        public Guid ServiceProviderId { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public Guid CategoryId { get; set; } // Matches your Categories table
        public int CityId { get; set; } // Replaces 'string City'
        public City City { get; set; } = null!;
        public bool IsActive { get; set; } = true;

        // Navigation properties
        public Category Category { get; set; } = null!;
        public ICollection<BookingItem> BookingItems { get; set; } = new List<BookingItem>();
    }
}