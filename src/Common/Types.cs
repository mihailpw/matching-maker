namespace Common;

public static class Types
{
    public static readonly AlreadyExists AlreadyExists = new();
    public static readonly NotExists NotExists = new();
    public static readonly NotReady NotReady = new();
    public static readonly Ok Ok = new();
}

public record AlreadyExists
{
    internal AlreadyExists() { }
}

public record NotExists
{
    internal NotExists() { }
}

public record NotReady
{
    internal NotReady() { }
}

public record Ok
{
    internal Ok() { }
}
