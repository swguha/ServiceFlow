using ServiceFlow.Application.Dtos;
using ServiceFlow.Application.Interfaces;

namespace ServiceFlow.Services
{
    public class LocationService 
    {
        private readonly ILocationRepository _locationRepository;

        public LocationService(ILocationRepository locationRepository)
        {
            _locationRepository = locationRepository;
        }

        public async Task<IEnumerable<StateResponseDto>> GetOperatingLocationsAsync()
        {
            var states = await _locationRepository.GetActiveLocationsAsync();

            // Mapping logic happens here in the Service layer
            return states.Select(s => new StateResponseDto
            {
                Id = s.Id,
                Name = s.Name,
                Cities = s.Cities
                    .Where(c => c.IsActive)
                    .Select(c => new CityResponseDto
                    {
                        Id = c.Id,
                        Name = c.Name
                    }).ToList()
            });
        }
    }
}