using Microsoft.AspNetCore.Mvc;
using PhanurWeb.Data;
using PhanurWeb.DTOs;

namespace PhanurWeb.Controllers
{
    [ApiController]
    [Route("api/v1/posts")]
    public class PostsController : ControllerBase
    {
        private readonly BlogRepository _repository;

        public PostsController(BlogRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetPosts(
            CancellationToken cancellationToken,
            int page = 1,
            int pageSize = 10,
            int? categoryId = null,
            string sort = "publishedAtDesc")
        {
            // 分页参数验证

            if (page < 1 ||
                pageSize < 1 ||
                pageSize > 100)
            {
                return Problem(
                    statusCode: 400,
                    title: "分页参数无效"
                );
            }

            if (categoryId.HasValue &&
                categoryId.Value < 1)
            {
                return Problem(
                    statusCode: 400,
                    title: "分类编号无效"
                );
            }

            if (sort != "publishedAtDesc" &&
                sort != "publishedAtAsc")
            {
                return Problem(
                    statusCode: 400,
                    title: "排序参数无效"
                );
            }

            // 从PostgreSQL数据库中获取文章列表

            var result = await _repository.GetPostsAsync(
                page,
                pageSize,
                categoryId,
                sort,
                cancellationToken
            );

            // 返回响应

            return Ok(new
            {
                items = result.Items,
                page,
                pageSize,
                total = result.Total
            });
        }

        [HttpGet("by-slug/{slug}")]
        public async Task<IActionResult> GetPostBySlug(
    string slug,
    CancellationToken cancellationToken)
        {
            var post =
                await _repository.GetPostBySlugAsync(
                    slug,
                    cancellationToken
                );

            if (post is null)
            {
                return Problem(
                    statusCode: 404,
                    title: "文章不存在或尚未发布"
                );
            }

            return Ok(post);
        }
    }
}
