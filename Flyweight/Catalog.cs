namespace Flyweight;

public class ProductInfo
{
    public string Sku { get; }
    public string Name { get; }
    public string Description { get; }
    public string ImageUrl { get; }
    public decimal Price { get; }

    public ProductInfo(string sku, string name, string description, string imageUrl, decimal price)
    {
        Sku = sku;
        Name = name;
        Description = description;
        ImageUrl = imageUrl;
        Price = price;
    }
}

public class ProductInfoFactory
{
    private readonly Dictionary<string, ProductInfo> _cache = new();

    private readonly Dictionary<string, (string Name, string Description, string Image, decimal Price)> _catalog = new()
    {
        ["SKU-1"] = ("Ноутбук", "15 дюймов, 16 ГБ ОЗУ", "/img/laptop.png", 75_000m),
        ["SKU-2"] = ("Мышь", "Беспроводная", "/img/mouse.png", 2_500m),
        ["SKU-3"] = ("Кабель HDMI", "2 метра", "/img/cable.png", 700m),
        ["SKU-4"] = ("Клавиатура", "Механическая", "/img/keyboard.png", 6_500m)
    };

    public int CreatedCount { get; private set; }
    public int CacheHits { get; private set; }
    public int UniqueCount => _cache.Count;

    public IReadOnlyList<(string Sku, string Name)> Catalog =>
        _catalog.Select(pair => (pair.Key, pair.Value.Name)).ToList();

    public ProductInfo Get(string sku)
    {
        if (_cache.TryGetValue(sku, out var cached))
        {
            CacheHits++;
            return cached;
        }

        if (!_catalog.TryGetValue(sku, out var data))
            throw new ArgumentException($"Товар {sku} не найден", nameof(sku));

        var info = new ProductInfo(sku, data.Name, data.Description, data.Image, data.Price);
        _cache[sku] = info;
        CreatedCount++;
        return info;
    }
}

public class OrderLine
{
    public ProductInfo Product { get; }
    public int Quantity { get; }

    public OrderLine(ProductInfo product, int quantity)
    {
        Product = product;
        Quantity = quantity;
    }

    public decimal Total => Product.Price * Quantity;

    public override string ToString() =>
        $"{Product.Sku} — {Product.Name} × {Quantity} = {Total:N0} ₽";
}
