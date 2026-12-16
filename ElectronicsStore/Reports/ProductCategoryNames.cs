using ElectronicsStore.Entities.Enums;

namespace ElectronicsStore.Reports;

internal static class ProductCategoryNames
{
    public static string Get(ProductCategory category) => category switch
    {
        ProductCategory.Smartphone => "Смартфоны",
        ProductCategory.Laptop => "Ноутбуки",
        ProductCategory.Tablet => "Планшеты",
        ProductCategory.Television => "Телевизоры",
        ProductCategory.Audio => "Аудиотехника",
        ProductCategory.Accessory => "Аксессуары",
        _ => "Без категории"
    };
}
