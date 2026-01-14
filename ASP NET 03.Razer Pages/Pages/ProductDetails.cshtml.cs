using ASP_NET_03.Razer_Pages.Models;
using ASP_NET_03.Razer_Pages.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ASP_NET_03.Razer_Pages.Pages;

public class ProductDetailsModel : PageModel
{

    private readonly ProductServices _services;

    public ProductDetailsModel(ProductServices services)
    {
        _services = services;
    }

    public Product Product { get; set; } = default!;
    public async Task OnGetAsync(int id)
    {
        Product = await _services.GetProductByAsync(id);
    }
}
