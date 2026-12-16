using ElectronicsStore.Reports;

namespace ElectronicsStore.Forms;

internal sealed class FormDirectoriesReport : ReportForm
{
    private readonly DirectoriesReport _report;
    private readonly CheckBox _products;
    private readonly CheckBox _customers;
    private readonly CheckBox _suppliers;

    public FormDirectoriesReport(DirectoriesReport report)
        : base("Справочники в Word", "docx", "Документ Word (*.docx)|*.docx", "Справочники.docx")
    {
        _report = report;
        _products = AddCheckBox("Товары");
        _customers = AddCheckBox("Клиенты");
        _suppliers = AddCheckBox("Поставщики");
    }

    protected override string? GetValidationError() =>
        _products.Checked || _customers.Checked || _suppliers.Checked ? null : "Выберите хотя бы один справочник.";

    protected override void Generate(string path) => _report.Save(path, _products.Checked, _customers.Checked, _suppliers.Checked);
}
