namespace ServiceFlow.Application.Dtos
{
    public class StateResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        // This list allows the UI to instantly find cities 
        // belonging to a specific state without another API call.
        public List<CityResponseDto> Cities { get; set; } = new();
    }

    public class CityResponseDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}