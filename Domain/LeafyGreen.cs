namespace lab5.Domain;

public sealed class LeafyGreen : Vegetable
{
    public LeafyGreen(string name, double weightGrams, double calories, string cutStyle)
        : base(name, weightGrams, calories, cutStyle) { }

    public override string GetDescription() =>
        $"Листовой овощ. Нарезка: {CutStyle}.";
}
