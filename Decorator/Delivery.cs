namespace Decorator;

public abstract class DeliverySystem
{
    public abstract string Name { get; }
    public abstract decimal GetCost(decimal orderTotal);
    public abstract string GetStatus();
}

public class CourierDelivery : DeliverySystem
{
    public override string Name => "Курьерская доставка";

    public override decimal GetCost(decimal orderTotal) => orderTotal >= 5_000m ? 0m : 300m;

    public override string GetStatus() => "Курьер назначен, доставка 1–3 дня.";
}

public class PostalDelivery : DeliverySystem
{
    public override string Name => "Почтовая доставка";

    public override decimal GetCost(decimal orderTotal) => 150m;

    public override string GetStatus() => "Посылка передана в почтовое отделение, доставка 5–10 дней.";
}

public class PickupDelivery : DeliverySystem
{
    public override string Name => "Самовывоз";

    public override decimal GetCost(decimal orderTotal) => 0m;

    public override string GetStatus() => "Заказ ожидает получения в пункте выдачи.";
}

public class ExpressDeliverySystem
{
    public decimal CalculateExpressCost(decimal baseCost) => baseCost + 700m;

    public string TrackStatus() =>
        "Экспресс: курьер забрал заказ, доставка 1–2 дня (ответ заглушки API).";
}

public class ExpressDeliveryDecorator : DeliverySystem
{
    private readonly DeliverySystem _inner;
    private readonly ExpressDeliverySystem _express = new();

    public ExpressDeliveryDecorator(DeliverySystem inner) => _inner = inner;

    public override string Name => $"Экспресс + {_inner.Name}";

    public override decimal GetCost(decimal orderTotal) =>
        _express.CalculateExpressCost(_inner.GetCost(orderTotal));

    public override string GetStatus() => _express.TrackStatus();
}
