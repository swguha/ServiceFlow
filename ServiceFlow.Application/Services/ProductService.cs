using Microsoft.EntityFrameworkCore;
using ServiceFlow.Application.DTOs;

namespace ServiceFlow.Application.Services;

public interface IProductService
{
    Task<IEnumerable<ServiceResponseDto>> GetSpecialOffers();
    Task<IEnumerable<ServiceResponseDto>> GetAllServices( string? category = null);

    Task<bool> UpdateServiceAsync(Guid id, ServiceUpdateDto dto);
}

public class ProductService(IServiceRepository repository) : IProductService
{
    public async Task<IEnumerable<ServiceResponseDto>> GetSpecialOffers()
    {
        var services = await repository.GetSpecialOffersAsync();
        return services.Select(MapToDto);
    }

    //public async Task<PagedResult<ServiceResponseDto>> GetAllServices(int page, int pageSize, string? category = null)
    //{
    //    var (items, total) = await repository.GetPagedServicesAsync(page, pageSize, category);
    //    return new PagedResult<ServiceResponseDto>(items.Select(MapToDto), total, page, pageSize);
    //}

    public async Task<IEnumerable<ServiceResponseDto>> GetAllServices(string? category = null)
    {
        var items = await repository.GetAllServicesAsync(category);

        // Map to DTOs (using AutoMapper or manual mapping)
        return items.Select(MapToDto);
    }
    private static ServiceResponseDto MapToDto(Domain.Entities.ServiceEntity s)
    {
        return new ServiceResponseDto
        {
            Id = s.Id,
            Name = s.Name,
            CategoryName = s.Category?.Name ?? "General",
            Description = s.Description,
            DurationMinutes = s.DurationMinutes,
            Price = s.Price,
            DiscountedPrice = s.DiscountedPrice,
            IsDiscounted = s.DiscountedPrice.HasValue && s.DiscountedPrice < s.Price,
            CreatedAt = s.CreatedAt,
            CategoryId = s.Category?.Id.ToString() 
            
        };
    }

    public async Task<bool> UpdateServiceAsync(Guid id, ServiceUpdateDto dto)
    {
        var service = await repository.GetByIdAsync(id);
        if (service == null) return false;

        // Business Logic: If price changes, we might need to recalculate status
        if (dto.Name != null) service.Name = dto.Name;
        if (dto.Description != null) service.Description = dto.Description;
        if (dto.Price.HasValue) service.Price = dto.Price.Value;
        if (dto.DiscountedPrice.HasValue) service.DiscountedPrice = dto.DiscountedPrice.Value;
        if (dto.IsActive.HasValue) service.IsActive = dto.IsActive.Value;

        await repository.UpdateAsync(service);
        return true;
    }
}