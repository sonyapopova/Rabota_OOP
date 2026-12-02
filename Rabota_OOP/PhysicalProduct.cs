namespace Marketplace.Domain;

public class PhysicalProduct : Product
{
    private double weightKg;

    public string WarehouseCode { get; init; } = string.Empty;

    public double WeightKg
    {
        get => weightKg;
        init
        {
            EnsureWeight(value);
            weightKg = value;
        }
    }

    public override string GetInfo()
    {
        return $"{base.GetInfo()}, Вес: {WeightKg} кг, Склад: {WarehouseCode}";
    }

    private static void EnsureWeight(double weightKg)
    {
        if (weightKg <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(weightKg),
                "Вес товара должен быть больше нуля.");
        }
    }
}