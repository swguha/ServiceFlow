using ServiceFlow.Domain.Entities;

public interface IServiceRepository
{
    Task<IEnumerable<Category>> GetCategoriesWithServicesAsync();
    Task<IEnumerable<ServiceEntity>> GetAllServicesAsync (string? categoryName = null);
    Task<IEnumerable<ServiceEntity>> GetSpecialOffersAsync();

    Task<ServiceEntity?> GetByIdAsync(Guid id);
    Task UpdateAsync(ServiceEntity service);
}