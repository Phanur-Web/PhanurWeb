namespace PhanurWeb.DTOs
{
    public record PostDetailDto(
        int Id,
        string Title,
        string Slug,
        string Summary,
        string Content,
        string Type,
        int CategoryId,
        int? CoverMediaId,
        DateTime PublishedAt,
        DateTime UpdatedAt,
        DateTime? ContentUpdatedAt,
        DateTime CreatedAt,
        string Status
    );
}