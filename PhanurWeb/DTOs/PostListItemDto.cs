namespace PhanurWeb.DTOs
{
    public record PostListItemDto(
        int Id,
        string Title,
        string Slug,
        string Summary,
        string Type,
        int CategoryId,
        int? CoverMediaId,
        DateTime PublishedAt,
        DateTime UpdatedAt,
        DateTime? ContentUpdateAt
    );
}