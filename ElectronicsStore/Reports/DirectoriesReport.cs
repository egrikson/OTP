using ElectronicsStore.Entities.Enums;
using ElectronicsStore.Reports.Builders;
using ElectronicsStore.Repositories;
using Microsoft.Extensions.Logging;

namespace ElectronicsStore.Reports;

internal sealed class DirectoriesReport(IProductRepository products, ICustomerRepository customers,
    ISupplierRepository suppliers, ILogger<DirectoriesReport> logger)
{
    public void Save(string path, bool includeProducts, bool includeCustomers, bool includeSuppliers)
    {
        logger.LogInformation("Справочники Word: товары {Products}, клиенты {Customers}, поставщики {Suppliers}",
            includeProducts, includeCustomers, includeSuppliers);
        ReportOutput.Save(path, logger, stream =>
        {
            if (!includeProducts && !includeCustomers && !includeSuppliers)
            {
                throw new ArgumentException("Выберите хотя бы один справочник.");
            }

            using var builder = new WordBuilder(stream);
            builder.AddHeading("Справочники магазина электроники");
            if (includeProducts)
            {
                AddDirectory(builder, "Товары", [650, 2000, 1700, 1600, 2500, 1150],
                    ["Код", "Модель", "Производитель", "Категория", "Характеристики", "Цена, руб."],
                    products.ReadProducts().Select(product => new[]
                    {
                        product.Id.ToString(), product.Name, product.Manufacturer,
                        ProductCategoryNames.Get(product.Category), FormatFeatures(product.Features),
                        product.Price.ToString("N2")
                    }));
            }

            if (includeCustomers)
            {
                AddDirectory(builder, "Клиенты", [650, 3000, 2200, 3750],
                    ["Код", "ФИО", "Телефон", "Электронная почта"],
                    customers.ReadCustomers().Select(customer => new[]
                    {
                        customer.Id.ToString(), customer.FullName, customer.Phone, customer.Email
                    }));
            }

            if (includeSuppliers)
            {
                AddDirectory(builder, "Поставщики", [650, 3500, 3250, 2200],
                    ["Код", "Название", "Контактное лицо", "Телефон"],
                    suppliers.ReadSuppliers().Select(supplier => new[]
                    {
                        supplier.Id.ToString(), supplier.Name, supplier.ContactPerson, supplier.Phone
                    }));
            }
        });
    }

    private static void AddDirectory(WordBuilder builder, string title, int[] widths, string[] headers,
        IEnumerable<string[]> rows)
    {
        var records = rows.ToList();
        builder.AddHeading(title);
        builder.AddText($"Записей: {records.Count}");
        builder.AddTable(widths, records.Prepend(headers));
    }

    private static string FormatFeatures(ProductFeatures features)
    {
        if (features == ProductFeatures.None)
        {
            return "—";
        }

        return string.Join(", ", Enum.GetValues<ProductFeatures>()
            .Where(feature => feature != ProductFeatures.None && features.HasFlag(feature))
            .Select(feature => feature switch
            {
                ProductFeatures.WiFi => "Wi-Fi",
                ProductFeatures.Bluetooth => "Bluetooth",
                ProductFeatures.Nfc => "NFC",
                ProductFeatures.FiveG => "5G",
                ProductFeatures.Gps => "GPS",
                ProductFeatures.WaterResistance => "Влагозащита",
                ProductFeatures.WirelessCharging => "Беспроводная зарядка",
                _ => feature.ToString()
            }));
    }
}
