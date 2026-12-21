namespace ShEC.UMS.App.Configuration;

public sealed record BrandingSettings
{
    public string InstitutionLogo { get; init; } = "institution_logo.png";

    public string ProductName { get; init; } = "ShEC UMS";

    public string InstitutionName { get; init; } =
        "Shyamoli Engineering College";

    public string ProductDescription { get; init; } =
        "University Management System";

    public string PrimaryColor { get; init; } = "#1E3A5F";

    public string AccentColor { get; init; } = "#2563EB";

    public string Version { get; init; } = "0.1.0-alpha";
}
