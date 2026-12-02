namespace Flyweight;

public class MainForm : Form
{
    private readonly ProductInfoFactory _factory = new();
    private readonly List<OrderLine> _lines = new();
    private readonly ComboBox _productBox = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly NumericUpDown _quantityBox = new() { Minimum = 1, Maximum = 20, Value = 1 };
    private readonly ListBox _linesBox = new();
    private readonly Label _createdLabel = new() { AutoSize = true };
    private readonly Label _hitsLabel = new() { AutoSize = true };
    private readonly Label _uniqueLabel = new() { AutoSize = true };
    private readonly List<string> _skus = new();

    public MainForm()
    {
        Text = "Лаба 2 — Flyweight (Cache): каталог товаров";
        ClientSize = new Size(880, 570);
        Font = new Font("Segoe UI", 10F);
        StartPosition = FormStartPosition.CenterScreen;

        BuildUi();
    }

    private void BuildUi()
    {
        var title = new Label
        {
            Text = "Один ProductInfo на SKU разделяется всеми строками заказа; количество — внешнее состояние OrderLine.",
            Location = new Point(12, 12),
            Size = new Size(850, 24)
        };

        var addGroup = new GroupBox
        {
            Text = "Добавить в заказ",
            Location = new Point(12, 45),
            Size = new Size(400, 200)
        };

        var productLabel = new Label { Text = "Товар:", Location = new Point(12, 30), AutoSize = true };
        _productBox.Location = new Point(90, 26);
        _productBox.Size = new Size(295, 27);

        foreach (var (sku, name) in _factory.Catalog)
        {
            _skus.Add(sku);
            _productBox.Items.Add($"{sku} — {name}");
        }

        _productBox.SelectedIndex = 0;

        var quantityLabel = new Label { Text = "Количество:", Location = new Point(12, 70), AutoSize = true };
        _quantityBox.Location = new Point(120, 66);
        _quantityBox.Size = new Size(120, 27);

        var addButton = new Button
        {
            Text = "Добавить в заказ",
            Location = new Point(12, 105),
            Size = new Size(295, 38)
        };
        addButton.Click += Add_Click;

        var checkButton = new Button
        {
            Text = "Проверить ссылки на ProductInfo",
            Location = new Point(12, 150),
            Size = new Size(295, 38)
        };
        checkButton.Click += CheckReferences_Click;

        addGroup.Controls.AddRange(new Control[]
        {
            productLabel, _productBox, quantityLabel, _quantityBox, addButton, checkButton
        });

        var statsGroup = new GroupBox
        {
            Text = "Статистика кэша",
            Location = new Point(12, 260),
            Size = new Size(400, 120)
        };

        _createdLabel.Location = new Point(14, 28);
        _hitsLabel.Location = new Point(14, 58);
        _uniqueLabel.Location = new Point(14, 88);

        statsGroup.Controls.AddRange(new Control[] { _createdLabel, _hitsLabel, _uniqueLabel });

        _linesBox.Location = new Point(430, 45);
        _linesBox.Size = new Size(438, 330);
        _linesBox.HorizontalScrollbar = true;
        _linesBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

        Controls.AddRange(new Control[] { title, addGroup, statsGroup, _linesBox });

        RefreshStats();
    }

    private void Add_Click(object? sender, EventArgs e)
    {
        var sku = _skus[_productBox.SelectedIndex];
        var info = _factory.Get(sku);
        _lines.Add(new OrderLine(info, (int)_quantityBox.Value));

        _linesBox.Items.Clear();
        foreach (var line in _lines)
            _linesBox.Items.Add(line.ToString());

        RefreshStats();
    }

    private void CheckReferences_Click(object? sender, EventArgs e)
    {
        var first = _factory.Get("SKU-1");
        var second = _factory.Get("SKU-1");

        MessageBox.Show(
            $"ReferenceEquals(first, second) = {ReferenceEquals(first, second)}\r\n" +
            $"HashCode первого: {first.GetHashCode()}\r\n" +
            $"HashCode второго: {second.GetHashCode()}\r\n\r\n" +
            "Оба вызова Get(\"SKU-1\") вернули один и тот же объект ProductInfo.",
            "Flyweight / Cache",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);

        RefreshStats();
    }

    private void RefreshStats()
    {
        _createdLabel.Text = $"Создано объектов ProductInfo: {_factory.CreatedCount}";
        _hitsLabel.Text = $"Попаданий в кэш: {_factory.CacheHits}";
        _uniqueLabel.Text = $"Уникальных товаров в кэше: {_factory.UniqueCount}";
    }
}
