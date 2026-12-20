namespace Mealy.Models;

public class Meal
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Category { get; set; }
    public string? ImagePath { get; set; }
    public DateOnly DateCooked { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<MealRating> Ratings { get; set; } = [];
}