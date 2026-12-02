namespace Facade;

public class MainForm : Form
{
    private readonly ComboBox _userBox = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox _outputBox = new()
    {
        Multiline = true,
        ReadOnly = true,
        ScrollBars = ScrollBars.Vertical,
        BackColor = Color.White
    };
    private readonly ShopFacade _facade = new();

    public MainForm()
    {
        Text = "Лаба 2 — Facade: шлюз к двум базам данных";
        ClientSize = new Size(860, 560);
        Font = new Font("Segoe UI", 10F);
        StartPosition = FormStartPosition.CenterScreen;

        BuildUi();
    }

    private void BuildUi()
    {
        var title = new Label
        {
            Text = "Фасад скрывает UsersDbContext и OrdersDbContext, предоставляя один метод GetUserSummary().",
            Location = new Point(12, 12),
            Size = new Size(830, 24)
        };

        var requestGroup = new GroupBox
        {
            Text = "Запрос через фасад",
            Location = new Point(12, 45),
            Size = new Size(400, 150)
        };

        var userLabel = new Label { Text = "Пользователь:", Location = new Point(12, 30), AutoSize = true };
        _userBox.Location = new Point(130, 26);
        _userBox.Size = new Size(245, 27);
        _userBox.Items.AddRange(new object[]
        {
            "1 — Иван",
            "2 — Мария",
            "3 — Пётр (без заказов)"
        });
        _userBox.SelectedIndex = 0;

        var showButton = new Button
        {
            Text = "Показать сводку",
            Location = new Point(12, 78),
            Size = new Size(300, 40)
        };
        showButton.Click += Show_Click;

        requestGroup.Controls.AddRange(new Control[] { userLabel, _userBox, showButton });

        _outputBox.Location = new Point(430, 45);
        _outputBox.Size = new Size(418, 500);
        _outputBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;

        Controls.AddRange(new Control[] { title, requestGroup, _outputBox });
    }

    private void Show_Click(object? sender, EventArgs e)
    {
        var userId = _userBox.SelectedIndex + 1;
        _outputBox.Text = _facade.GetUserSummary(userId);
    }
}
