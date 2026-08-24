
using FirstApi.Utilities.Exceptions;

namespace FirstApi.Services.Implementations
{
    public class CategoryService
    {
        private readonly IDb _context;

        public CategoryService(IDb context)
        {
            _context = context;
        }
        public async Task<IReadOnlyCollection<GetItemCategoryDTO>> GetAllAsync()
        {
            IReadOnlyCollection<GetItemCategoryDTO> categories = await _context.Categories
                .Select(c => new GetItemCategoryDTO(c.Id, c.Name)).ToListAsync();

            return categories;

            //return await _context.Categories
            //    .Select(c => new GetItemCategoryDTO(c.Id, c.Name)).ToListAsync();
        }

        public async Task<GetCategoryDTO> GetByIdAsync(int? id)
        {
            Category category = await _getCategoryAsync(id);

            IReadOnlyCollection<GetProductItemDTO> products = category.Products
                .Select(p => new GetProductItemDTO(p.Id, p.Name, p.Price)).ToList();

            GetCategoryDTO categoryDTO = new GetCategoryDTO(category.Id, category.Name, products);

            return categoryDTO;

            // return new GetCategoryDTO(category.Id, category.Name, category.Products
            //           .Select(p => new GetProductItemDTO(p.Id, p.Name, p.Price)).ToList(););
        }

        public async Task CreateAsync(PostCategoryDTO categoryDTO)
        {
            bool result = await _context.Categories.AnyAsync(c => c.Name == categoryDTO.Name);

            if (result) throw new CategoryAlreadyExistException(categoryDTO.Name);

            Category category = new Category
            {
                Name = categoryDTO.Name
            };

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(int? id, PutCategoryDTO categoryDTO)
        {
            bool result = await _context.Categories.AnyAsync(c => c.Name == categoryDTO.Name && c.Id != id);

            if (result) throw new CategoryAlreadyExistException(categoryDTO.Name);

            Category existed = await _getCategoryAsync(id);

            existed.Name = categoryDTO.Name;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int? id)
        {
            Category existed = await _getCategoryAsync(id);

            _context.Categories.Remove(existed);
            await _context.SaveChangesAsync();
        }

        private async Task<Category> _getCategoryAsync(int? id)
        {
            if (id is null || id < 1) throw new Exception("Bad Request");

            Category? category = await _context.Categories
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.Id == id) ?? throw new NotFoundException(nameof(Category), id);

            return category;
        }

    }
}
