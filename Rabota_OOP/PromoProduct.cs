namespace Marketplace.Domain;

public class PromoProduct : Product
{
    private int discountPercent;

    public int DiscountPercent
    {
        get => discountPercent;
        init
        {
            EnsureDiscount(value);
            discountPercent = value;
        }
    }

    public new string GetInfo()
    {
        return $"{base.GetInfo()}, Скидка: {DiscountPercent}%";
    }

    public string ExplainDifference()
    {
        return "override переопределяет метод базового класса (сохраняя полиморфизм), а new скрывает его, создавая независимый метод в классе-наследнике.";
    }

    private static void EnsureDiscount(int discountPercent)
    {
        if (discountPercent < 0 || discountPercent > 50)
        {
            throw new ArgumentOutOfRangeException(
                nameof(discountPercent),
                "Скидка должна быть от 0 до 50%.");
        }
    }
}