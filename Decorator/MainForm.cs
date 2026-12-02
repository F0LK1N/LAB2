namespace Decorator;

public class MainForm : Form
{
    private readonly ComboBox _deliveryBox = new() { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly NumericUpDown _totalBox = new()
    {
        Maximum = 1_000_000,
        Minimum = 0,
        Increment = 500,
        Value = 10_000,
        DecimalPlaces = 0
    };
    private readonly CheckBox _expressCheck = new() { Text = "Экспресс-доставка (декоратор)" };
    private readonly Label _nameLabel = new() { AutoSize = true, Font = new Font("Segoe UI", 11F, FontStyle.Bold) };
    private readonly Label _costLabel = new() { AutoSize = true };
    private readonly Label _statusLabel = new() { AutoSize = false };

    public MainForm()
    {
        Text = "Лаба 2 — Decorator: способы доставки и экспресс-доставка";
        ClientSize = new Size(860, 560);
        Font = new Font("Segoe UI", 10F);
        StartPosition = FormStartPosition.CenterScreen;

        BuildUi();
        Calculate();
    }

    private void BuildUi()
    {
        var title = new Label
        {
            Text = "Декоратор добавляет экспресс-доставку к курьеру, почте или самовывозу без изменения их классов.",
            Location = new Point(12, 12),
            Size = new Size(830, 24)
        };

        var paramsGroup = new GroupBox
        {
            Text = "Параметры заказа",
            Location = new Point(12, 45),
            Size = new Size(400, 190)
        };

        var deliveryLabel = new Label { Text = "Базовая доставка:", Location = new Point(12, 30), AutoSize = true };
        _deliveryBox.Location = new Point(150, 26);
        _deliveryBox.Size = new Size(235, 27);
        _deliveryBox.Items.AddRange(new object[] { "Курьерская", "Почтовая", "Самовывоз" });
        _deliveryBox.SelectedIndex = 0;

        var totalLabel = new Label { Text = "Сумма заказа, ₽:", Location = new Point(12, 70), AutoSize = true };
        _totalBox.Location = new Point(150, 66);
        _totalBox.Size = new Size(150, 27);

        _expressCheck.Location = new Point(12, 105);
        _expressCheck.Size = new Size(350, 28);

        var calculateButton = new Button
        {
            Text = "Рассчитать доставку",
            Location = new Point(12, 140),
            Size = new Size(300, 40)
        };
        calculateButton.Click += (_, _) => Calculate();

        paramsGroup.Controls.AddRange(new Control[]
        {
            deliveryLabel, _deliveryBox, totalLabel, _totalBox, _expressCheck, calculateButton
        });

        var resultGroup = new GroupBox
        {
            Text = "Результат",
            Location = new Point(12, 250),
            Size = new Size(836, 150)
        };

        _nameLabel.Location = new Point(14, 28);
        _costLabel.Location = new Point(14, 62);
        _statusLabel.Location = new Point(14, 96);
        _statusLabel.Size = new Size(800, 45);

        resultGroup.Controls.AddRange(new Control[] { _nameLabel, _costLabel, _statusLabel });

        Controls.AddRange(new Control[] { title, paramsGroup, resultGroup });
    }

    private void Calculate()
    {
        DeliverySystem delivery = _deliveryBox.SelectedIndex switch
        {
            0 => new CourierDelivery(),
            1 => new PostalDelivery(),
            _ => new PickupDelivery()
        };

        if (_expressCheck.Checked)
            delivery = new ExpressDeliveryDecorator(delivery);

        _nameLabel.Text = $"Доставка: {delivery.Name}";
        _costLabel.Text = $"Стоимость доставки: {delivery.GetCost(_totalBox.Value):N0} ₽";
        _statusLabel.Text = $"Статус: {delivery.GetStatus()}";
    }
}
