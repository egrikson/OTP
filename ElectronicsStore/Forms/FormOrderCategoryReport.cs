using ElectronicsStore.Reports;

namespace ElectronicsStore.Forms;

internal sealed class FormOrderCategoryReport : ReportForm
{
    private readonly OrderCategoryReport _report;
    private readonly DateTimePicker _date;

    public FormOrderCategoryReport(OrderCategoryReport report)
        : base("Заказы по категориям в PDF", "pdf", "Документ PDF (*.pdf)|*.pdf", "Заказы по категориям.pdf")
    {
        _report = report;
        _date = AddDatePicker("Дата заказов", DateTime.Today);
    }

    protected override void Generate(string path) => _report.Save(path, _date.Value);
}
