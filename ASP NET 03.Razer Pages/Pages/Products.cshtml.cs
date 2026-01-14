
using ASP_NET_03.Razer_Pages.Models;
using ASP_NET_03.Razer_Pages.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ASP_NET_03.Razer_Pages.Pages;

public class ProductsModel : PageModel
{
    private readonly ProductServices _services;

    public ProductsModel(ProductServices services)
    {
        _services = services;
    }

    public IEnumerable<Product> Products { get; set; }
        = Enumerable.Empty<Product>();
    public async Task OnGetAsync()
    {
        Products = await _services.GetProductsAsync();
    }
}
