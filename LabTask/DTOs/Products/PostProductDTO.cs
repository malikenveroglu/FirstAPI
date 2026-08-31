namespace FirstApi.DTOs.Products
{
    public record PostProductDTO(string Name, decimal Price, int CategoryId, DateTime StartDate, DateTime EndDate, ICollection<int> ColorIds) { }
    
}
