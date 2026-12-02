namespace Adapter;

public class MainForm : Form
{
    private readonly ComboBox _roadBox = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _transportBox = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox _logBox = new()
    {
        Multiline = true,
        ReadOnly = true,
        ScrollBars = ScrollBars.Vertical,
        BackColor = Color.White
    };
    private readonly Donkey _donkey = new("Иа");

    private readonly Road[] _roads =
    {
        new("Шоссе", "асфальт"),
        new("Просёлок", "грунт"),
        new("Горная тропа", "камни")
    };

    public MainForm()
    {
        Text = "Лаба 2 — Adapter: Транспорт, Машина, Дорога, Осёл, Седло";
        ClientSize = new Size(860, 600);
        Font = new Font("Segoe UI", 10F);
        StartPosition = FormStartPosition.CenterScreen;

        BuildUi();
    }

    private void BuildUi()
    {
        var title = new Label
        {
            Text = "«Седло» — адаптер: превращает «Осла» в «Транспорт» с методом Drive(road).",
            Location = new Point(12, 12),
            Size = new Size(830, 24)
        };

        var tripGroup = new GroupBox
        {
            Text = "Поездка",
            Location = new Point(12, 45),
            Size = new Size(400, 190)
        };

        var roadLabel = new Label { Text = "Дорога:", Location = new Point(12, 30), AutoSize = true };
        _roadBox.Location = new Point(110, 26);
        _roadBox.Size = new Size(270, 27);
        _roadBox.Items.AddRange(_roads.Select(r => $"{r.Name} ({r.Surface})").Cast<object>().ToArray());
        _roadBox.SelectedIndex = 0;

        var transportLabel = new Label { Text = "Транспорт:", Location = new Point(12, 70), AutoSize = true };
        _transportBox.Location = new Point(110, 66);
        _transportBox.Size = new Size(270, 27);
        _transportBox.Items.AddRange(new object[] { "Машина", "Осёл в седле" });
        _transportBox.SelectedIndex = 0;

        var driveButton = new Button
        {
            Text = "Ехать",
            Location = new Point(12, 110),
            Size = new Size(120, 38)
        };
        driveButton.Click += Drive_Click;

        var feedButton = new Button
        {
            Text = "Покормить осла",
            Location = new Point(145, 110),
            Size = new Size(180, 38)
        };
        feedButton.Click += (_, _) => AppendLog(_donkey.Eat());

        tripGroup.Controls.AddRange(new Control[]
        {
            roadLabel, _roadBox, transportLabel, _transportBox, driveButton, feedButton
        });

        _logBox.Location = new Point(430, 45);
        _logBox.Size = new Size(418, 190);
        _logBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        Controls.AddRange(new Control[] { title, tripGroup, _logBox });
    }

    private void Drive_Click(object? sender, EventArgs e)
    {
        var road = _roads[_roadBox.SelectedIndex];

        Transport transport = _transportBox.SelectedIndex == 0
            ? new Car()
            : new Saddle(_donkey);

        AppendLog(transport.Drive(road));
    }

    private void AppendLog(string message)
    {
        _logBox.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}{Environment.NewLine}");
    }
}
