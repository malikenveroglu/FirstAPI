using FirstApi.DTOs.Products;

namespace FirstApi.DTOs.Categories
{
    public record GetCategoryDTO(int Id, string Name, List<GetProductItemDTO> ProductDTOs) { }
}
