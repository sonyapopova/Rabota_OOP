using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Marketplace.Domain;

namespace Marketplace.DataAccess
{
    /// <summary>
    /// Файловое хранилище товаров.
    /// Формат строки: id;title;price — по одному товару на строку.
    /// Разбор идёт от первого и последнего разделителя, поэтому символ ';'
    /// внутри названия товара не ломает формат.
    /// </summary>
    internal class FileProductRepository : IProductRepository
    {
        private readonly string filePath;

        public FileProductRepository(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException(
                    "Путь к файлу не может быть пустым.",
                    nameof(filePath));

            this.filePath = filePath;
        }

        public void Save(IEnumerable<Product> products)
        {
            if (products == null)
                throw new ArgumentNullException(nameof(products));

            var lines = new List<string>();

            foreach (var product in products)
            {
                if (product == null)
                    continue;

                lines.Add(Serialize(product));
            }

            File.WriteAllLines(filePath, lines);
        }

        public List<Product> Load()
        {
            var resultProducts = new List<Product>();

            if (!File.Exists(filePath))
                return resultProducts;

            foreach (var line in File.ReadAllLines(filePath))
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                resultProducts.Add(Deserialize(line));
            }

            return resultProducts;
        }

        private static string Serialize(Product product) =>
            $"{product.Id};{product.Title};{product.Price.ToString(CultureInfo.InvariantCulture)}";

        private static Product Deserialize(string line)
        {
            int firstSeparator = line.IndexOf(';');
            int lastSeparator = line.LastIndexOf(';');

            if (firstSeparator <= 0 || lastSeparator <= firstSeparator)
                throw new FormatException($"Некорректная строка товара: {line}");

            string idText = line[..firstSeparator];
            string title = line[(firstSeparator + 1)..lastSeparator];
            string priceText = line[(lastSeparator + 1)..];

            // Id товара теперь выдаётся конструктором Product, поэтому сохранённый
            // идентификатор читаем только для проверки формата строки.
            _ = int.Parse(idText, CultureInfo.InvariantCulture);
            decimal price = decimal.Parse(priceText, CultureInfo.InvariantCulture);

            return new Product
            {
                Title = title,
                Price = price
            };
        }
    }
}
