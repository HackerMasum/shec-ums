namespace ShEC.UMS.App.Configuration;

public sealed record AppSettings
{
    public Uri ApiBaseAddress { get; init; } =
        new("http://127.0.0.1:5080/");

    public TimeSpan RequestTimeout { get; init; } =
        TimeSpan.FromSeconds(30);
}
