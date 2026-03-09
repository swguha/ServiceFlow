namespace ServiceFlow.Domain.Entities;

public class Category
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string IconName { get; set; } = string.Empty; // e.g., "home-outline" for UI icons
    public ICollection<ServiceEntity> Services { get; set; } = new List<ServiceEntity>();
}