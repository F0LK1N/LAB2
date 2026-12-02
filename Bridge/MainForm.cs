namespace Bridge;

public class MainForm : Form
{
    private readonly ComboBox _implementationBox = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _loggerBox = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox _messageBox = new();
    private readonly TextBox _logBox = new()
    {
        Multiline = true,
        ReadOnly = true,
        ScrollBars = ScrollBars.Vertical,
        BackColor = Color.White
    };

    private readonly FileLogImplementation _fileLog =
        new(Path.Combine(AppContext.BaseDirectory, "shop.log"));

    public MainForm()
    {
        Text = "Лаба 2 — Bridge: логирование интернет-магазина";
        ClientSize = new Size(880, 580);
        Font = new Font("Segoe UI", 10F);
        StartPosition = FormStartPosition.CenterScreen;

        BuildUi();
    }

    private void BuildUi()
    {
        var title = new Label
        {
            Text = "Bridge: абстракция Logger и реализация ILogImplementation меняются независимо.",
            Location = new Point(12, 12),
            Size = new Size(850, 24)
        };

        var settingsGroup = new GroupBox
        {
            Text = "Настройки",
            Location = new Point(12, 45),
            Size = new Size(390, 130)
        };

        var implementationLabel = new Label { Text = "Реализация:", Location = new Point(12, 28), AutoSize = true };
        _implementationBox.Location = new Point(130, 24);
        _implementationBox.Size = new Size(245, 27);
        _implementationBox.Items.AddRange(new object[] { "Окно (TextBox)", "Файл (shop.log)" });
        _implementationBox.SelectedIndex = 0;

        var loggerLabel = new Label { Text = "Абстракция:", Location = new Point(12, 68), AutoSize = true };
        _loggerBox.Location = new Point(130, 64);
        _loggerBox.Size = new Size(245, 27);
        _loggerBox.Items.AddRange(new object[] { "StoreLogger (магазин)", "OrderLogger (заказ #42)" });
        _loggerBox.SelectedIndex = 0;

        settingsGroup.Controls.AddRange(new Control[]
        {
            implementationLabel, _implementationBox, loggerLabel, _loggerBox
        });

        var messageGroup = new GroupBox
        {
            Text = "Сообщение",
            Location = new Point(12, 185),
            Size = new Size(390, 150)
        };

        _messageBox.Location = new Point(12, 26);
        _messageBox.Size = new Size(366, 27);
        _messageBox.Text = "Оформлен новый заказ";

        var infoButton = new Button { Text = "Info", Location = new Point(12, 80), Size = new Size(110, 40) };
        infoButton.Click += (_, _) => LogCurrent("INFO");

        var warnButton = new Button { Text = "Warn", Location = new Point(130, 80), Size = new Size(110, 40) };
        warnButton.Click += (_, _) => LogCurrent("WARN");

        var errorButton = new Button { Text = "Error", Location = new Point(248, 80), Size = new Size(130, 40) };
        errorButton.Click += (_, _) => LogCurrent("ERROR");

        messageGroup.Controls.AddRange(new Control[] { _messageBox, infoButton, warnButton, errorButton });

        var flushButton = new Button
        {
            Text = "Flush (записать буфер в файл)",
            Location = new Point(12, 345),
            Size = new Size(190, 38)
        };
        flushButton.Click += Flush_Click;

        var readButton = new Button
        {
            Text = "Прочитать shop.log",
            Location = new Point(208, 345),
            Size = new Size(194, 38)
        };
        readButton.Click += ReadFile_Click;

        var clearButton = new Button
        {
            Text = "Очистить окно лога",
            Location = new Point(12, 389),
            Size = new Size(390, 38)
        };
        clearButton.Click += (_, _) => _logBox.Clear();

        _logBox.Location = new Point(415, 45);
        _logBox.Size = new Size(453, 500);
        _logBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;

        Controls.AddRange(new Control[]
        {
            title, settingsGroup, messageGroup, flushButton, readButton, clearButton, _logBox
        });
    }

    private Logger CreateLogger()
    {
        var implementation = _implementationBox.SelectedIndex == 0
            ? (ILogImplementation)new TextBoxLogImplementation(AppendLog)
            : _fileLog;

        return _loggerBox.SelectedIndex == 0
            ? new StoreLogger(implementation, "Магазин")
            : new OrderLogger(implementation, 42);
    }

    private void LogCurrent(string level)
    {
        var logger = CreateLogger();
        var message = _messageBox.Text;

        switch (level)
        {
            case "INFO":
                logger.Info(message);
                break;
            case "WARN":
                logger.Warn(message);
                break;
            default:
                logger.Error(message);
                break;
        }
    }

    private void Flush_Click(object? sender, EventArgs e)
    {
        _fileLog.Flush();
        AppendLog($"Буфер записан в файл: {_fileLog.Path}");
    }

    private void ReadFile_Click(object? sender, EventArgs e)
    {
        if (!File.Exists(_fileLog.Path))
        {
            AppendLog("Файл shop.log пока не создан. Нажмите Flush.");
            return;
        }

        AppendLog("--- начало shop.log ---");
        AppendLog(File.ReadAllText(_fileLog.Path).TrimEnd());
        AppendLog("--- конец shop.log ---");
    }

    private void AppendLog(string message)
    {
        _logBox.AppendText(message + Environment.NewLine);
    }
}
