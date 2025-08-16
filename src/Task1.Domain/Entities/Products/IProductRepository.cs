namespace Task1.Entities.Products
{
    public interface IProductRepository
    {
        Task<Product> AddAsync(Product input);

        Task<List<Product>> GetAllAsync();

        Task<Product> GetByIdAsync(int id);

        Task DeleteAsync(int id);

        Task SaveChangesAsync();
    }
}
