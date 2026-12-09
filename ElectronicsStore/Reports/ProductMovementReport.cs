using ElectronicsStore.Reports.Builders;
using ElectronicsStore.Repositories;
using Microsoft.Extensions.Logging;

namespace ElectronicsStore.Reports;

internal sealed class ProductMovementReport(IProductRepository products, IOrderRepository orders,
    ISupplyRepository supplies, ILogger<ProductMovementReport> logger)
{
    public void Save(string path, DateTime dateFrom, DateTime dateTo)
    {
        var start = dateFrom.Date;
        var end = dateTo.Date;
        logger.LogInformation("Движение товаров Excel с {DateFrom} по {DateTo}", start, end);
        ReportOutput.Save(path, logger, stream =>
        {
            if (end < start)
            {
                throw new ArgumentException("Конец периода должен быть не раньше начала.");
            }

            var dateBefore = end.AddDays(1);
            var ordered = orders.ReadOrderItems(start, dateBefore)
                .Select(item => (item.ProductId, OrderedCount: (long)item.Count,
                    OrderedAmount: item.Price * item.Count, SuppliedCount: 0L, SuppliedAmount: 0m));
            var supplied = supplies.ReadSupplies(start, dateBefore.AddTicks(-1))
                .Select(supply => (supply.ProductId, OrderedCount: 0L, OrderedAmount: 0m,
                    SuppliedCount: (long)supply.Count, SuppliedAmount: supply.PurchasePrice * supply.Count));
            var rows = ordered.Concat(supplied)
                .GroupBy(operation => operation.ProductId)
                .Join(products.ReadProducts(), group => group.Key, product => product.Id, (group, product) => new
                {
                    product.Id,
                    product.Name,
                    OrderedCount = group.Sum(item => item.OrderedCount),
                    OrderedAmount = group.Sum(item => item.OrderedAmount),
                    SuppliedCount = group.Sum(item => item.SuppliedCount),
                    SuppliedAmount = group.Sum(item => item.SuppliedAmount)
                })
                .OrderBy(row => row.Name).ThenBy(row => row.Id).ToList();

            using var builder = new ExcelBuilder(stream);
            builder.AddHeading("Движение товаров");
            builder.AddText($"Период с {start:dd.MM.yyyy} по {end:dd.MM.yyyy} включительно");
            if (rows.Count == 0)
            {
                builder.AddText("За выбранный период операций нет.");
            }

            builder.AddTable(
                ["Код", "Товар", "Заказано, шт.", "Заказано, руб.", "Поставлено, шт.", "Поставлено, руб."],
                [10, 36, 18, 19, 18, 21],
                rows.Select(row => new object[]
                {
                    row.Id, row.Name, row.OrderedCount, row.OrderedAmount, row.SuppliedCount, row.SuppliedAmount
                }),
                ["Итого", "", rows.Sum(row => row.OrderedCount), rows.Sum(row => row.OrderedAmount),
                    rows.Sum(row => row.SuppliedCount), rows.Sum(row => row.SuppliedAmount)]);
        });
    }
}
