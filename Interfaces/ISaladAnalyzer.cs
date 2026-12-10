using lab5.Domain;

namespace lab5.Interfaces;

public interface ISaladAnalyzer
{
    double GetTotalWeightGrams();
    double GetTotalCalories();
    void SortByCalories();
    IReadOnlyList<Vegetable> FindVegetablesByCalorieRange(double min, double max);
}
