using System;
using System.Linq;
using Marketplace.Domain;

namespace Marketplace.Services;

public class ProductInfoService
{
    public string BuildCatalogReport(Product[] products)
    {
        ArgumentNullException.ThrowIfNull(products);

        string lines = string.Join(
            Environment.NewLine,
            products.Select(BuildLine));

        return $"{lines}{Environment.NewLine}Всего товаров: {CountTotal(products)}";
    }

    private static string BuildLine(Product product)
    {
        ArgumentNullException.ThrowIfNull(product);
        return $"{product.GetType().Name}: {product.GetInfo()}";
    }

    private static int CountTotal(Product[] products) => products.Length;
}
