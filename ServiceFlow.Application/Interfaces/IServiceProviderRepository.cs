using System;
using System.Threading.Tasks;
using ServiceFlow.Domain.Entities;

namespace ServiceFlow.Application.Interfaces
{
    public interface IServiceProviderRepository
    {
        Task<ServiceProvider?> GetAvailableProviderAsync(Guid categoryId, int cityId, DateTime scheduledDate, string timeSlot);
    }
}