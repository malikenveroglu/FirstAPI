
namespace FirstApi.DTOs.Categories
{
    public record GetCategoryDTO(int Id, string Name, IReadOnlyCollection<GetProductItemDTO> ProductDTOs) { }
}
