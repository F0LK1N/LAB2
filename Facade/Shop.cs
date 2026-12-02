using System.Text;

namespace Facade;

public class User
{
    public int Id { get; init; }
    public string Name { get; init; } = "";
    public string Email { get; init; } = "";
}

public class Order
{
    public int Id { get; init; }
    public int UserId { get; init; }
    public decimal Total { get; init; }
    public string Status { get; init; } = "";
}

public class UsersDbContext
{
    private readonly Dictionary<int, User> _users = new()
    {
        [1] = new User { Id = 1, Name = "Иван", Email = "ivan@mail.ru" },
        [2] = new User { Id = 2, Name = "Мария", Email = "maria@mail.ru" },
        [3] = new User { Id = 3, Name = "Пётр", Email = "petr@mail.ru" }
    };

    public User? GetUser(int id) => _users.GetValueOrDefault(id);
}

public class OrdersDbContext
{
    private readonly List<Order> _orders = new()
    {
        new Order { Id = 10, UserId = 1, Total = 5_400m, Status = "Оплачен" },
        new Order { Id = 11, UserId = 1, Total = 1_200m, Status = "В доставке" },
        new Order { Id = 12, UserId = 2, Total = 8_900m, Status = "Новый" }
    };

    public List<Order> GetOrdersByUser(int userId) =>
        _orders.Where(order => order.UserId == userId).ToList();
}

public class ShopFacade
{
    private readonly UsersDbContext _users = new();
    private readonly OrdersDbContext _orders = new();

    public string GetUserSummary(int userId)
    {
        var user = _users.GetUser(userId);
        if (user is null)
            return $"Пользователь {userId} не найден.";

        var orders = _orders.GetOrdersByUser(userId);

        var text = new StringBuilder();
        text.AppendLine($"Пользователь: {user.Name} ({user.Email})");
        text.AppendLine($"Заказов: {orders.Count}, на сумму {orders.Sum(order => order.Total):N0} ₽");
        text.AppendLine();

        if (orders.Count == 0)
        {
            text.AppendLine("У пользователя пока нет заказов.");
        }
        else
        {
            foreach (var order in orders)
                text.AppendLine($"  Заказ #{order.Id}: {order.Total:N0} ₽ — {order.Status}");
        }

        return text.ToString();
    }
}
