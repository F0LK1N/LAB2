namespace Proxy;

public class MainForm : Form
{
    private readonly IOrderService _service;
    private readonly TextBox _logBox = new()
    {
        Multiline = true,
        ReadOnly = true,
        ScrollBars = ScrollBars.Vertical,
        BackColor = Color.White,
        Font = new Font("Consolas", 10F)
    };

    public MainForm()
    {
        Text = "Лаба 2 — Proxy: прокси с логированием (DispatchProxy)";
        ClientSize = new Size(900, 600);
        Font = new Font("Segoe UI", 10F);
        StartPosition = FormStartPosition.CenterScreen;

        _service = LoggingProxy<IOrderService>.Wrap(new OrderService(), AppendLog);
        BuildUi();
        AppendLog("Прокси создан: LoggingProxy<IOrderService> → OrderService");
    }

    private void BuildUi()
    {
        var title = new Label
        {
            Text = "Прокси реализует тот же IOrderService, перехватывает вызовы и логирует их.",
            Location = new Point(12, 12),
            Size = new Size(870, 24)
        };

        var callGroup = new GroupBox
        {
            Text = "Вызовы через прокси",
            Location = new Point(12, 45),
            Size = new Size(420, 290)
        };

        var getTotal1 = new Button { Text = "GetTotal(1)", Location = new Point(14, 30), Size = new Size(185, 38) };
        getTotal1.Click += (_, _) => Call(() => AppendLog($"Итого по заказу 1: {_service.GetTotal(1):N0} ₽"));

        var getTotal2 = new Button { Text = "GetTotal(2)", Location = new Point(207, 30), Size = new Size(185, 38) };
        getTotal2.Click += (_, _) => Call(() => AppendLog($"Итого по заказу 2: {_service.GetTotal(2):N0} ₽"));

        var getTotalError = new Button
        {
            Text = "GetTotal(99) — заказ не существует",
            Location = new Point(14, 80),
            Size = new Size(378, 38)
        };
        getTotalError.Click += (_, _) => Call(() => AppendLog($"Итого: {_service.GetTotal(99):N0} ₽"));

        var pay = new Button { Text = "Pay(1)", Location = new Point(14, 130), Size = new Size(185, 38) };
        pay.Click += (_, _) => Call(() =>
        {
            _service.Pay(1);
            AppendLog("Pay(1) выполнен");
        });

        var status = new Button { Text = "GetStatus(1)", Location = new Point(207, 130), Size = new Size(185, 38) };
        status.Click += (_, _) => Call(() => AppendLog($"Статус заказа 1: {_service.GetStatus(1)}"));

        var clear = new Button { Text = "Очистить лог", Location = new Point(14, 180), Size = new Size(378, 38) };
        clear.Click += (_, _) => _logBox.Clear();

        callGroup.Controls.AddRange(new Control[]
        {
            getTotal1, getTotal2, getTotalError, pay, status, clear
        });

        _logBox.Location = new Point(450, 45);
        _logBox.Size = new Size(438, 525);
        _logBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;

        Controls.AddRange(new Control[] { title, callGroup, _logBox });
    }

    private void Call(Action action)
    {
        try
        {
            action();
        }
        catch (Exception ex)
        {
            AppendLog($"Исключение: {ex.Message}");
        }
    }

    private void AppendLog(string message)
    {
        _logBox.AppendText($"{DateTime.Now:HH:mm:ss} {message}{Environment.NewLine}");
    }
}
