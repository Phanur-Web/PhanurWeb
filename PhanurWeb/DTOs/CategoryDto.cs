namespace PhanurWeb.DTOs
{
    public record CategoryDto(
        int Id,
        string Name,
        string slug,
        string? Description,
        int? ParentId,
        DateTime CreatedAt,
        DateTime UpdatedAt,
        string? IntroductionSlug = null
        );
}