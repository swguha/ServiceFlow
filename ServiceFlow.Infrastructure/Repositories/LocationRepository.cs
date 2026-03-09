using ServiceFlow.Application.Interfaces;
using ServiceFlow.Domain.Entities;
using ServiceFlow.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ServiceFlow.Infrastructure.Repositories
{
    public class LocationRepository : ILocationRepository
    {
        private readonly AppDbContext _context;

        public LocationRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<State>> GetActiveLocationsAsync()
        {
            // The Repository is responsible for data fetching and includes
            return await _context.States
                .Include(s => s.Cities)
                .Where(s => s.IsActive)
                .ToListAsync();
        }
    }
}