namespace lab5.Domain;

public abstract class SaladIngredient : IComparable<SaladIngredient>
{
    public string Name { get; }
    public double WeightGrams { get; }
    // Калорийность всей порции ингредиента.
    public double Calories { get; }

    protected SaladIngredient(string name, double weightGrams, double calories)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Название не может быть пустым.", nameof(name));
        if (!double.IsFinite(weightGrams) || weightGrams <= 0)
            throw new ArgumentOutOfRangeException(nameof(weightGrams));
        if (!double.IsFinite(calories) || calories < 0)
            throw new ArgumentOutOfRangeException(nameof(calories));
        Name = name.Trim();
        WeightGrams = weightGrams;
        Calories = calories;
    }

    public abstract string GetDescription();
    public int CompareTo(SaladIngredient? other) =>
        other is null ? 1 : Calories.CompareTo(other.Calories);
    public override string ToString() =>
        $"{Name}: {WeightGrams:F1} г, {Calories:F1} ккал. {GetDescription()}";
}
