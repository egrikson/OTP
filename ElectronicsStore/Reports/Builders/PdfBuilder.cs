using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.Rendering;

namespace ElectronicsStore.Reports.Builders;

internal sealed class PdfBuilder
{
    private readonly Document _document = new();
    private readonly Section _section;

    public PdfBuilder()
    {
        _document.Styles[StyleNames.Normal]!.Font.Name = "Arial";
        _section = _document.AddSection();
    }

    public void AddHeading(string text)
    {
        var heading = _section.AddParagraph(text);
        heading.Format.Font.Size = 18;
        heading.Format.Font.Bold = true;
        heading.Format.SpaceAfter = Unit.FromCentimeter(0.35);
    }

    public void AddText(string text) => _section.AddParagraph(text);

    public void AddPieChart(IReadOnlyList<string> labels, IReadOnlyList<double> values)
    {
        if (labels.Count == 0 || values.Count != labels.Count ||
            values.Any(value => !double.IsFinite(value) || value <= 0))
        {
            throw new ArgumentException("Для диаграммы нужны подписи и положительные значения.");
        }

        var chart = new Chart(ChartType.Pie2D)
        {
            Width = Unit.FromCentimeter(15),
            Height = Unit.FromCentimeter(10)
        };
        chart.Format.Font.Name = "Arial";
        chart.SeriesCollection.AddSeries().Add(values.ToArray());
        chart.XValues.AddXSeries().Add(labels.ToArray());
        chart.BottomArea.AddLegend().Format.Font.Name = "Arial";
        _section.Add(chart);
    }

    public void Save(Stream output)
    {
        var renderer = new PdfDocumentRenderer { Document = _document };
        renderer.RenderDocument();
        renderer.PdfDocument.Save(output, closeStream: false);
    }
}
