namespace Bridge;

public interface ILogImplementation
{
    void Write(string level, string message);
    void Flush();
}

public class TextBoxLogImplementation : ILogImplementation
{
    private readonly Action<string> _sink;

    public TextBoxLogImplementation(Action<string> sink) => _sink = sink;

    public void Write(string level, string message) =>
        _sink($"{DateTime.Now:HH:mm:ss} [{level}] {message}");

    public void Flush()
    {
    }
}

public class FileLogImplementation : ILogImplementation
{
    private readonly List<string> _buffer = new();

    public string Path { get; }

    public FileLogImplementation(string path) => Path = path;

    public void Write(string level, string message) =>
        _buffer.Add($"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{level}] {message}");

    public void Flush()
    {
        if (_buffer.Count == 0)
            return;

        File.AppendAllLines(Path, _buffer);
        _buffer.Clear();
    }
}

public abstract class Logger
{
    protected readonly ILogImplementation Implementation;

    protected Logger(ILogImplementation implementation) => Implementation = implementation;

    public abstract void Info(string message);
    public abstract void Warn(string message);
    public abstract void Error(string message);

    public void Flush() => Implementation.Flush();
}

public class StoreLogger : Logger
{
    private readonly string _module;

    public StoreLogger(ILogImplementation implementation, string module) : base(implementation) =>
        _module = module;

    public override void Info(string message) => Implementation.Write("INFO", $"[{_module}] {message}");
    public override void Warn(string message) => Implementation.Write("WARN", $"[{_module}] {message}");
    public override void Error(string message) => Implementation.Write("ERROR", $"[{_module}] {message}");
}

public class OrderLogger : Logger
{
    private readonly int _orderId;

    public OrderLogger(ILogImplementation implementation, int orderId) : base(implementation) =>
        _orderId = orderId;

    public override void Info(string message) => Implementation.Write("INFO", $"Заказ #{_orderId}: {message}");
    public override void Warn(string message) => Implementation.Write("WARN", $"Заказ #{_orderId}: {message}");
    public override void Error(string message) => Implementation.Write("ERROR", $"Заказ #{_orderId}: {message}");
}
