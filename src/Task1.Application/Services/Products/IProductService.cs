using Task1.Dtos.Products;

namespace Task1.Services.Products
{
    public interface IProductService
    {
        Task<ProductDto> CreateAsync(ProductDto input);

        Task<List<ProductDto>> GetAllAsync();

        Task<ProductDto> GetByIdAsync(int id);

        Task<bool> DeleteAsync(int id);
    }
}
