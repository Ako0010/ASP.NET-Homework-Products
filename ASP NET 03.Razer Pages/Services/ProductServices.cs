using ASP_NET_03.Razer_Pages.Data;
using ASP_NET_03.Razer_Pages.Models;
using Bogus;

namespace ASP_NET_03.Razer_Pages.Services;

public class ProductServices
{
    private readonly IProductRepostitory _repostitory;

    public ProductServices(IProductRepostitory repostitory)
    {
        _repostitory = repostitory;
    }

    public Product AddProduct(Product product)
    {
        var faker = new Faker<Product>().RuleFor(p => p.Id, f => f.Random.Int(1));
        product.Id = faker.Generate().Id;
        if (product.Count > 0) product.isAvailable = true;
            _repostitory.AddProduct(product);
        return product;
        }

    public async Task<Product> GetProductByAsync(int id) => await _repostitory.GetProductByAsync(id);
    public async Task<IEnumerable<Product>> GetProductsAsync() => await _repostitory.GetProductsAsync();
};
