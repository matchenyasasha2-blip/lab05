namespace lab5.Domain;

public sealed class SaladDressing : SaladIngredient
{
    public string BaseType { get; }

    public SaladDressing(string name, double weightGrams, double calories, string baseType)
        : base(name, weightGrams, calories)
    {
        BaseType = string.IsNullOrWhiteSpace(baseType) ? "масло" : baseType;
    }

    public override string GetDescription() => $"Заправка. Основа: {BaseType}.";
}
