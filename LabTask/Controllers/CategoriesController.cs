

namespace FirstApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        public CategoryService _categoryService { get; }

        public CategoriesController(CategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var categories = await _categoryService.GetAllAsync();

            return Ok(categories);

            // return Ok(await _categoryService.GetAll();)
        }

        [HttpGet ("{id}")]
        public async Task<IActionResult> Get(int? id)
        {
            var categoryDTO = await _categoryService.GetByIdAsync(id);

            return Ok(categoryDTO);

            // return Ok(await _categoryService.GetById(id);)
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm]PostCategoryDTO cetagoryDTO)
        {
            await _categoryService.CreateAsync(cetagoryDTO);

            return Created();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int? id, PutCategoryDTO categoryDTO)
        {
            await _categoryService.UpdateAsync(id, categoryDTO);

            return NoContent();
        }   

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int? id)
        {
            await _categoryService.DeleteAsync(id);

            return NoContent();
        }

    }
}

