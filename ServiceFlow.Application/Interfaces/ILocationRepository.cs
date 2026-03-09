using ServiceFlow.Domain.Entities;

namespace ServiceFlow.Application.Interfaces
{
    public interface ILocationRepository
    {
        Task<IEnumerable<State>> GetActiveLocationsAsync();
    }
}