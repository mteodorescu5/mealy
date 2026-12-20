namespace Mealy.DTOs;

public record MealSummaryDto(
    int Id, string Name, string? Category, string? Description,
    string? ImagePath, DateOnly DateCooked,
    double? AverageRating, int RatingCount);

public record RatingDto(int Id, string UserName, int Rating, string? Comment);

public record MealDetailDto(
    int Id, string Name, string? Category, string? Description,
    string? ImagePath, DateOnly DateCooked, List<RatingDto> Ratings);

public record RatingRequest(string UserName, int Rating, string? Comment);