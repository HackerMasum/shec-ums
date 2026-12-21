using Microsoft.Extensions.DependencyInjection;
using ShEC.UMS.App.Configuration;

namespace ShEC.UMS.App;

public partial class App : Application
{
    private readonly BrandingSettings _branding;
    private readonly IServiceProvider _services;

    public App(
        BrandingSettings branding,
        IServiceProvider services)
    {
        InitializeComponent();

        _branding = branding;
        _services = services;

        Resources["BrandPrimary"] =
            Color.FromArgb(_branding.PrimaryColor);

        Resources["BrandAccent"] =
            Color.FromArgb(_branding.AccentColor);
    }

    protected override Window CreateWindow(
        IActivationState? activationState)
    {
        var shell = _services.GetRequiredService<AppShell>();

        shell.Title = _branding.ProductName;

        return new Window(shell)
        {
            Title = _branding.ProductName
        };
    }
}
