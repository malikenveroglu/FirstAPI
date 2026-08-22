using FirstApi.DAL;
using FirstApi.DTOs;
using FirstApi.DTOs.Categories;
using FirstApi.DTOs.Products;
using FirstApi.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using static System.Net.Mime.MediaTypeNames;

namespace FirstApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CategoriesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _context.Categories
                .Select(c => new GetItemCategoryDTO(c.Id, c.Name))
                .ToListAsync());
        }

        [HttpGet ("{id}")]
        public async Task<IActionResult> Get(int? id)
        {
            if (id is null || id < 1) return BadRequest();

            Category? category = await _context.Categories.Include(c => c.Products).FirstOrDefaultAsync(c => c.Id == id);

            if (category is null) return NotFound();

            return Ok
                (new GetCategoryDTO
                    (
                        category.Id,
                        category.Name,
                        category.Products
                    .Select(p => new GetProductItemDTO(p.Id, p.Name, p.Price)).ToList()
                    )
                );
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm]PostCategoryDTO cetagoryDTO)
        {
            Category category = new Category
            {
                Name = cetagoryDTO.Name
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return Created();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromForm]int? id, PutCategoryDTO categoryDTO)
        {
            if (id < 1 || id is null) return BadRequest();

            Category? existed = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);

            if (existed is null) return NotFound();

            existed.Name = categoryDTO.Name;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id < 1 || id is null) return BadRequest();

            Category? existed = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);

            if (existed is null) return NotFound();

            _context.Categories.Remove(existed);
            await _context.SaveChangesAsync();

            return NoContent();
        }

    }
}

