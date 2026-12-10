using System.Text;
using lab5.Domain;
using lab5.Interfaces;
using lab5.Services;

Console.OutputEncoding = Encoding.UTF8;

SaladIngredient[] ingredients =
{
    new LeafyGreen("Руккола", 40, 10, "листьями"),
    new RootVegetable("Морковь", 80, 28, "соломкой", true),
    new RootVegetable("Редис", 60, 11.4, "кружочками", false),
    new LeafyGreen("Салат Романо", 70, 11.9, "крупно"),
    new SaladDressing("Оливковая заправка", 25, 145, "оливковое масло")
};

ISaladBuilder builder = new SaladBuilder();
builder.SetDishName("Витаминный салат");
builder.AddIngredients(ingredients);
Salad salad = builder.Build();
ISaladAnalyzer analyzer = salad;

Console.WriteLine($"=== {salad.DishName} ===");
Console.WriteLine($"Общий вес: {analyzer.GetTotalWeightGrams():F1} г");
Console.WriteLine($"Общая калорийность: {analyzer.GetTotalCalories():F1} ккал");
Console.WriteLine("\nИсходный состав:");
PrintIngredients(salad.Ingredients);

analyzer.SortByCalories();
Console.WriteLine("\nСостав по возрастанию калорийности:");
PrintIngredients(salad.Ingredients);

Console.WriteLine("\nОвощи с калорийностью порции от 10 до 20 ккал:");
var found = analyzer.FindVegetablesByCalorieRange(10, 20);
if (found.Count == 0)
    Console.WriteLine("Подходящих овощей нет.");
else
    PrintIngredients(found);

static void PrintIngredients(IEnumerable<SaladIngredient> ingredients)
{
    foreach (var ingredient in ingredients)
        Console.WriteLine(ingredient);
}
