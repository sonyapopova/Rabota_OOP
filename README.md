# Rabota_OOP

## Занятие 7. Преобразования типов, виртуализация и наследование

## Учебная группа 251-337

Участники группы: Попова София Николаевна (лидер группы), Макаров Роман Сергеевич, Титова Мария Дмитриевна, Лебедев Александр Андреевич.

## Исходный текст задания

### Задание 3 (групповое)

#### Проект

Мы продолжаем проект маркетплейса (занятия 2–6). Каталог, свойства, статические счётчики и nullable-данные готовы. На этом занятии добавляем виртуальный метод, переопределение, скрытие и хранилище товаров разных типов.

**Правила проекта:**

1. Один тип — один файл; пространства имён `Marketplace.Domain` и `Marketplace.Services`.
2. Названия типов из занятий 2–6 не меняются: `Product`, `DigitalProduct`, `PhysicalProduct`, `CustomerProfile`, `PremiumCustomer`, `Cart`, `CartItem`, `CheckoutService`, `PriceRules`, `Money`, `OrderService`.
3. Новые типы: `PromoProduct`, `GiftCard`, `ProductStorage`, `ProductTypeAnalyzer`, `ProductInfoService`.
4. `Product.GetInfo()` становится `virtual`; наследники переопределяют его через `override` и вызывают `base.GetInfo()`.
5. Хранилище использует массив `Product[]`, а не коллекции из будущих занятий.
6. В коде не должно быть проверок типа там, где достаточно полиморфного вызова; исключение — подсчёт статистики.

#### Распределение задач по участникам

##### Участник 1 — базовый `Product` и наследник `DigitalProduct`

**Требуется:**

1. В `Product` сохраните из занятия 6 идентификатор, обязательное `Title`, nullable-описание и цену.
2. Объявите `GetInfo()` виртуальным: `"#Id Title — Price руб."`.
3. Создайте `DigitalProduct : Product` со свойствами `DownloadUrl` и `FileSizeMb`.
4. Переопределите `GetInfo()` и вызовите `base.GetInfo()`.
5. Добавьте приватный метод `EnsureFileSize` с проверкой размера файла.

```csharp
// Файл: Product.cs
using ProductId = System.Int32;

namespace Marketplace.Domain;

public class Product
{
    private static int nextId;
    public const int MaxPrice = 1_000_000;
    public ProductId Id { get; }
    public required string Title { get; init; }
    public string? Description { get; set; }
    public decimal Price { get; init; }

    public Product()
    {
        //TODO: ⚠️ Присвойте Id очередное значение счётчика ⚠️
    }

    public virtual string GetInfo()
    {
        //TODO: ⚠️ Соберите строку из Id, Title и Price ⚠️
        return string.Empty;
    }
}
```

```csharp
// Файл: DigitalProduct.cs
namespace Marketplace.Domain;

public class DigitalProduct : Product
{
    private int fileSizeMb;
    public string DownloadUrl { get; init; } = string.Empty;

    public int FileSizeMb
    {
        get => fileSizeMb;
        init
        {
            //TODO: ⚠️ EnsureFileSize(value); затем присвойте fileSizeMb ⚠️
            fileSizeMb = value;
        }
    }

    public override string GetInfo()
    {
        //TODO: ⚠️ base.GetInfo() + размер файла ⚠️
        return string.Empty;
    }

    //TODO: ⚠️ private static void EnsureFileSize(int fileSizeMb) ⚠️
}
```

**Проверьте:**

1. `new DigitalProduct { Title = "Учебник", Price = 990m, FileSizeMb = 12 }` компилируется.
2. Через ссылку `Product` для цифрового товара вызывается версия `DigitalProduct`.
3. Строка содержит и общую часть, и размер файла.
4. `new DigitalProduct { Title = "Тест", FileSizeMb = 0 }` не проходит проверку размера.
5. `Id` цифрового товара увеличивает общий счётчик `nextId`.

##### Участник 2 — `PhysicalProduct` и скрытие в `PromoProduct`

**Требуется:**

1. Создайте `PhysicalProduct : Product` со свойствами `WeightKg` и `WarehouseCode`.
2. Переопределите `GetInfo()`, вызвав `base.GetInfo()`.
3. Добавьте приватный метод `EnsureWeight`.
4. Создайте `PromoProduct : Product` со свойством `DiscountPercent` (`0..50`).
5. В `PromoProduct` скройте `GetInfo()` через `new` и вызовите `base.GetInfo()`.
6. Добавьте метод `ExplainDifference()`, который одной-двумя фразами объясняет разницу `new` и `override`.
7. Проверяйте вес и скидку приватными методами `EnsureWeight` и `EnsureDiscount`.

```csharp
// Файл: PhysicalProduct.cs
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
            //TODO: ⚠️ EnsureWeight(value); затем присвойте weightKg ⚠️
            weightKg = value;
        }
    }

    public override string GetInfo()
    {
        //TODO: ⚠️ base.GetInfo() + вес и склад ⚠️
        return string.Empty;
    }

    //TODO: ⚠️ private static void EnsureWeight(double weightKg) ⚠️
}
```

```csharp
// Файл: PromoProduct.cs
namespace Marketplace.Domain;

public class PromoProduct : Product
{
    private int discountPercent;

    public int DiscountPercent
    {
        get => discountPercent;
        init
        {
            //TODO: ⚠️ EnsureDiscount(value); затем присвойте discountPercent ⚠️
            discountPercent = value;
        }
    }

    public new string GetInfo()
    {
        //TODO: ⚠️ base.GetInfo() + скидка ⚠️
        return string.Empty;
    }

    public string ExplainDifference()
    {
        //TODO: ⚠️ Объясните разницу new и override ⚠️
        return string.Empty;
    }

    //TODO: ⚠️ private static void EnsureDiscount(int discountPercent) ⚠️
}
```

**Проверьте:**

1. Для `PhysicalProduct` через ссылку `Product` вызывается переопределённый метод.
2. Для `PromoProduct` через ссылку `PromoProduct` видна скидка.
3. Для `PromoProduct` через ссылку `Product` скидка не видна.
4. `ExplainDifference()` содержит слова «скрытие» и «переопределение».
5. Вес физического товара проверяется приватным методом.
6. Скидка акционного товара проверяется приватным методом и не выходит за пределы `0..50`.

##### Участник 3 — хранилище `ProductStorage`

**Требуется:**

1. Класс хранит массив `Product[]` фиксированной ёмкости и счётчик добавленных товаров.
2. `Add(Product product)` возвращает `true`, если товар добавлен, и `false`, если места нет.
3. `GetAt(int index)` возвращает `Product?`: `null` при неверном индексе.
4. `CountByType()` считает цифровые, физические и акционные товары через `is`.
5. `FindDigitalByTitle(string title)` находит товар и приводит его через `as`.
6. Добавьте приватные методы `HasFreeSlot()` и `IsValidIndex(int index)`.

```csharp
// Файл: ProductStorage.cs
using Marketplace.Domain;

namespace Marketplace.Services;

public class ProductStorage
{
    private readonly Product[] items;
    private int count;

    public ProductStorage(int capacity)
    {
        items = new Product[capacity];
    }

    public int Count => count;

    public bool Add(Product product)
    {
        //TODO: ⚠️ Проверьте место, сохраните товар, увеличьте count ⚠️
        return false;
    }

    public Product? GetAt(int index)
    {
        //TODO: ⚠️ Проверьте индекс и верните товар ⚠️
        return null;
    }

    public string CountByType()
    {
        //TODO: ⚠️ Подсчитайте типы через is и верните строку ⚠️
        return string.Empty;
    }

    public DigitalProduct? FindDigitalByTitle(string title)
    {
        //TODO: ⚠️ Найдите товар по Title и приведите через as ⚠️
        return null;
    }

    //TODO: ⚠️ private bool HasFreeSlot() ⚠️
    //TODO: ⚠️ private bool IsValidIndex(int index) ⚠️
}
```

**Проверьте:**

1. `Add` возвращает `false`, когда массив заполнен, и не выбрасывает исключение.
2. `GetAt(-1)` и `GetAt(100)` возвращают `null`.
3. `CountByType()` правильно считает цифровые, физические и акционные товары.
4. `FindDigitalByTitle("Кружка")` возвращает `null`, потому что кружка — не цифровой товар.
5. `FindDigitalByTitle("Учебник")` возвращает объект с заполненным `FileSizeMb`.

##### Участник 4 — `GiftCard`, `ProductTypeAnalyzer` и `ProductInfoService`

**Требуется:**

1. Создайте `GiftCard : DigitalProduct` с `sealed override GetInfo()`, вызывающим `base.GetInfo()`.
2. Создайте `sealed class ProductTypeAnalyzer`:
   - `GetTypeName(Product product)` — `GetType().Name`;
   - `Describe(Product product)` — `switch` по типам от наследника к базе;
   - `IsDigital(Product product)` — проверка через `is`;
   - `AsDigital(Product product)` — безопасное приведение через `as`.
3. Создайте `ProductInfoService` с публичным методом `BuildCatalogReport(Product[] products)` и 1–2 приватными методами: `BuildLine` и `CountTotal`.
4. В `Describe` используйте `sealed`-класс `GiftCard` отдельной веткой.

```csharp
// Файл: GiftCard.cs
namespace Marketplace.Domain;

public class GiftCard : DigitalProduct
{
    public int Nominal { get; init; }

    public sealed override string GetInfo()
    {
        //TODO: ⚠️ base.GetInfo() + номинал карты ⚠️
        return string.Empty;
    }
}
```

```csharp
// Файл: ProductTypeAnalyzer.cs
using Marketplace.Domain;

namespace Marketplace.Services;

public sealed class ProductTypeAnalyzer
{
    public string GetTypeName(Product product)
    {
        //TODO: ⚠️ Верните точное имя типа ⚠️
        return string.Empty;
    }

    public string Describe(Product product)
    {
        //TODO: ⚠️ switch по GiftCard, PromoProduct, DigitalProduct, PhysicalProduct ⚠️
        return string.Empty;
    }

    public bool IsDigital(Product product) => product is DigitalProduct;

    public DigitalProduct? AsDigital(Product product) => product as DigitalProduct;
}
```

```csharp
// Файл: ProductInfoService.cs
using Marketplace.Domain;

namespace Marketplace.Services;

public class ProductInfoService
{
    public string BuildCatalogReport(Product[] products)
    {
        //TODO: ⚠️ Соберите отчёт по всем товарам через BuildLine ⚠️
        return string.Empty;
    }

    //TODO: ⚠️ private string BuildLine(Product product) ⚠️
    //TODO: ⚠️ private int CountTotal(Product[] products) ⚠️
}
```

**Проверьте:**

1. `GetTypeName` для `GiftCard` возвращает `GiftCard`, а не `Product`.
2. `Describe` для `PromoProduct` выбирает ветку `PromoProduct`, а не `Product`.
3. `IsDigital(giftCard)` возвращает `true`.
4. `AsDigital(new Product())` возвращает `null`.
5. Наследник от `GiftCard` не может переопределить `GetInfo()`.
6. От `ProductTypeAnalyzer` нельзя наследоваться.
7. `BuildCatalogReport` возвращает непустую строку для массива из трёх товаров.

#### Компоновка (задача Лидера)

**Лидер рабочей группы:**

1. собирает все классы в один проект: по одному типу на файл, пространства имён `Marketplace.Domain` и `Marketplace.Services`;
2. пишет точку входа, где:
   - создаёт `Product`, `DigitalProduct`, `PhysicalProduct`, `PromoProduct` и `GiftCard`;
   - складывает их в `ProductStorage` и показывает, что `Add` принимает любой тип (upcast);
   - печатает все товары циклом через `GetAt` и `GetInfo()`;
   - показывает `CountByType()`, `FindDigitalByTitle()` и безопасный downcast через `as`;
   - демонстрирует `GetType().Name` и `Describe()` для каждого товара;
   - сравнивает `promo.GetInfo()` и `((Product)promo).GetInfo()`, объясняя разницу;
   - доказывает соблюдение LSP: один цикл печати работает для всех товаров без проверок типа;
3. проверяет единообразие названий, стиля и отсутствие лишних проверок типа;
4. оформляет отчёт.

#### Рекомендации по выполнению

1. Переопределяйте, а не скрывайте. Если наследник меняет поведение, используйте `override`; `new` применяйте только для демонстрации разницы.
2. `base.GetInfo()` — в начале переопределённого метода, чтобы общая часть не дублировалась.
3. Downcast только после проверки. Используйте `is` с переменной или `as` с проверкой на `null`.
4. `GetType()` — для статистики, полиморфизм — для работы. Проверки типа допустимы в аналитике, но не в основном сценарии.
5. `sealed` — осознанно. Запрещайте переопределение там, где поведение не должно меняться.
6. Каждый участник пишет либо небольшой класс, либо как минимум один серьёзный публичный метод сервиса с 1–2 приватными методами внутри.

#### Требования к отчёту

1. Титульная часть: номер занятия, тема, состав рабочей группы (3–4 человека, лидер отмечен).
2. Текст исходного задания — полностью, как он приведён в этом файле.
3. Для каждого задания: краткое описание выполненного решения (2–5 предложений: какие методы стали виртуальными, где применено скрытие и зачем).
4. Под каждым описанием — листинг решения (код с комментариями).
5. Таблица проекта: тип, базовый тип, виртуальные и переопределённые члены, признак `sealed`, кто реализовал.
6. Доказательства: вывод программы для переопределения и скрытия, результат `GetType()` и `Describe()`, работа `ProductStorage` и `FindDigitalByTitle`.
7. Список вопросов от каждого участника группы.
8. Выводы: где `override` был обязателен, почему скрытие через `new` опасно, как проверялось соблюдение LSP и что даёт `sealed`.

**Критерии оценки группы:**

- проект собирается и запускается без правок;
- `Product.GetInfo()` объявлен виртуальным;
- минимум два наследника переопределяют метод и вызывают `base`;
- есть класс со скрытием через `new` и объяснением разницы;
- `ProductStorage` хранит массив `Product[]`, считает типы через `is` и делает безопасный downcast через `as`;
- используются `GetType()`, `switch` по типу и `sealed`;
- один цикл печати работает для всех товаров без проверок типа (LSP);
- каждый участник написал свою часть;
- оформление отчёта соответствует требованиям выше.

## Задачи были распределены между участниками следующим образом

Мария:
Задачи участника 1 — `Product` и `DigitalProduct`

Роман:
Задачи участника 2 — `PhysicalProduct` и `PromoProduct`

Александр:
Задачи участника 3 — `ProductStorage`

София:
Задачи участника 4 — `GiftCard`, `ProductTypeAnalyzer`, `ProductInfoService` и компоновка проекта

## Структура проекта

| Файл | Модификатор | Пространство имён | Назначение |
|---|---|---|---|
| `Program.cs` | `internal` | `Marketplace.Presentation` | точка входа: статические члены, чек `ReceiptService`, сценарии профиля и оплаты, каталога, свойств, `CartItem`/`CheckoutService`, сохранение товаров, отчёты и сценарий задания 7 с полиморфным массивом, `GiftCard` и анализом типов |
| `User.cs` | `public` | `Marketplace.Domain` | класс `User` — пользователь (ФИО, логин, пароль, уникальный ID) |
| `Contact.cs` | `public` | `Marketplace.Domain` | класс `Contact` — контакт пользователя (значение + ID канала) |
| `Channel.cs` | `public` | `Marketplace.Domain` | класс `Channel` — канал связи (телефон, email, telegram) |
| `UserProfile.cs` | `public` | `Marketplace.Domain` | класс `UserProfile` — профиль пользователя: контакты, денежный и бонусный балансы, персональная скидка, история покупок |
| `ProfileAdd.cs` | `public` | `Marketplace.Domain` | сервис `ProfileAdd` — создание профиля, контакты, вывод сводки и пополнение баланса |
| `Product.cs` | `public` | `Marketplace.Domain` | базовый класс `Product` — товар: псевдоним `ProductId`, nullable `Description`, `decimal Price`, `GetDescription()`, виртуальный `GetInfo()`, статический счётчик `nextId`, `CreatedCount`, `CatalogStartedAt`, `Id` и `CreatedAt` только для чтения |
| `DigitalProduct.cs` | `public` | `Marketplace.Domain` | наследник `DigitalProduct : Product` — `DownloadUrl`, `FileSizeMb` с проверкой `EnsureFileSize`, `override GetInfo()` и `GetFullInfo()` с `base.GetDescription()` |
| `GiftCard.cs` | `public` | `Marketplace.Domain` | наследник `GiftCard : DigitalProduct` — `Nominal` и `sealed override GetInfo()` с вызовом `base.GetInfo()` |
| `PhysicalProduct.cs` | `public` | `Marketplace.Domain` | наследник `PhysicalProduct : Product` — `WeightKg`, `WarehouseCode`, приватная проверка веса и `override GetInfo()` |
| `PromoProduct.cs` | `public` | `Marketplace.Domain` | наследник `PromoProduct : Product` — `DiscountPercent` с проверкой `0..50`, скрытый `new GetInfo()` и `ExplainDifference()` |
| `Catalog.cs` | `public` | `Marketplace.Domain` | класс `Catalog` — каталог товаров: добавление, поиск, удаление и защита внутренней коллекции от изменения снаружи |
| `CartItem.cs` | `public` | `Marketplace.Domain` | `public readonly struct` `CartItem` — позиция корзины: `ProductId`, `Quantity`, `PricePerUnit`, вычисляемое `Total`; проверки в конструкторе; данные после создания не меняются |
| `ProductItem.cs` | `public` | `Marketplace.Domain` | класс `ProductItem` — сохранённая покупка: `ProductId`, `Quantity`, `PricePerUnit`, `PurchaseDate` и вычисляемое `Total` |
| `Cart.cs` | `public` | `Marketplace.Domain` | класс `Cart` — корзина пользователя (ID, ID пользователя, список позиций `CartItem`) |
| `CartPrice.cs` | `public` | `Marketplace.Domain` | структура `CartPrice` — расчётная цена корзины (исходная цена, множитель скидки, размер скидки) |
| `BuyerBalance.cs` | `public` | `Marketplace.Domain` | класс `BuyerBalance` — баланс покупателя (бонусы, деньги, доля оплаты бонусами) |
| `BuyerBalanceState.cs` | `public` | `Marketplace.Domain` | структура `BuyerBalanceState` — снимок состояния баланса покупателя |
| `PaymentService.cs` | `public` | `Marketplace.Domain` | сервис `PaymentService` — расчёт оплаты, списание бонусов и денег, сообщения об оплате, проверка владельца корзины |
| `PriceRules.cs` | `public static` | `Marketplace.Domain` | статический класс `PriceRules` — `VatRate`, `MaxDiscountPercent`, `DefaultCurrency`, расчёты `WithVat` и `ApplyDiscount` с приватными проверками |
| `Money.cs` | `public readonly struct` | `Marketplace.Domain` | неизменяемая денежная сумма: `MaxAmount`, `Zero`, `Amount`, `Currency`, `FromRubles()` и `Add()` с проверкой валюты |
| `Services/CheckoutService.cs` | `public` | `Marketplace.Services` | сервис `CheckoutService` — оформление заказа: `GetTotal`, `FindCheaperThan` по `Total`, две перегрузки `GetReport`, приватные `IsAvailable` и `PrepareLine`; отсекает `default(CartItem)` |
| `Services/OrderNumberGenerator.cs` | `public static` | `Marketplace.Services` | статический класс `OrderNumberGenerator` — закрытый счётчик `lastNumber`, статический конструктор, `LastNumber` и `Next()` |
| `Services/ReceiptService.cs` | `public static` | `Marketplace.Services` | статический класс `ReceiptService` — `BuildReceipt` собирает чек с номером заказа, позициями и итогом с НДС; приватные `PrepareLine` и `FormatMoney` |
| `Services/OrderService.cs` | `public` | `Marketplace.Services` | сервис `OrderService` — null-safe `BuildGreeting`, `GetDiscount`, `GetEmail`, `GetTotal` с `EnsureItems` и `FormatOrderNumber(OrderId)` |
| `Services/ProductTypeAnalyzer.cs` | `public sealed` | `Marketplace.Services` | `ProductTypeAnalyzer` — `GetTypeName`, `Describe` через `switch`, `IsDigital` через `is`, `AsDigital` через `as` |
| `Services/ProductInfoService.cs` | `public` | `Marketplace.Services` | `ProductInfoService` — `BuildCatalogReport` собирает отчёт по массиву `Product[]`; приватные `BuildLine` и `CountTotal` |
| `ProductStorage.cs` | `public` | `Marketplace.Services` | `ProductStorage` — хранилище `Product[]` фиксированной ёмкости: `Add`, `GetAt`, `CountByType`, `FindDigitalByTitle`; приватные `HasFreeSlot` и `IsValidIndex` |
| `CustomerProfile.cs` | `public` | `Marketplace.Domain` | класс `CustomerProfile` — профиль покупателя: nullable-поля `MiddleName`, `Email`, `Phone`, псевдоним `CustomerId`, рейтинг, `GetDisplayName()`, `GetEmail()`, `EnsureEmail()` и `TryNormalizeEmail()` |
| `ContactRules.cs` | `public static` | `Marketplace.Domain` | статические правила контактов: `UnknownEmail`, `NormalizeEmail()` и `LooksLikeEmail()` |
| `PremiumCustomer.cs` | `public` | `Marketplace.Domain` | наследник `PremiumCustomer : CustomerProfile` — `DiscountPercent` с проверкой `0..50` и `GetPremiumInfo()` через `base.GetDisplayName()` |
| `Discount.cs` | `public` | `Marketplace.Domain` | класс `Discount` — скидка: процент, минимальная сумма, срок действия; обе перегрузки `Calculate` учитывают `MinSum` и `IsActive` |
| `DataAccess/IProductRepository.cs` | `public` | `Marketplace.DataAccess` | интерфейс `IProductRepository` — абстракция хранения товаров с методами `Save` и `Load` |
| `DataAccess/FileProductRepository.cs` | `internal` | `Marketplace.DataAccess` | `internal class FileProductRepository` — файловое хранилище товаров в формате `id;title;price` |
| `Presentation/CatalogPrinter.cs` | `public`; `file` | `Marketplace.Presentation` | класс `CatalogPrinter` — печать всех товаров и топа по цене; в этом же файле находится `file static class PriceFormatter` |
| `Presentation/CatalogReport.cs` | `public` | `Marketplace.Presentation` | класс `CatalogReport` — расчёты средней цены и сводки по каталогу без печати и работы с файлами |

Модификатор `public` делает тип доступным из других сборок, `internal` — только внутри текущей сборки, `file` — только в пределах одного файла.

### Слои приложения

- `Marketplace.Domain` — доменные сущности и бизнес-правила: `Product`, `DigitalProduct`, `GiftCard`, `PhysicalProduct`, `PromoProduct`, `Catalog`, `Cart`, `CartItem`, `CustomerProfile`, `ContactRules`, `PremiumCustomer`, `Discount`, `Money`, `PriceRules` и другие.
- `Marketplace.Services` — сервисы приложения: `CheckoutService` считает суммы, `OrderNumberGenerator` выдаёт номера, `ReceiptService` собирает чек, `OrderService` безопасно работает с nullable-покупателем, `ProductStorage` хранит товары разных типов, `ProductTypeAnalyzer` и `ProductInfoService` анализируют типы товаров.
- `Marketplace.DataAccess` — хранение товаров через `IProductRepository`; конкретная реализация — `FileProductRepository`.
- `Marketplace.Presentation` — точка входа `Program`, печать `CatalogPrinter` и отчёты `CatalogReport`.

`CatalogPrinter` отвечает только за вывод, `CatalogReport` — только за расчёты, а `Catalog` — только за работу с коллекцией товаров. Это разделение демонстрирует принцип единственной ответственности (SRP). Работа с хранилищем в `Program` идёт через интерфейс `IProductRepository`, то есть по принципу инверсии зависимостей (DIP).

## Таблица свойств проекта

В таблицу включены свойства, реализованные в заданиях 4–7; свойства `Cart`, `UserProfile` и других классов занятия 2–3 не перечислены.

| Свойство | Тип | Вид записи | Кто реализовал |
|---|---|---|---|
| `Product.Title` | `string` | авто, `required` + `init` | Мария Титова |
| `Product.Id` | `ProductId` (`int`) | только для чтения, задаётся конструктором | Мария Титова |
| `Product.Description` | `string?` | авто, nullable | Мария Титова |
| `Product.CreatedAt` | `DateTime` | только для чтения, `readonly`-поле | Мария Титова |
| `Product.Article` | `string` | полная, проверка на пустоту | Мария Титова |
| `Product.Price` | `decimal` | полная, проверка `0..MaxPrice` | Мария Титова |
| `Product.IsBudget` | `bool` | вычисляемая | Мария Титова |
| `Product.Status` | `string` | авто с `private set` | Мария Титова |
| `DigitalProduct.DownloadUrl` | `string` | авто, `init` | Мария Титова |
| `DigitalProduct.FileSizeMb` | `int` | авто, `init`, проверка `EnsureFileSize` | Мария Титова |
| `GiftCard.Nominal` | `int` | авто, `init` | София Попова |
| `PhysicalProduct.WeightKg` | `double` | авто, `init`, проверка `> 0` | Роман Макаров |
| `PhysicalProduct.WarehouseCode` | `string` | авто, `init` | Роман Макаров |
| `PromoProduct.DiscountPercent` | `int` | авто, `init`, проверка `0..50` | Роман Макаров |
| `CustomerProfile.FullName` | `string` | авто, `required` + `init` | Роман Макаров |
| `CustomerProfile.Id` | `CustomerId` (`int`) | авто, `init` | Александр Лебедев |
| `CustomerProfile.MiddleName` | `string?` | авто, nullable | Александр Лебедев |
| `CustomerProfile.Phone` | `string?` | авто, nullable | Александр Лебедев |
| `CustomerProfile.Email` | `string?` | полная, допускает `null` и `UnknownEmail`, иначе проверка `@` | Александр Лебедев |
| `CustomerProfile.Rating` | `int` | полная, диапазон `0..5` | Роман Макаров |
| `CustomerProfile.IsTrusted` | `bool` | вычисляемая | Роман Макаров |
| `PremiumCustomer.DiscountPercent` | `int` | только для чтения, конструктор проверяет `0..50` | София Попова |
| `Discount.Name` | `string` | авто, `required` + `init` | Александр Лебедев |
| `Discount.ValidUntil` | `DateTime` | авто, `init` | Александр Лебедев |
| `Discount.Percent` | `decimal` | полная, диапазон `0..100` | Александр Лебедев |
| `Discount.MinSum` | `int` | полная, проверка `>= 0` | Александр Лебедев |
| `Discount.IsActive` | `bool` | вычисляемая | Александр Лебедев |
| `CartItem.ProductId` | `int` | только для чтения, задаётся конструктором | София Попова |
| `CartItem.Quantity` | `int` | только для чтения, конструктор проверяет `> 0` | София Попова |
| `CartItem.PricePerUnit` | `int` | только для чтения, конструктор проверяет `>= 0` | София Попова |
| `CartItem.Total` | `int` | вычисляемая | София Попова |
| `ProductItem.ProductId` | `int` | только для чтения, задаётся конструктором | София Попова |
| `ProductItem.Quantity` | `int` | только для чтения, конструктор проверяет `> 0` | София Попова |
| `ProductItem.PricePerUnit` | `int` | только для чтения, конструктор проверяет `>= 0` | София Попова |
| `ProductItem.PurchaseDate` | `DateTime` | только для чтения, задаётся конструктором | София Попова |
| `ProductItem.Total` | `int` | вычисляемая | София Попова |
| `ProductStorage.Count` | `int` | только для чтения, увеличивается в `Add()` | Александр Лебедев |

### Виртуальные, переопределённые и скрытые члены

| Тип | Базовый тип | Член | Вид | `sealed` | Кто реализовал |
|---|---|---|---|---|---|
| `Product` | — | `GetInfo()` | `virtual` | нет | Мария Титова |
| `DigitalProduct` | `Product` | `GetInfo()` | `override`, вызывает `base.GetInfo()` | нет | Мария Титова |
| `PhysicalProduct` | `Product` | `GetInfo()` | `override`, вызывает `base.GetInfo()` | нет | Роман Макаров |
| `PromoProduct` | `Product` | `GetInfo()` | `new`, скрывает базовый метод | нет | Роман Макаров |
| `GiftCard` | `DigitalProduct` | `GetInfo()` | `sealed override` | да | София Попова |
| `ProductTypeAnalyzer` | — | `GetTypeName()`, `Describe()`, `IsDigital()`, `AsDigital()` | обычные методы | да, весь класс | София Попова |
| `ProductInfoService` | — | `BuildCatalogReport()` | обычный метод, приватные `BuildLine()` и `CountTotal()` | нет | София Попова |

### Статические члены, константы и `readonly`-поля

| Член | Тип | Вид | Назначение | Кто реализовал |
|---|---|---|---|---|
| `Product.MaxPrice` | `int` | `const` | максимально допустимая цена | Мария Титова |
| `Product.nextId` | `int` | `private static` | общий счётчик созданных товаров | Мария Титова |
| `Product.CreatedCount` | `int` | `static`, только для чтения | количество созданных товаров | Мария Титова |
| `Product.CatalogStartedAt` | `DateTime` | `static readonly` | момент старта каталога | Мария Титова |
| `Product.createdAt` | `DateTime` | `private readonly` | время создания товара | Мария Титова |
| `Product.CreatedAt` | `DateTime` | `get`-only | доступ к времени создания | Мария Титова |
| `PriceRules.VatRate` | `decimal` | `const` | ставка НДС `0.2m` | Роман Макаров |
| `PriceRules.MaxDiscountPercent` | `int` | `const` | максимальная скидка `70` | Роман Макаров |
| `PriceRules.DefaultCurrency` | `string` | `static readonly` | валюта по умолчанию `"RUB"` | Роман Макаров |
| `ContactRules.UnknownEmail` | `string` | `const` | запасное значение email | Александр Лебедев |
| `ContactRules.NormalizeEmail()` | `string` | `static`-метод | нормализация email | Александр Лебедев |
| `ContactRules.LooksLikeEmail()` | `bool` | `static`-метод | проверка наличия `@` | Александр Лебедев |
| `OrderNumberGenerator.lastNumber` | `int` | `private static` | последний выданный номер заказа | София Попова |
| `OrderNumberGenerator.LastNumber` | `int` | `static`, только для чтения | чтение последнего номера | София Попова |
| `OrderNumberGenerator.Next()` | `int` | `static`-метод | выдать следующий номер | София Попова |
| `ReceiptService.BuildReceipt()` | `string` | `static`-метод | собрать чек с номером, позициями и НДС | София Попова |
| `PriceRules.WithVat()` | `int` | `static`-метод | цена с НДС | Роман Макаров |
| `PriceRules.ApplyDiscount()` | `int` | `static`-метод | цена после скидки | Роман Макаров |

## Что демонстрирует программа

1. Создание списка каналов связи.
2. Создание пользователя и его профиля.
3. Добавление контактов (телефон, email, Telegram).
4. Вывод сводки по профилю.
5. Удаление контакта по его ID и повторный вывод сводки.
6. Сценарий успешной оплаты корзины: расчёт цены со скидкой, списание бонусов и денег, очистка корзины.
7. Проверка того, что корзину другого пользователя оплатить нельзя.
8. Сценарий неуспешной оплаты: сохранение корзины и балансов, сообщение о нехватке средств.
9. Пополнение баланса на недостающую сумму и повторная успешная оплата.
10. Работу каталога: отклонение некорректного товара, добавление, поиск, удаление, вывод товаров, сохранение и загрузка через `IProductRepository`, расчёт средней цены и сводки через `CatalogReport`.
11. Отклонение дубликата товара: повторное добавление «Кружки» в другом регистре выбрасывает `InvalidOperationException`.
12. Сохранение и загрузку товара с символом `;` в названии — формат `id;title;price` разбирается от первого и последнего разделителя.
13. Защиту коллекции: `catalog.GetProducts().Clear()` не компилируется (`CS1061`), потому что `GetProducts()` возвращает `IReadOnlyList<Product>`.
14. Свойства `Product`: обязательное `Title`, `Article` с проверкой, `Price` с проверкой диапазона `0..MaxPrice`, вычисляемое `IsBudget`, `Status` с `private set`, метод `ChangeStatus()` и две перегрузки `GetInfo()`.
15. Перегрузки `GetInfo` для товара: `GetInfo()` выводит `#Id Title — Price руб.`, `GetInfo(true)` добавляет цену и признак бюджетного товара, а `GetInfo(false)` — только название и артикул.
16. Двух покупателей `CustomerProfile`: обязательное `FullName` (`required` + `init`), email с проверкой символа `@`, рейтинг в диапазоне `0..5`, вычисляемое `IsTrusted`, перегрузки `GetInfo` и метод `GetContactInfo(true)`; `GetInfo()` выводит полную информацию с рейтингом, `GetInfo(false)` скрывает рейтинг, а телефон нормализуется до цифр с ведущим `+`.
17. Скидку `Discount`: `IsActive`, `Calculate(900)` (заказ меньше `MinSum` — скидка не применяется), `Calculate(2000)` с процентом из свойства и `Calculate(2000, 25m)` с явно заданным процентом; обе перегрузки учитывают `MinSum` и `IsActive`, поэтому у истёкшей скидки обе возвращают исходную сумму; `Percent = 120` и `MinSum = -1` отклоняются проверками сеттеров.
18. `readonly struct CartItem`: позиции с `ProductId`, `Quantity`, `PricePerUnit` и вычисляемым `Total`; конструктор отклоняет количество `0` и отрицательную цену; свойство `Quantity` нельзя изменить после создания (`CS0200`).
19. `CheckoutService`: сумму `GetTotal`, поиск позиций дешевле заданной цены `FindCheaperThan` (сравнивается стоимость позиции `Total`, а не цена единицы), короткую сводку `GetReport(items)` и подробную `GetReport(items, true)` со строками позиций; `default(CartItem)` отсекается проверкой `IsAvailable`.
20. Единый публичный контракт проекта: у `Product` нет дублирующих `GetId()`/`GetTitle()`/`GetPrice()`/`SetPrice()`, данные меняются только через свойства с проверками, а после успешной оплаты история профиля пополняется записями `ProductItem`.
21. Статические члены `Product`: `MaxPrice`, закрытый счётчик `nextId`, `CreatedCount`, `CatalogStartedAt`, `readonly`-поле `createdAt`, свойства `Id` и `CreatedAt` только для чтения; три товара получают `Id` 1, 2, 3, а `CreatedCount` равно 3.
22. Статический класс `PriceRules`: `WithVat(1000)` возвращает 1200, `ApplyDiscount(1000, 10)` — 900; отрицательная цена и скидка больше 70% отклоняются.
23. Статические классы `OrderNumberGenerator` и `ReceiptService`: первый выдаёт номера начиная с 1001, второй собирает чек с номером заказа, позициями, итогом и НДС, используя `CheckoutService`, `PriceRules` и `DefaultCurrency`.
24. Запрет на создание экземпляров статических классов и изменение `const`/`static readonly`/`readonly`-членов: соответствующие попытки не компилируются, а нарушения проверяются в таблице ниже.
25. Исправленные сценарии: `GetInfo()` выводит полную информацию, `GetInfo(false)` скрывает рейтинг, телефон нормализуется до цифр с ведущим `+`, обе перегрузки `Discount.Calculate` учитывают `MinSum` и `IsActive`, `FindCheaperThan` сравнивает `Total`, а `default(CartItem)` не попадает в сумму и отчёт.
26. Полиморфный массив `Product[]`: в нём лежат `Product`, `DigitalProduct`, `PhysicalProduct`, `PromoProduct` и `GiftCard`, а один цикл вызывает `GetInfo()` без проверок типа.
27. Переопределение `override`: `DigitalProduct` и `PhysicalProduct` добавляют свои данные через `base.GetInfo()`, а `GiftCard` использует `sealed override` и дополняет строку номиналом.
28. Скрытие `new`: `PromoProduct.GetInfo()` показывает скидку через ссылку `PromoProduct`, но через ссылку `Product` вызывается базовая версия без скидки; `ExplainDifference()` объясняет разницу.
29. `ProductTypeAnalyzer`: `GetTypeName()` возвращает точное имя типа, `Describe()` выбирает ветку через `switch` от наследника к базе, `IsDigital()` использует `is`, `AsDigital()` — безопасное приведение через `as`.
30. `ProductInfoService.BuildCatalogReport()` собирает отчёт по массиву товаров через приватные `BuildLine()` и `CountTotal()`.
31. Восходящее и нисходящее преобразования: товары складываются в `Product[]` (upcast), а `AsDigital(baseProduct)` возвращает `null`, тогда как `AsDigital(digital)` возвращает объект.
32. Проверка размера `DigitalProduct`: положительный размер `12` принимается, а `FileSizeMb = 0` отклоняется методом `EnsureFileSize`; это исправляет замечание преподавателя.
33. `sealed`-класс `ProductTypeAnalyzer` нельзя наследовать, а `sealed override` в `GiftCard` запрещает дальнейшее переопределение `GetInfo()`.
34. `ProductInfoService` печатает `PromoProduct` через базовую ссылку, поэтому скидка в общем отчёте не выводится — это ещё одна демонстрация различия `new` и `override`.
35. LSP: цикл `foreach (Product product in products)` работает для всех товаров без `is`-проверок; проверки типа остаются только в аналитике `ProductTypeAnalyzer`.
36. `ProductStorage`: `Add()` принимает пять товаров разных типов и возвращает `false` на шестом, `GetAt(-1)` и `GetAt(100)` возвращают `null`, `CountByType()` считает два цифровых, один физический и один акционный товар, а `FindDigitalByTitle("Учебник")` возвращает `DigitalProduct`, тогда как `FindDigitalByTitle("Кружка")` — `null`.

## Доказательство инкапсуляции

В заданиях 5–7 инкапсуляция проверяется на общих данных, неизменяемых значениях, nullable-полях, наследовании и полиморфизме:

1. Закрытые статические поля не доступны снаружи: `Product.nextId` хранит общий счётчик товаров, `OrderNumberGenerator.lastNumber` — последний номер заказа. Оба поля `private static`, поэтому изменить их можно только методами самих классов.
2. `const`-значения нельзя изменить после компиляции: `Product.MaxPrice`, `PriceRules.VatRate` и `PriceRules.MaxDiscountPercent` доступны только для чтения.
3. `static readonly`-поля задаются один раз: `Product.CatalogStartedAt` заполняется в статическом конструкторе, `PriceRules.DefaultCurrency` — в инициализаторе. Снаружи присвоить им новое значение нельзя.
4. Статические свойства отдают только чтение: `Product.CreatedCount` и `OrderNumberGenerator.LastNumber` не имеют сеттера, поэтому счётчики нельзя сбросить из вызывающего кода.
5. Свойства экземпляра, которые задаются один раз, защищены: `Product.Id` и `Product.CreatedAt` доступны только для чтения и устанавливаются конструктором.
6. Статические классы `PriceRules`, `OrderNumberGenerator` и `ReceiptService` нельзя создать через `new`: они существуют только как набор статических членов.
7. `Product.createdAt` — `readonly`-поле: оно задаётся в конструкторе и не меняется после создания товара.
8. Принцип `readonly struct` применён к `CartItem`: данные задаются конструктором, свойства только для чтения, а `Total` вычисляется.

| Проверка | Код, который не должен компилироваться | Ошибка компилятора |
|---|---|---|
| Закрытое статическое поле `Product.nextId` | `Product.nextId = 0;` | `CS0122: "Product.nextId" недоступен из-за его уровня защиты.` |
| Закрытое статическое поле `OrderNumberGenerator.lastNumber` | `OrderNumberGenerator.lastNumber = 0;` | `CS0122: "OrderNumberGenerator.lastNumber" недоступен из-за его уровня защиты.` |
| `const` нельзя изменить | `Product.MaxPrice = 2_000_000;` | `CS0131: левая часть выражения присваивания должна быть переменной, свойством или индексатором.` |
| `static readonly` нельзя изменить | `Product.CatalogStartedAt = DateTime.Now;` | `CS0198: присваивание значений доступному только для чтения статическому полю допускается только в статическом конструкторе и в инициализаторе переменных.` |
| `static readonly`-строку нельзя изменить | `PriceRules.DefaultCurrency = "USD";` | `CS0198: присваивание значений доступному только для чтения статическому полю допускается только в статическом конструкторе и в инициализаторе переменных.` |
| Статический счётчик только для чтения | `Product.CreatedCount = 0;` | `CS0200: свойство "Product.CreatedCount" доступно только для чтения.` |
| Номер заказа только для чтения | `OrderNumberGenerator.LastNumber = 0;` | `CS0200: свойство "OrderNumberGenerator.LastNumber" доступно только для чтения.` |
| `Id` задаётся только конструктором | `product.Id = 2;` | `CS0200: свойство "Product.Id" доступно только для чтения.` |
| `CreatedAt` задаётся только конструктором | `product.CreatedAt = DateTime.Now;` | `CS0200: свойство "Product.CreatedAt" доступно только для чтения.` |
| К статическому члену нельзя обращаться через объект | `int limit = product.MaxPrice;` | `CS0176: доступ к члену "Product.MaxPrice" через ссылку на экземпляр невозможен; укажите имя типа.` |
| Статический класс нельзя создать | `new PriceRules();` | `CS0712: нельзя создать экземпляр статического класса "PriceRules".` |
| Статический класс нельзя создать | `new OrderNumberGenerator();` | `CS0712: нельзя создать экземпляр статического класса "OrderNumberGenerator".` |
| Статический класс нельзя создать | `new ReceiptService();` | `CS0712: нельзя создать экземпляр статического класса "ReceiptService".` |
| `CartItem` — `readonly struct` | `item.Quantity = 5;` | `CS0200: свойство "CartItem.Quantity" доступно только для чтения.` |

Проверки в сеттерах и статических методах дополняют защиту:

- `Product.Price` принимает только значения `0..MaxPrice`;
- `Product.Article` не допускает пустую строку;
- `PriceRules.EnsurePrice` и `PriceRules.EnsurePercent` отклоняют отрицательную цену и скидку больше `MaxDiscountPercent`;
- `Product.ChangeStatus` проверяет статус по закрытому списку допустимых значений.

```csharp
private decimal price;

public decimal Price
{
    get => price;
    set
    {
        if (value < 0 || value > MaxPrice)
            throw new ArgumentOutOfRangeException(
                nameof(value),
                $"Цена должна быть от 0 до {MaxPrice}.");

        price = value;
    }
}
```

Проверка во время выполнения:

```csharp
try
{
    Product product = new Product
    {
        Title = "Кружка",
        Price = 100
    };

    product.Price = -100;
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine(ex.Message);
}
```

Вывод:

```text
Цена должна быть от 0 до 1000000. (Parameter 'value')
```

### Виртуальные методы, скрытие и преобразования

В задании 7 проверяется, что полиморфизм работает через базовую ссылку, а скрытие — только через ссылку наследника:

1. `Product.GetInfo()` объявлен `virtual`; `DigitalProduct`, `PhysicalProduct` и `GiftCard` переопределяют его через `override` и вызывают `base.GetInfo()`.
2. `PromoProduct.GetInfo()` объявлен через `new`: через ссылку `PromoProduct` видна скидка, а через ссылку `Product` вызывается версия базового класса.
3. `GiftCard.GetInfo()` объявлен `sealed override`: дальнейшее переопределение в наследниках запрещено.
4. `ProductTypeAnalyzer` объявлен `sealed`, поэтому от него нельзя наследоваться.
5. `ProductTypeAnalyzer.Describe()` использует `switch` от наследника к базе, а `GetTypeName()` возвращает фактический тип объекта.
6. `AsDigital()` использует `as`: для обычного `Product` возвращается `null`, для цифрового товара — объект.
7. `ProductInfoService` принимает `Product[]`, то есть работает с любым наследником через upcast, и не содержит проверок типа в основном цикле.

| Проверка | Код | Результат |
|---|---|---|
| Виртуальный вызов | `Product product = digital; product.GetInfo();` | вызывается `DigitalProduct.GetInfo()` |
| Переопределение | `PhysicalProduct.GetInfo()` | строка содержит общую часть, вес и склад |
| Скрытие через `new` | `((Product)promo).GetInfo()` | скидка не выводится |
| Скрытие через ссылку наследника | `promo.GetInfo()` | скидка выводится |
| `sealed override` | наследник `GiftCard` с `override GetInfo()` | ошибка компилятора `CS0239` |
| `sealed class` | `class MyAnalyzer : ProductTypeAnalyzer` | ошибка компилятора `CS0509` |
| Безопасный downcast | `analyzer.AsDigital(baseProduct)` | `null` |
| Успешный downcast | `analyzer.AsDigital(digital)` | объект `DigitalProduct` |
| Точный тип | `analyzer.GetTypeName(giftCard)` | `GiftCard` |
| Проверка размера | `FileSizeMb = 0` | `ArgumentOutOfRangeException` |
| Полиморфный цикл | `foreach (Product product in products)` | печатаются все пять товаров без проверок типа |

```csharp
foreach (Product product in products)
    Console.WriteLine($"{product.GetType().Name}: {product.GetInfo()}");
```

Этот цикл не знает о конкретных наследниках: для `DigitalProduct`, `PhysicalProduct` и `GiftCard` вызываются их `override`-версии, а для `PromoProduct` — базовая версия, потому что его метод скрыт через `new`.

### ProductStorage: массив, `is` и `as`

`ProductStorage` хранит товары в массиве `Product[]` фиксированной ёмкости и не использует коллекции из будущих занятий:

1. `Add(Product product)` сначала проверяет `HasFreeSlot()`, затем записывает товар в массив и увеличивает `count`; при заполненном массиве возвращает `false`, не выбрасывая исключение.
2. `GetAt(int index)` возвращает `null`, если `IsValidIndex(index)` ложно; проверка учитывает и отрицательные индексы, и границу `count`.
3. `CountByType()` проходит только по добавленным элементам и считает `DigitalProduct`, `PhysicalProduct` и `PromoProduct` через `is`; `GiftCard` учитывается как цифровой товар, потому что наследуется от `DigitalProduct`.
4. `FindDigitalByTitle()` приводит каждый элемент через `as` и проверяет результат на `null`; поэтому акционный товар не может быть ошибочно возвращён как цифровой.
5. `ProductStorage` принимает наследников через upcast: в массив `Product[]` попадают `DigitalProduct`, `PhysicalProduct`, `PromoProduct` и `GiftCard`.

| Проверка | Код | Результат |
|---|---|---|
| Добавление товара | `storage.Add(digital)` | `true`, `Count` увеличивается |
| Переполнение | шестой `Add()` при ёмкости `5` | `false`, исключения нет |
| Неверный индекс | `storage.GetAt(-1)` и `storage.GetAt(100)` | `null` |
| Подсчёт типов | `storage.CountByType()` | `Цифровых: 2, Физических: 1, Акционных: 1` |
| Цифровой товар | `storage.FindDigitalByTitle("Учебник")` | `DigitalProduct` |
| Не цифровой товар | `storage.FindDigitalByTitle("Кружка")` | `null` |

```csharp
ProductStorage storage = new ProductStorage(5);

foreach (Product product in products)
    Console.WriteLine($"Add {product.GetType().Name}: {storage.Add(product)}");

Console.WriteLine(storage.CountByType());
Console.WriteLine(storage.FindDigitalByTitle("Учебник")?.GetType().Name ?? "null");
```

### Вывод программы

Фрагмент вывода, который подтверждает статические члены, наследование, полиморфизм, скрытие, `ProductStorage` и проверки:

```text
=== Задание 5: статические члены ===
Id товаров: 1, 2, 3
Product.CreatedCount: 3
Product.MaxPrice: 1000000
PriceRules.VatRate: 0,2
PriceRules.DefaultCurrency: RUB
WithVat(1000): 1200
ApplyDiscount(1000, 10): 900
Чек №1001
  Товар №1: 2 × 100 RUB = 200 RUB
  Товар №2: 1 × 200 RUB = 200 RUB
Итого с НДС: 480 RUB
OrderNumberGenerator.LastNumber: 1001
Отрицательная цена отклонена: Цена не может быть отрицательной. (Parameter 'price')
Скидка 80% отклонена: Скидка должна быть от 0 до 70%. (Parameter 'percent')
...
=== Задание 3: каталог, DataAccess и отчёты ===
Данные отклонены: Цена должна быть от 0 до 1000000. (Parameter 'value')
Price = -100 отклонён: Цена должна быть от 0 до 1000000. (Parameter 'value')
#8 Проверка GetInfo — 20 руб.
Бюджетный: True, статус: Под заказ
Статус отклонён: Недопустимый статус: Продано (Parameter 'value')
Дубликат отклонён: Товар "КРУЖКА" уже есть в каталоге.
...
=== Задание 4: свойства Product, CustomerProfile и Discount ===
#15 Блокнот — 20 руб.
Название: Блокнот, Артикул: ART-7
Пустой артикул отклонён: Артикул обязателен. (Parameter 'value')
Анна Петрова (anna@example.com) — Рейтинг: 5/5
Иван Сергеев: доверенный покупатель — False
...
=== Задание 7: виртуальные методы, скрытие и преобразования ===
Полиморфный цикл по Product[]:
Product: #18 Базовый товар — 100 руб.
DigitalProduct: #19 Учебник — 990 руб., Размер: 12 МБ
PhysicalProduct: #20 Стол — 1500 руб., Вес: 12,5 кг, Склад: A-1
PromoProduct: #21 Кружка — 450 руб.
GiftCard: #22 Подарочная карта — 1000 руб., Размер: 1 МБ, Номинал: 1000 руб.
Promo через Product: #21 Кружка — 450 руб.
Promo напрямую: #21 Кружка — 450 руб., Скидка: 20%
Разница new/override: override переопределяет метод базового класса (сохраняя полиморфизм), а new скрывает его, создавая независимый метод в классе-наследнике.
Product — Товар: #18 Базовый товар — 100 руб.
DigitalProduct — Цифровой товар: #19 Учебник — 990 руб., Размер: 12 МБ
PhysicalProduct — Физический товар: #20 Стол — 1500 руб., Вес: 12,5 кг, Склад: A-1
PromoProduct — Акционный товар: #21 Кружка — 450 руб., Скидка: 20%
GiftCard — Подарочная карта: #22 Подарочная карта — 1000 руб., Размер: 1 МБ, Номинал: 1000 руб.
IsDigital(giftCard): True
AsDigital(baseProduct): null
AsDigital(digital): DigitalProduct

Отчёт ProductInfoService:
Product: #18 Базовый товар — 100 руб.
DigitalProduct: #19 Учебник — 990 руб., Размер: 12 МБ
PhysicalProduct: #20 Стол — 1500 руб., Вес: 12,5 кг, Склад: A-1
PromoProduct: #21 Кружка — 450 руб.
GiftCard: #22 Подарочная карта — 1000 руб., Размер: 1 МБ, Номинал: 1000 руб.
Всего товаров: 5

ProductStorage:
Add Product: True
Add DigitalProduct: True
Add PhysicalProduct: True
Add PromoProduct: True
Add GiftCard: True
Count: 5
CountByType: Цифровых: 2, Физических: 1, Акционных: 1
GetAt(-1): null
GetAt(100): null
FindDigitalByTitle("Учебник"): DigitalProduct
FindDigitalByTitle("Кружка"): null
Add шестого: False
Размер 0 отклонён: Размер файла должен быть больше нуля. (Parameter 'fileSizeMb')
```

Попытки изменить `Product.Id`, `Product.CreatedAt`, `Product.CreatedCount`, `OrderNumberGenerator.LastNumber`, `const` `Product.MaxPrice` и `static readonly` `Product.CatalogStartedAt` не компилируются; коды ошибок `CS0200`, `CS0131`, `CS0198`, `CS0176`, `CS0122` и `CS0712` приведены в таблице выше. Блок «Задание 7» подтверждает виртуальные вызовы, переопределение, скрытие через `new`, `sealed`, безопасный downcast, полиморфную работу с массивом `Product[]` и `ProductStorage` с проверками `is`/`as`.

## Распределение работы

Ниже — работа, выполненная в рамках задания 7. Я, как лидер группы, свела результаты в `main`, проверила сборку и оформила отчёт.

### Мария Титова (участник 1)

Мария обновила базовый `Product` и подготовила наследника `DigitalProduct`:

- перевела цену `Product.Price` на `decimal`, чтобы каталог не терял копейки;
- сделала `Product.GetInfo()` виртуальным и привела общую строку к формату `#Id Title — Price руб.`;
- переработала `DigitalProduct`: `DownloadUrl` и `FileSizeMb` теперь задаются через `init`;
- добавила приватный метод `EnsureFileSize`, который отклоняет нулевой и отрицательный размер файла;
- переопределила `DigitalProduct.GetInfo()` через `override` и вызов `base.GetInfo()`;
- сохранила `GetFullInfo()` для совместимости с предыдущими сценариями.

Исправленная проверка `EnsureFileSize` закрывает замечание преподавателя: положительный размер файла принимается, а неположительный отклоняется. Я влила изменения Марии из ветки `Member-1` в `main` и проверила, что новый контракт `Product` не ломает остальные классы.

### Роман Макаров (участник 2)

Роман реализовал физический и акционный товары:

- перевёл `PhysicalProduct.WeightKg` на `init` с приватной проверкой `EnsureWeight`;
- заменил nullable `WarehouseCode` на обязательный `string` с инициализатором;
- переопределил `PhysicalProduct.GetInfo()` и добавил в строку вес и склад через `base.GetInfo()`;
- создал `PromoProduct : Product` со свойством `DiscountPercent` и проверкой диапазона `0..50` в `EnsureDiscount`;
- скрыл `GetInfo()` через `new`, добавил вывод скидки и метод `ExplainDifference()`, объясняющий разницу между `new` и `override`.

### Александр Лебедев (участник 3)

Александр реализовал хранилище товаров `ProductStorage`:

- создал класс `ProductStorage` с массивом `Product[]` фиксированной ёмкости и счётчиком добавленных товаров;
- реализовал метод `Add(Product product)`, который возвращает `true` при успешном добавлении и `false`, если места нет, не выбрасывая исключений;
- реализовал метод `GetAt(int index)`, возвращающий `Product?` — `null` при неверном индексе;
- реализовал метод `CountByType()`, который подсчитывает цифровые, физические и акционные товары через проверку `is` и возвращает строку со статистикой;
- реализовал метод `FindDigitalByTitle(string title)`, который находит товар по названию и приводит его через `as` с проверкой на `null`;
- добавил приватные методы `HasFreeSlot()` для проверки свободного места и `IsValidIndex(int index)` для валидации индекса.

Код собирается и запускается; в сценарии задания 7 хранилище принимает пять товаров, корректно считает типы и возвращает `false` при переполнении.

### София Попова (участник 4, лидер группы)

Я выполнила задачу участника 4 и свела работу группы:

- создала `GiftCard : DigitalProduct` с номиналом и `sealed override GetInfo()`, который вызывает `base.GetInfo()`;
- реализовала `sealed class ProductTypeAnalyzer` с методами `GetTypeName()`, `Describe()`, `IsDigital()` и `AsDigital()`;
- реализовала `ProductInfoService.BuildCatalogReport()` с приватными `BuildLine()` и `CountTotal()`;
- добавила в `Program` сценарий задания 7: полиморфный массив `Product[]`, `GiftCard`, сравнение `promo.GetInfo()` и `((Product)promo).GetInfo()`, проверки `is`, `as`, `GetType()`, `switch` и демонстрацию `ProductStorage`;
- адаптировала старые сценарии под новый `Product.Price` типа `decimal` и `init`-свойства наследников;
- обновила `README`: исходный текст задания 7, структуру проекта, таблицу свойств, доказательство инкапсуляции, вывод программы, выводы и распределение работы.

## Выводы

**Виртуальный метод — это точка расширения.** `Product.GetInfo()` объявлен `virtual`, поэтому наследники могут добавлять свои данные, не меняя код, который работает с `Product`. В полиморфном цикле для `DigitalProduct`, `PhysicalProduct` и `GiftCard` вызываются их `override`-версии, и вызывающему коду не нужны проверки типа.

**`override` и `base` сохраняют общий контракт.** `DigitalProduct`, `PhysicalProduct` и `GiftCard` начинают строку с `base.GetInfo()`, поэтому идентификатор, название и цена всегда выводятся одинаково. Наследник добавляет только своё: размер файла, вес и склад или номинал карты.

**`new` — это скрытие, а не полиморфизм.** `PromoProduct.GetInfo()` виден через ссылку `PromoProduct`, но не через ссылку `Product`. В отчёте `ProductInfoService` скидка акционного товара не появляется, потому что сервис работает с базовым типом. Это не ошибка компилятора, а опасное поведение: код, который ожидает единый полиморфный вызов, может незаметно получить другую версию метода.

**`sealed` защищает договорённость.** `GiftCard.GetInfo()` нельзя переопределить дальше, а от `ProductTypeAnalyzer` нельзя наследоваться. Это уместно там, где поведение должно оставаться фиксированным: карта всегда выводит номинал, а анализатор всегда использует один и тот же набор правил.

**Преобразования должны быть безопасными.** Массив `Product[]` принимает любой наследник без приведения (upcast). Для обратного направления используются `is` с переменной, `as` с проверкой на `null` и `GetType().Name`; `AsDigital(baseProduct)` возвращает `null`, а `AsDigital(digital)` — объект. `switch` в `Describe()` идёт от самого конкретного типа к базовому, иначе `GiftCard` был бы перехвачен веткой `DigitalProduct`.

**LSP проверяется одним циклом.** Цикл `foreach (Product product in products)` печатает все товары без `is`-проверок и без приведения к конкретным типам. Для `override`-наследников подстановка работает корректно; пример `PromoProduct` показывает, что скрытый метод нарушает ожидания полиморфного кода и поэтому не должен использоваться там, где нужна единая точка вызова.

**Проверки предметной области остаются в силе.** `EnsureFileSize` отклоняет нулевой и отрицательный размер файла, `EnsureWeight` — неположительный вес, `EnsureDiscount` — скидку вне диапазона `0..50`. После исправления `DigitalProduct` положительный размер `12` принимается, а `0` отклоняется, что подтверждает вывод программы.

**`ProductStorage` соединяет полиморфизм и анализ типов.** Массив `Product[]` принимает любой товар через upcast, а `Add()` не падает при переполнении и возвращает `false`. `GetAt()` защищает от неверных индексов, `CountByType()` использует `is`, а `FindDigitalByTitle()` — `as` с проверкой на `null`. При этом `GiftCard` корректно считается цифровым товаром, потому что наследуется от `DigitalProduct`, а `PromoProduct` не попадает в результат поиска цифрового товара.

**Итог.** В проекте появились виртуальные методы, переопределение с `base`, скрытие через `new`, `sealed`, безопасные `is`/`as`-преобразования, `GetType()` и `switch` по типу. Сборка проходит без ошибок и предупреждений, а программа демонстрирует полиморфизм, разницу между `override` и `new` и работу с массивом товаров разных типов.

## Запуск

```bash
dotnet run --project Rabota_OOP/Rabota_OOP.csproj
```

Требуется .NET SDK 10.0 или новее.
