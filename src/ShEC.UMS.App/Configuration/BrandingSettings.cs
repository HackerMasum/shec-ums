namespace ShEC.UMS.App.Configuration;

public sealed record BrandingSettings
{
    public string InstitutionLogo { get; init; } = "unicore_symbol.png";

    public string ProductName { get; init; } = "UniCore";

    public string InstitutionName { get; init; } =
        "University Management System";

    public string ProductDescription { get; init; } =
        "Integrated Academic & Administrative Platform";

    public string PrimaryColor { get; init; } = "#1E3A5F";

    public string AccentColor { get; init; } = "#2563EB";

    public string Version { get; init; } = "0.1.0-alpha";
}
