using System.Globalization;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Font = DocumentFormat.OpenXml.Spreadsheet.Font;

namespace ElectronicsStore.Reports.Builders;

internal sealed class ExcelBuilder : IDisposable
{
    private readonly SpreadsheetDocument _document;
    private readonly Columns _columns = new();
    private readonly SheetData _rows = new();

    public ExcelBuilder(Stream output)
    {
        _document = SpreadsheetDocument.Create(output, DocumentFormat.OpenXml.SpreadsheetDocumentType.Workbook);
        var workbook = _document.AddWorkbookPart();
        workbook.Workbook = new Workbook();
        var styles = workbook.AddNewPart<WorkbookStylesPart>();
        styles.Stylesheet = CreateStyles();
        var worksheet = workbook.AddNewPart<WorksheetPart>();
        worksheet.Worksheet = new Worksheet(_columns, _rows);
        workbook.Workbook.AppendChild(new Sheets()).Append(new Sheet
        {
            Id = workbook.GetIdOfPart(worksheet),
            SheetId = 1,
            Name = "Движение товаров"
        });
    }

    public void AddHeading(string text) => _rows.Append(new Row(CreateCell(text, 1)));

    public void AddText(string text) => _rows.Append(new Row(CreateCell(text, 0)));

    public void AddTable(string[] headers, double[] widths, IEnumerable<object[]> rows, object[] totals)
    {
        var data = rows.ToList();
        if (headers.Length == 0 || widths.Length != headers.Length ||
            widths.Any(width => !double.IsFinite(width) || width <= 0 || width > 255) ||
            totals.Length != headers.Length || data.Any(row => row.Length != headers.Length))
        {
            throw new ArgumentException("Размеры таблицы не соответствуют числу столбцов.");
        }

        _columns.Append(widths.Select((width, index) => new Column
        {
            Min = (uint)index + 1,
            Max = (uint)index + 1,
            Width = width,
            CustomWidth = true
        }));
        _rows.Append(new Row(headers.Select(header => CreateCell(header, 2))));
        _rows.Append(data.Select(row => new Row(row.Select(value => CreateCell(value, value is decimal ? 4u : 3u)))));
        _rows.Append(new Row(totals.Select(value => CreateCell(value, value is decimal ? 6u : 5u))));
    }

    public void Dispose() => _document.Dispose();

    private static Cell CreateCell(object value, uint style)
    {
        if (value is string text)
        {
            return new Cell(new InlineString(new Text(text)
            {
                Space = DocumentFormat.OpenXml.SpaceProcessingModeValues.Preserve
            }))
            {
                DataType = CellValues.InlineString,
                StyleIndex = style
            };
        }

        return new Cell
        {
            DataType = CellValues.Number,
            CellValue = new CellValue(Convert.ToString(value, CultureInfo.InvariantCulture) ?? "0"),
            StyleIndex = style
        };
    }

    private static Stylesheet CreateStyles() => new(
        new Fonts(
            new Font(new FontSize { Val = 11 }, new FontName { Val = "Arial" }),
            new Font(new Bold(), new FontSize { Val = 11 }, new FontName { Val = "Arial" })),
        new Fills(
            new Fill(new PatternFill { PatternType = PatternValues.None }),
            new Fill(new PatternFill { PatternType = PatternValues.Gray125 })),
        new Borders(
            new Border(),
            new Border(
                new LeftBorder { Style = BorderStyleValues.Thin },
                new RightBorder { Style = BorderStyleValues.Thin },
                new TopBorder { Style = BorderStyleValues.Thin },
                new BottomBorder { Style = BorderStyleValues.Thin },
                new DiagonalBorder())),
        new CellStyleFormats(new CellFormat()),
        new CellFormats(
            CreateFormat(0, 0),
            CreateFormat(1, 0),
            CreateFormat(1, 1, horizontal: HorizontalAlignmentValues.Center),
            CreateFormat(0, 1),
            CreateFormat(0, 1, numberFormat: 4),
            CreateFormat(1, 1),
            CreateFormat(1, 1, numberFormat: 4)),
        new CellStyles(new CellStyle { Name = "Normal", FormatId = 0, BuiltinId = 0 }));

    private static CellFormat CreateFormat(uint font, uint border, uint numberFormat = 0,
        HorizontalAlignmentValues? horizontal = null)
    {
        var format = new CellFormat
        {
            FontId = font,
            BorderId = border,
            FillId = 0,
            NumberFormatId = numberFormat,
            FormatId = 0,
            ApplyFont = true,
            ApplyBorder = border != 0,
            ApplyNumberFormat = numberFormat != 0
        };
        if (horizontal.HasValue)
        {
            format.Alignment = new Alignment { Horizontal = horizontal.Value, WrapText = true };
            format.ApplyAlignment = true;
        }

        return format;
    }
}
