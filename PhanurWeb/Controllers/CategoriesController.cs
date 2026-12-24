using Microsoft.AspNetCore.Mvc;
using PhanurWeb.Data;
using PhanurWeb.DTOs;

namespace PhanurWeb.Controllers
{
    [ApiController]
    [Route("api/v1/categories")]
    public class CategoriesController : ControllerBase
    {
        private readonly BlogRepository _repository;

        public CategoriesController(BlogRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _repository.GetCategoriesAsync(CancellationToken.None);

            return Ok(categories);
        }
    }
}
