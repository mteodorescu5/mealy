namespace Mealy.models;

public class Meal
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Category { get; set; } // e.g., Chicken, Pasta, Quick Weeknight
    public string? PhotoPath { get; set; }
    public DateOnly DateCooked { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public string? CookingNotes { get; set; } // Tweaks for next time

    public List<MealRating> Ratings { get; set; } = [];
}

public class MealRating
{
    public int Id { get; set; }
    public int MealId { get; set; }
    public Meal Meal { get; set; } = null!;
    public string PersonName { get; set; } = string.Empty; // "Me" / "Her" (or your names)
    public int Score { get; set; } // 1 to 10 (or 1 to 5)
    public string? Comment { get; set; }
    public bool WouldMakeAgain { get; set; } = true;
}