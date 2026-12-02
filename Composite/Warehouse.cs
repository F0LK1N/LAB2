namespace Composite;

public interface IWarehouseItem
{
    string Name { get; }
    decimal GetPrice();
}

public class Product : IWarehouseItem
{
    public string Name { get; }
    public decimal Price { get; }

    public Product(string name, decimal price)
    {
        Name = name;
        Price = price;
    }

    public decimal GetPrice() => Price;
}

public class Box : IWarehouseItem
{
    private readonly List<IWarehouseItem> _items = new();

    public string Name { get; }
    public IReadOnlyList<IWarehouseItem> Items => _items;

    public Box(string name) => Name = name;

    public void Add(IWarehouseItem item) => _items.Add(item);

    public bool Remove(IWarehouseItem item) => _items.Remove(item);

    public decimal GetPrice() => _items.Sum(item => item.GetPrice());
}

public class Order : Box
{
    public Order(string name) : base(name)
    {
    }
}
