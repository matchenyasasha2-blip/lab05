using lab5.Domain;
using lab5.Interfaces;

namespace lab5.Services;

public sealed class Salad : ISaladAnalyzer
{
    private readonly List<SaladIngredient> _ingredients;
    public string DishName { get; }
    public IReadOnlyList<SaladIngredient> Ingredients => _ingredients.AsReadOnly();

    public Salad(string dishName, IEnumerable<SaladIngredient> ingredients)
    {
        ArgumentNullException.ThrowIfNull(ingredients);
        DishName = string.IsNullOrWhiteSpace(dishName) ? "Овощной салат" : dishName;
        _ingredients = ingredients.ToList();
        if (_ingredients.Any(x => x is null))
            throw new ArgumentException("Ингредиент не может быть null.", nameof(ingredients));
    }

    public double GetTotalWeightGrams() => _ingredients.Sum(x => x.WeightGrams);
    public double GetTotalCalories() => _ingredients.Sum(x => x.Calories);

    // List.Sort использует IComparable<SaladIngredient>.
    public void SortByCalories() => _ingredients.Sort();

    public IReadOnlyList<Vegetable> FindVegetablesByCalorieRange(double min, double max)
    {
        if (!double.IsFinite(min) || !double.IsFinite(max) || min < 0 || min > max)
            throw new ArgumentException("Нужен диапазон: 0 <= min <= max.");
        return _ingredients.OfType<Vegetable>()
            .Where(x => x.Calories >= min && x.Calories <= max)
            .ToList().AsReadOnly();
    }
}
