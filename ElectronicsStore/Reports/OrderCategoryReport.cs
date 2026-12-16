using ElectronicsStore.Reports.Builders;
using ElectronicsStore.Repositories;
using Microsoft.Extensions.Logging;

namespace ElectronicsStore.Reports;

internal sealed class OrderCategoryReport(IOrderRepository orders, IProductRepository products,
    ILogger<OrderCategoryReport> logger)
{
    public void Save(string path, DateTime date)
    {
        var day = date.Date;
        logger.LogInformation("Заказы по категориям PDF за {Date}", day);
        ReportOutput.Save(path, logger, stream =>
        {
            var categories = orders.ReadOrderItems(day, day.AddDays(1))
                .Where(item => item.Count > 0)
                .Join(products.ReadProducts(), item => item.ProductId, product => product.Id,
                    (item, product) => new { Category = ProductCategoryNames.Get(product.Category), item.Count })
                .GroupBy(item => item.Category)
                .Select(group => new { Category = group.Key, Count = group.Sum(item => (long)item.Count) })
                .OrderByDescending(item => item.Count).ThenBy(item => item.Category).ToList();
            var builder = new PdfBuilder();
            builder.AddHeading("Заказанные товары по категориям");
            builder.AddText($"Дата: {day:dd.MM.yyyy}");
            if (categories.Count == 0)
            {
                builder.AddText("За выбранную дату заказанных товаров нет.");
            }
            else
            {
                var total = categories.Sum(item => item.Count);
                builder.AddText($"Всего заказано: {total} шт.");
                builder.AddPieChart(categories.Select(item => item.Category).ToArray(),
                    categories.Select(item => (double)item.Count).ToArray());
                foreach (var category in categories)
                {
                    builder.AddText($"{category.Category} — {category.Count} шт. ({(decimal)category.Count / total:P1})");
                }
            }

            builder.Save(stream);
        });
    }
}
