using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ServiceFlow.Application.Interfaces;
using ServiceFlow.Domain.Entities;
using ServiceFlow.Infrastructure.Persistence;

namespace ServiceFlow.Infrastructure.Repositories
{
    public class ServiceProviderRepository : IServiceProviderRepository
    {
        private readonly AppDbContext _context;

        public ServiceProviderRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ServiceProvider?> GetAvailableProviderAsync(Guid categoryId, int cityId, DateTime scheduledDate, string timeSlot)
        {
            return await _context.ServiceProviders
                // 1. Filter by correct CityId and skill (Category)
                .Where(p => p.CityId == cityId && p.CategoryId == categoryId && p.IsActive)

                // 2. Ensure they aren't already working this exact shift
                .Where(p => !p.BookingItems.Any(b =>
                    b.ScheduledAt.Date == scheduledDate.Date &&
                    b.TimeSlot == timeSlot))

                // 3. Load Balancer: Order by the LEAST amount of active/future jobs
                .OrderBy(p => p.BookingItems.Count(b => b.ScheduledAt >= DateTime.UtcNow))

                .FirstOrDefaultAsync();
        }
    }
    }