namespace Partial_asp_net.Models;

public class Drink
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }

    public Drink(string name, string description, decimal price)
    {
        Name = name;
        Description = description;
        Price = price;
    }
    public Drink(string name, decimal price) : this(name, string.Empty, price) { }
}