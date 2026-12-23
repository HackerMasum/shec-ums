using Microsoft.Extensions.DependencyInjection;
using UniCore.App.Configuration;
using UniCore.App.Services.Authentication;
using UniCore.App.Views.Authentication;

namespace UniCore.App;

public partial class App : Application
{
    private readonly BrandingSettings _branding;
    private readonly IServiceProvider _services;
    private readonly IAuthenticationService _authentication;

    public App(
        BrandingSettings branding,
        IServiceProvider services,
        IAuthenticationService authentication)
    {
        InitializeComponent();

        _branding = branding;
        _services = services;
        _authentication = authentication;

        Resources["BrandPrimary"] =
            Color.FromArgb(_branding.PrimaryColor);

        Resources["BrandAccent"] =
            Color.FromArgb(_branding.AccentColor);
    }

    protected override Window CreateWindow(
        IActivationState? activationState)
    {
        var loginPage =
            _services.GetRequiredService<LoginPage>();

        loginPage.RestoreSavedSessionOnAppearing = true;

        var window = new Window(loginPage)
        {
            Title = _branding.ProductName
        };

#if WINDOWS
        window.Width = 1000;
        window.Height = 650;
        window.MinimumWidth = 420;
        window.MinimumHeight = 520;

        window.Created += (_, _) =>
        {
            window.Dispatcher.Dispatch(() =>
                Platforms.Windows.WindowPlacement
                    .CenterOnDisplay(window));
        };
#endif

        AttachLoginNavigation(window, loginPage);
        AttachSessionNavigation(window);

        return window;
    }

    private void AttachLoginNavigation(
        Window window,
        LoginPage loginPage)
    {
        loginPage.AuthenticationSucceeded += OnAuthenticated;

        void OnAuthenticated(object? sender, EventArgs args)
        {
            window.Dispatcher.Dispatch(() =>
            {
                if (!ReferenceEquals(window.Page, loginPage) ||
                    !_authentication.IsAuthenticated)
                {
                    return;
                }

                var shell =
                    _services.GetRequiredService<AppShell>();

                shell.Title = _branding.ProductName;

                AttachLogoutNavigation(window, shell);

                loginPage.AuthenticationSucceeded -= OnAuthenticated;

                window.Page = shell;
#if WINDOWS
                UniCore.App.Platforms.Windows.WindowPlacement.CenterOnDisplay(window, window.Page is AppShell);
#endif
            });
        }
    }

    private void AttachLogoutNavigation(
        Window window,
        AppShell shell)
    {
        shell.LogoutCompleted += OnLoggedOut;

        void OnLoggedOut(object? sender, EventArgs args)
        {
            window.Dispatcher.Dispatch(() =>
            {
                if (!ReferenceEquals(window.Page, shell))
                {
                    return;
                }

                if (_authentication.CurrentUser is not null)
                {
                    return;
                }

                var loginPage =
                    _services.GetRequiredService<LoginPage>();

                AttachLoginNavigation(window, loginPage);

                shell.LogoutCompleted -= OnLoggedOut;

                window.Page = loginPage;
#if WINDOWS
                UniCore.App.Platforms.Windows.WindowPlacement.CenterOnDisplay(window, window.Page is AppShell);
#endif
            });
        }
    }

    private void AttachSessionNavigation(Window window)
    {
        _authentication.AuthenticationStateChanged += OnSessionChanged;
        window.Destroying += OnWindowDestroying;

        void OnSessionChanged(object? sender, EventArgs args)
        {
            window.Dispatcher.Dispatch(() =>
            {
                if (window.Page is not AppShell shell ||
                    shell.IsSigningOut ||
                    _authentication.CurrentUser is not null)
                {
                    return;
                }

                var loginPage =
                    _services.GetRequiredService<LoginPage>();

                AttachLoginNavigation(window, loginPage);

                window.Page = loginPage;
#if WINDOWS
                UniCore.App.Platforms.Windows.WindowPlacement.CenterOnDisplay(window, window.Page is AppShell);
#endif
            });
        }

        void OnWindowDestroying(object? sender, EventArgs args)
        {
            _authentication.AuthenticationStateChanged -= OnSessionChanged;
            window.Destroying -= OnWindowDestroying;
        }
    }
}