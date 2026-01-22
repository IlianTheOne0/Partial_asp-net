namespace Partial_asp_net.Interfaces;

using Partial_asp_net.Models;

public interface IDrinkService
{
    Drink GetSpecialOffer();
    List<Drink> GetCoffeeList();
}