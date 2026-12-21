namespace ShEC.UMS.App.Models.Navigation;

public sealed record NavigationModule(
    ModuleKey Key,
    string Title,
    string Group,
    string Description,
    string ShortLabel,
    bool IsAvailable);
