namespace Adapter;

public interface IRoad
{
    string Name { get; }
    string Surface { get; }
}

public class Road : IRoad
{
    public string Name { get; }
    public string Surface { get; }

    public Road(string name, string surface)
    {
        Name = name;
        Surface = surface;
    }
}

public abstract class Transport
{
    public abstract string Drive(IRoad road);
}

public class Car : Transport
{
    public override string Drive(IRoad road) =>
        $"Машина едет по дороге «{road.Name}» ({road.Surface}).";
}

public class Donkey
{
    public string Name { get; }

    public Donkey(string name) => Name = name;

    public string Eat() => $"{Name} кушает овёс.";
}

public class Saddle : Transport
{
    private readonly Donkey _donkey;

    public Saddle(Donkey donkey) => _donkey = donkey;

    public override string Drive(IRoad road) =>
        _donkey.Eat() + Environment.NewLine +
        $"Осёл {_donkey.Name} под седлом везёт седока по дороге «{road.Name}» ({road.Surface}).";
}
