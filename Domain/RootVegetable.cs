namespace lab5.Domain;

public sealed class RootVegetable : Vegetable
{
    public bool IsPeeled { get; }

    public RootVegetable(string name, double weightGrams, double calories,
        string cutStyle, bool isPeeled)
        : base(name, weightGrams, calories, cutStyle)
    {
        IsPeeled = isPeeled;
    }

    public override string GetDescription() =>
        $"Корнеплод. Нарезка: {CutStyle}. Очищен: {(IsPeeled ? "да" : "нет")}.";
}
