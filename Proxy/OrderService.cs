using System.Reflection;

namespace Proxy;

public interface IOrderService
{
    decimal GetTotal(int orderId);
    string GetStatus(int orderId);
    void Pay(int orderId);
}

public class OrderService : IOrderService
{
    private readonly Dictionary<int, decimal> _totals = new()
    {
        [1] = 5_400m,
        [2] = 8_900m
    };

    private readonly HashSet<int> _paid = new();

    public decimal GetTotal(int orderId) =>
        _totals.TryGetValue(orderId, out var total)
            ? total
            : throw new ArgumentException($"Заказ #{orderId} не найден");

    public string GetStatus(int orderId)
    {
        _ = GetTotal(orderId);
        return _paid.Contains(orderId) ? "Оплачен" : "Ожидает оплаты";
    }

    public void Pay(int orderId)
    {
        _ = GetTotal(orderId);
        _paid.Add(orderId);
    }
}

public class LoggingProxy<T> : DispatchProxy where T : class
{
    private T _target = default!;

    public Action<string>? Log { get; set; }

    public static T Wrap(T target, Action<string> log)
    {
        var proxy = Create<T, LoggingProxy<T>>();
        var handler = (LoggingProxy<T>)(object)proxy;
        handler._target = target;
        handler.Log = log;
        return proxy;
    }

    protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
    {
        if (targetMethod is null)
            return null;

        var arguments = string.Join(", ", args ?? Array.Empty<object?>());
        Log?.Invoke($"→ {targetMethod.Name}({arguments})");

        try
        {
            var result = targetMethod.Invoke(_target, args);

            if (targetMethod.ReturnType != typeof(void))
                Log?.Invoke($"← {targetMethod.Name} = {result}");

            return result;
        }
        catch (TargetInvocationException ex)
        {
            var message = ex.InnerException?.Message ?? ex.Message;
            Log?.Invoke($"✖ {targetMethod.Name}: {message}");
            throw ex.InnerException ?? ex;
        }
    }
}
