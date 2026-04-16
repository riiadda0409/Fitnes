namespace Fitnes.Models;

public class SubscriptionPlan
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public required string Name { get; set; }
    public bool IsUnlimited { get; set; }
    public int SessionsCount { get; set; }
    public decimal Price { get; set; }
    public int DurationDays { get; set; }

    public override string ToString() => Name;
}
