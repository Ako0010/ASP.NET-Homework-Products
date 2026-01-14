using ASP_NET_03.Razer_Pages.Models;

namespace ASP_NET_03.Razer_Pages.Data;

public interface IProductRepostitory
{
    public Product AddProduct(Product product);
    public Task<Product> GetProductByAsync(int id);
    public Task<IEnumerable<Product>> GetProductsAsync();
}
