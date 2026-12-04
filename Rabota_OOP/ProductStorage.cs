using Marketplace.Domain;

namespace Marketplace.Services;

public class ProductStorage
{
    private readonly Product[] items;
    private int count;

    public ProductStorage(int capacity) => items = new Product[capacity];

    public int Count => count;

    public bool Add(Product product)
    {
        if (!HasFreeSlot()) return false;
        items[count++] = product;
        return true;
    }

    public Product? GetAt(int index) => IsValidIndex(index) ? items[index] : null;

    public string CountByType()
    {
        int digital = 0, physical = 0, promo = 0;

        for (int i = 0; i < count; i++)
        {
            if (items[i] is DigitalProduct) digital++;
            if (items[i] is PhysicalProduct) physical++;
            if (items[i] is PromoProduct) promo++;
        }

        return $"Цифровых: {digital}, Физических: {physical}, Акционных: {promo}";
    }

    public DigitalProduct? FindDigitalByTitle(string title)
    {
        for (int i = 0; i < count; i++)
        {
            var digital = items[i] as DigitalProduct;
            if (digital?.Title == title) return digital;
        }
        return null;
    }

    private bool HasFreeSlot() => count < items.Length;
    private bool IsValidIndex(int index) => index >= 0 && index < count;
}
