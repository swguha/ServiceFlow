using Microsoft.EntityFrameworkCore;
using ServiceFlow.Application.DTOs;
using ServiceFlow.Domain.Entities;
using ServiceFlow.Infrastructure.Persistence;

namespace ServiceFlow.Infrastructure.Repositories;


public class ServiceRepository(AppDbContext context) : IServiceRepository
{
    public async Task<IEnumerable<Category>> GetCategoriesWithServicesAsync()
    {
        return await context.Categories
            .Include(c => c.Services.Where(s => s.IsActive))
            .ToListAsync();
    }

    //public async Task<(IEnumerable<ServiceEntity> Items, int TotalCount)> GetPagedServicesAsync(int page, int pageSize, string? categoryName = null)
    //{
    //    var query = context.Services.Include(s => s.Category).Where(s => s.IsActive).AsQueryable();

    //    if (!string.IsNullOrEmpty(categoryName))
    //        query = query.Where(s => s.Category.Name == categoryName);

    //    int total = await query.CountAsync();
    //    var items = await query
    //        .OrderByDescending(s => s.CreatedAt)
    //        .Skip((page - 1) * pageSize)
    //        .Take(pageSize)
    //        .ToListAsync();

    //    return (items, total);
    //}

    public async Task<IEnumerable<ServiceEntity>> GetAllServicesAsync(string? categoryName = null)
    {
        var query = context.Services
            .Include(s => s.Category)
            .Where(s => s.IsActive)
            .AsNoTracking() // Recommended for read-only "All" fetches
            .AsQueryable();

        if (!string.IsNullOrEmpty(categoryName))
            query = query.Where(s => s.Category.Name == categoryName);

        // Return the full list without Skip/Take
        return await query
            .OrderByDescending(s => s.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<ServiceEntity>> GetSpecialOffersAsync()
    {
        return await context.Services
            .Where(s => s.IsActive && s.DiscountedPrice != null && s.DiscountedPrice < s.Price)
            .ToListAsync();
    }
    public async Task<ServiceEntity?> GetByIdAsync(Guid id)
    {
        // We do NOT use AsNoTracking here because we intend to update this entity
        return await context.Services
            .Include(s => s.Category)
            .FirstOrDefaultAsync(s => s.Id.ToString() == id.ToString());
    }

    public async Task UpdateAsync(ServiceEntity service)
    {
        context.Services.Update(service);
        await context.SaveChangesAsync();
    }

}