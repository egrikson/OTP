using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace ElectronicsStore.Reports.Builders;

internal sealed class WordBuilder : IDisposable
{
    private readonly WordprocessingDocument _document;
    private readonly MainDocumentPart _part;
    private readonly Body _body;

    public WordBuilder(Stream output)
    {
        _document = WordprocessingDocument.Create(output, DocumentFormat.OpenXml.WordprocessingDocumentType.Document);
        _part = _document.AddMainDocumentPart();
        _body = new Body();
        _part.Document = new Document(_body);
    }

    public void AddHeading(string text) => _body.Append(CreateParagraph(text, bold: true, fontSize: "28"));

    public void AddText(string text) => _body.Append(CreateParagraph(text));

    public void AddTable(IReadOnlyList<int> widths, IEnumerable<string[]> rows)
    {
        var tableRows = rows.ToList();
        if (tableRows.Count == 0 || widths.Count == 0 || widths.Any(width => width <= 0) ||
            tableRows.Any(row => row.Length != widths.Count))
        {
            throw new ArgumentException("Размеры таблицы не соответствуют ширине столбцов.");
        }

        var borders = new TableBorders(
            new TopBorder { Val = BorderValues.Single, Size = 4 },
            new LeftBorder { Val = BorderValues.Single, Size = 4 },
            new BottomBorder { Val = BorderValues.Single, Size = 4 },
            new RightBorder { Val = BorderValues.Single, Size = 4 },
            new InsideHorizontalBorder { Val = BorderValues.Single, Size = 4 },
            new InsideVerticalBorder { Val = BorderValues.Single, Size = 4 });
        var table = new Table(
            new TableProperties(
                new TableWidth { Width = widths.Sum().ToString(), Type = TableWidthUnitValues.Dxa },
                borders,
                new TableLayout { Type = TableLayoutValues.Fixed }),
            new TableGrid(widths.Select(width => new GridColumn { Width = width.ToString() })));
        var header = CreateRow(tableRows.First(), widths, bold: true);
        header.PrependChild(new TableRowProperties(new TableHeader()));
        table.Append(header);
        table.Append(tableRows.Skip(1).Select(row => CreateRow(row, widths, bold: false)));
        _body.Append(table);
    }

    public void Dispose()
    {
        _body.Append(new SectionProperties(
            new PageSize { Width = 11906, Height = 16838 },
            new PageMargin { Top = 1000, Bottom = 1000, Left = 1000, Right = 1000 }));
        _document.Dispose();
    }

    private static TableRow CreateRow(string[] values, IReadOnlyList<int> widths, bool bold) =>
        new(values.Select((value, index) => new TableCell(
            new TableCellProperties(new TableCellWidth
            {
                Width = widths[index].ToString(),
                Type = TableWidthUnitValues.Dxa
            }),
            CreateParagraph(value, bold))));

    private static Paragraph CreateParagraph(string text, bool bold = false, string fontSize = "22")
    {
        var properties = new RunProperties(new RunFonts { Ascii = "Arial", HighAnsi = "Arial" });
        if (bold)
        {
            properties.Append(new Bold());
        }

        properties.Append(new FontSize { Val = fontSize });
        return new Paragraph(new Run(properties, new Text(text) { Space = DocumentFormat.OpenXml.SpaceProcessingModeValues.Preserve }));
    }
}
