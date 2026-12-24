using Npgsql;
using NpgsqlTypes;
using PhanurWeb.DTOs;
using System.Data;

namespace PhanurWeb.Data
{
    public class BlogRepository
    {
        private readonly NpgsqlDataSource _dataSource;

        public BlogRepository(NpgsqlDataSource dataSource)
        {
            _dataSource = dataSource;
        }

        public async Task<List<CategoryDto>> GetCategoriesAsync(
            CancellationToken cancellationToken)
        {
            const string sql = """
                SELECT
                    c.id,
                    c.name,
                    c.slug,
                    c.description,
                    c.parent_id,
                    c.created_at,
                    c.updated_at,

                    (
                        SELECT p.slug
                        FROM public.posts p
                        WHERE p.category_id = c.id
                          AND p.status = 'published'
                          AND p.type = 'domain-introduction'
                        ORDER BY p.published_at DESC, p.id
                        LIMIT 1
                    ) AS introduction_slug

                FROM public.categories c
                ORDER BY c.id;
                """;

            var categories = new List<CategoryDto>();

            await using var command = _dataSource.CreateCommand(sql);

            await using var reader = await command.ExecuteReaderAsync(cancellationToken);

            while (await reader.ReadAsync(cancellationToken))
            {
                categories.Add(new CategoryDto(
                    reader.GetInt32(0),
                    reader.GetString(1),
                    reader.GetString(2),
                    reader.IsDBNull(3) ? null : reader.GetString(3),
                    reader.IsDBNull(4) ? null : reader.GetInt32(4),
                    reader.GetDateTime(5),
                    reader.GetDateTime(6),

                    reader.IsDBNull(7) ? null : reader.GetString(7)
                    ));
            }
            return categories;
        }

        public async Task<(PostListItemDto[] Items, int Total)>
    GetPostsAsync(
        int page,
        int pageSize,
        int? categoryId,
        string sort,
        CancellationToken cancellationToken)
        {
            var items = new List<PostListItemDto>();

            long offset = (long)(page - 1) * pageSize;

            // 排序方向只允许两个固定值
            string direction =
                sort == "publishedAtAsc" ? "ASC" : "DESC";

            const string countSql = """
        SELECT COUNT(*)::int
        FROM public.posts
        WHERE status = 'published'
          AND (
              @categoryId IS NULL
              OR category_id = @categoryId
          );
        """;

            string postsSql = $"""
        SELECT
            id,
            title,
            slug,
            summary,
            type,
            category_id,
            cover_media_id,
            published_at,
            updated_at,
            content_updated_at

        FROM public.posts

        WHERE status = 'published'
          AND (
              @categoryId IS NULL
              OR category_id = @categoryId
          )

        ORDER BY published_at {direction}, id ASC

        LIMIT @pageSize
        OFFSET @offset;
        """;

            await using var connection =
                await _dataSource.OpenConnectionAsync(
                    cancellationToken
                );

            await using var transaction =
                await connection.BeginTransactionAsync(
                    IsolationLevel.RepeatableRead,
                    cancellationToken
                );

            // 查询符合条件的文章总数

            await using var countCommand =
                new NpgsqlCommand(
                    countSql,
                    connection,
                    transaction
                );

            countCommand.Parameters
                .Add("categoryId", NpgsqlDbType.Integer)
                .Value = (object?)categoryId ?? DBNull.Value;

            int total = (int)(
                await countCommand.ExecuteScalarAsync(
                    cancellationToken
                ) ?? 0
            );

            // 查询当前页文章

            await using var postsCommand =
                new NpgsqlCommand(
                    postsSql,
                    connection,
                    transaction
                );

            postsCommand.Parameters
                .Add("categoryId", NpgsqlDbType.Integer)
                .Value = (object?)categoryId ?? DBNull.Value;

            postsCommand.Parameters.AddWithValue(
                "pageSize", pageSize
            );

            postsCommand.Parameters.AddWithValue(
                "offset", offset
            );

            await using (
                var reader = await postsCommand
                    .ExecuteReaderAsync(cancellationToken))
            {
                while (await reader.ReadAsync(cancellationToken))
                {
                    items.Add(
                        new PostListItemDto(
                            reader.GetInt32(0),
                            reader.GetString(1),
                            reader.GetString(2),
                            reader.GetString(3),
                            reader.GetString(4),
                            reader.GetInt32(5),

                            reader.IsDBNull(6)
                                ? null
                                : reader.GetInt32(6),

                            reader.GetDateTime(7),
                            reader.GetDateTime(8),

                            reader.IsDBNull(9)
                                ? null
                                : reader.GetDateTime(9)
                        )
                    );
                }
            }

            await transaction.CommitAsync(cancellationToken);

            return (items.ToArray(), total);
        }

        public async Task<PostDetailDto?> GetPostBySlugAsync(
    string slug,
    CancellationToken cancellationToken)
        {
            const string sql = """
        SELECT
            id,
            title,
            slug,
            summary,
            content,
            type,
            category_id,
            cover_media_id,
            published_at,
            updated_at,
            content_updated_at,
            created_at,
            status
        FROM public.posts
        WHERE slug = @slug
          AND status = 'published'
        LIMIT 1;
        """;

            await using var command =
                _dataSource.CreateCommand(sql);

            command.Parameters.AddWithValue(
                "slug", slug
            );

            await using var reader =
                await command.ExecuteReaderAsync(
                    cancellationToken
                );

            if (!await reader.ReadAsync(cancellationToken))
            {
                return null;
            }

            return new PostDetailDto(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetString(3),
                reader.GetString(4),
                reader.GetString(5),
                reader.GetInt32(6),

                reader.IsDBNull(7)
                    ? null
                    : reader.GetInt32(7),

                reader.GetDateTime(8),
                reader.GetDateTime(9),

                reader.IsDBNull(10)
                    ? null
                    : reader.GetDateTime(10),

                reader.GetDateTime(11),
                reader.GetString(12)
            );
        }
    }
}