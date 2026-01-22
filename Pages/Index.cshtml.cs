namespace Partial_asp_net.Pages;

using Partial_asp_net.Interfaces;
using Partial_asp_net.Models;

using Microsoft.AspNetCore.Mvc.RazorPages;

public class IndexModel : PageModel
{
    private readonly IDrinkService _drinkService;

    public IndexModel(IDrinkService drinkService) => _drinkService = drinkService;

    public Drink SpecialOffer { get; set; } = null!;

    public void OnGet()
    {
        SpecialOffer = _drinkService.GetSpecialOffer();
    }
}