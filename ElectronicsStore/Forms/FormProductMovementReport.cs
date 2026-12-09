using ElectronicsStore.Reports;

namespace ElectronicsStore.Forms;

internal sealed class FormProductMovementReport : ReportForm
{
    private readonly ProductMovementReport _report;
    private readonly DateTimePicker _dateFrom;
    private readonly DateTimePicker _dateTo;

    public FormProductMovementReport(ProductMovementReport report)
        : base("Движение товаров в Excel", "xlsx", "Книга Excel (*.xlsx)|*.xlsx", "Движение товаров.xlsx")
    {
        _report = report;
        var today = DateTime.Today;
        _dateFrom = AddDatePicker("Начало периода", today.AddDays(1 - today.Day));
        _dateTo = AddDatePicker("Конец периода", today);
    }

    protected override string? GetValidationError() =>
        _dateFrom.Value.Date <= _dateTo.Value.Date ? null : "Конец периода должен быть не раньше начала.";

    protected override void Generate(string path) => _report.Save(path, _dateFrom.Value, _dateTo.Value);
}
