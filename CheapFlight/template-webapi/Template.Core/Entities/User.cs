namespace Template.Core.Entities;

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Email { get; set; } = string.Empty;
    public string HashedPassword { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // This tells Entity Framework that one User can have many PriceAlerts
    public ICollection<PriceAlert> PriceAlerts { get; set; } = new List<PriceAlert>();
}