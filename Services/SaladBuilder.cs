using lab5.Domain;
using lab5.Interfaces;

namespace lab5.Services;

public sealed class SaladBuilder : ISaladBuilder
{
    private readonly List<SaladIngredient> _ingredients = new();
    private string _dishName = "Овощной салат";

    public void SetDishName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Название не может быть пустым.", nameof(name));
        _dishName = name.Trim();
    }

    public void AddIngredient(SaladIngredient ingredient)
    {
        ArgumentNullException.ThrowIfNull(ingredient);
        _ingredients.Add(ingredient);
    }

    public void AddIngredients(IEnumerable<SaladIngredient> ingredients)
    {
        ArgumentNullException.ThrowIfNull(ingredients);
        foreach (var ingredient in ingredients)
            AddIngredient(ingredient);
    }

    public Salad Build()
    {
        var salad = new Salad(_dishName, _ingredients);
        Reset();
        return salad;
    }

    public void Reset()
    {
        _ingredients.Clear();
        _dishName = "Овощной салат";
    }
}
