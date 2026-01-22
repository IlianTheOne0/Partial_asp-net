namespace Partial_asp_net.Services;

using Partial_asp_net.Interfaces;
using Partial_asp_net.Models;

public class DrinkService : IDrinkService
{
    private readonly List<Drink> _availableCoffees = new List<Drink>()
    {
        new Drink
        (
            "Espresso",
            "Strong and bold espresso shot.",
            2.00m
        ),
        new Drink
        (
            "Cappuccino",
            "Espresso with steamed milk and a deep layer of foam.",
            3.50m
        ),
        new Drink
        (
            "Latte",
            "Espresso with steamed milk and a light layer of foam.",
            3.75m
        ),
        new Drink
        (
            "Mocha",
            "Espresso with chocolate syrup, steamed milk, and whipped cream.",
            4.00m
        ),
        new Drink
        (
            "Americano",
            "Espresso diluted with hot water for a lighter flavor.",
            2.50m
        )
    };
    private readonly Drink _specialOffer = new Drink
    (
        "Caramel Macchiato",
        "Freshly steamed milk with vanilla-flavored syrup marked with espresso and topped with caramel drizzle.",
        4.50m
    );

    public List<Drink> GetCoffeeList() => new List<Drink>(_availableCoffees);
    public Drink GetSpecialOffer() => new Drink(_specialOffer.Name, _specialOffer.Description, _specialOffer.Price);
}