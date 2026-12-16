namespace ElectronicsStore.Forms;

internal abstract class ReportForm : Form
{
    private readonly TableLayoutPanel _parameters = new()
    {
        AutoSize = true,
        ColumnCount = 2,
        Dock = DockStyle.Fill
    };

    protected ReportForm(string title, string extension, string filter, string fileName)
    {
        Text = title;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MinimizeBox = false;
        MaximizeBox = false;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        MinimumSize = new Size(420, 0);

        var saveButton = new Button { Text = "Сохранить…", AutoSize = true };
        saveButton.Click += (_, _) => SaveReport(extension, filter, fileName);
        var closeButton = new Button { Text = "Закрыть", AutoSize = true, DialogResult = DialogResult.Cancel };
        var buttons = new FlowLayoutPanel
        {
            AutoSize = true,
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft
        };
        buttons.Controls.Add(closeButton);
        buttons.Controls.Add(saveButton);
        AcceptButton = saveButton;
        CancelButton = closeButton;

        var layout = new TableLayoutPanel { AutoSize = true, Dock = DockStyle.Fill, Padding = new Padding(12), ColumnCount = 1 };
        layout.Controls.Add(_parameters, 0, 0);
        layout.Controls.Add(buttons, 0, 1);
        Controls.Add(layout);
    }

    protected CheckBox AddCheckBox(string text)
    {
        var checkBox = new CheckBox { Text = text, AutoSize = true, Checked = true };
        _parameters.Controls.Add(checkBox, 0, _parameters.RowCount++);
        _parameters.SetColumnSpan(checkBox, 2);
        return checkBox;
    }

    protected DateTimePicker AddDatePicker(string label, DateTime initialDate)
    {
        var picker = new DateTimePicker { Format = DateTimePickerFormat.Short, Value = initialDate };
        var row = _parameters.RowCount++;
        _parameters.Controls.Add(new Label { Text = label, AutoSize = true, Anchor = AnchorStyles.Left }, 0, row);
        _parameters.Controls.Add(picker, 1, row);
        return picker;
    }

    protected virtual string? GetValidationError() => null;

    protected abstract void Generate(string path);

    private void SaveReport(string extension, string filter, string fileName)
    {
        var error = GetValidationError();
        if (error is not null)
        {
            MessageBox.Show(this, error, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = Text,
            Filter = filter,
            DefaultExt = extension,
            AddExtension = true,
            OverwritePrompt = true,
            FileName = fileName
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        if (!string.Equals(Path.GetExtension(dialog.FileName), $".{extension}", StringComparison.OrdinalIgnoreCase))
        {
            MessageBox.Show(this, $"Выберите имя файла с расширением .{extension}.", Text,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            Generate(dialog.FileName);
            MessageBox.Show(this, "Отчёт сохранён.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Ошибка формирования отчёта", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
