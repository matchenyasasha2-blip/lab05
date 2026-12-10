namespace lab5.Domain;

public abstract class Vegetable : SaladIngredient
{
    public string CutStyle { get; }

    protected Vegetable(string name, double weightGrams, double calories, string cutStyle)
        : base(name, weightGrams, calories)
    {
        CutStyle = string.IsNullOrWhiteSpace(cutStyle) ? "кубиками" : cutStyle;
    }
}
