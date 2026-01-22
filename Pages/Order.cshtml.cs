namespace Partial_asp_net.Pages;

using Partial_asp_net.Interfaces;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

public class OrderModel : PageModel
{
    private readonly IDrinkService _drinkService;

    public OrderModel(IDrinkService drinkService) => _drinkService = drinkService;

    [BindProperty] public string CustomerName { get; set; } = string.Empty;
    [BindProperty] public string SelectedDrink { get; set; } = string.Empty;
    [BindProperty] public string? Comments { get; set; }

    public List<SelectListItem> CoffeeOptions { get; set; } = new();

    public bool IsProcessed { get; set; }

    public void OnGet()
    {
        LoadCoffees();
    }

    public void OnPost()
    {
        if (!ModelState.IsValid) { LoadCoffees(); return; }

        IsProcessed = true;
    }

    private void LoadCoffees() => CoffeeOptions = _drinkService.GetCoffeeList().Select(coffee => new SelectListItem { Value = coffee.Name, Text = coffee.Name }).ToList();
}