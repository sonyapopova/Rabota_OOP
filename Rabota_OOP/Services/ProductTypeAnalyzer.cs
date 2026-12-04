using System;
using Marketplace.Domain;

namespace Marketplace.Services;

public sealed class ProductTypeAnalyzer
{
    public string GetTypeName(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);
        return product.GetType().Name;
    }

    public string Describe(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);

        return product switch
        {
            GiftCard giftCard => $"Подарочная карта: {giftCard.GetInfo()}",
            PromoProduct promo => $"Акционный товар: {promo.GetInfo()}",
            DigitalProduct digital => $"Цифровой товар: {digital.GetInfo()}",
            PhysicalProduct physical => $"Физический товар: {physical.GetInfo()}",
            _ => $"Товар: {product.GetInfo()}"
        };
    }

    public bool IsDigital(Product product) => product is DigitalProduct;

    public DigitalProduct? AsDigital(Product product) => product as DigitalProduct;
}
