using ShEC.UMS.App.ViewModels.Shell;
using ShEC.UMS.App.Services.Navigation;
using ShEC.UMS.App.Views.Authentication;
using ShEC.UMS.App.ViewModels.Authentication;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ShEC.UMS.App.Configuration;
using ShEC.UMS.App.Services.Api;
using ShEC.UMS.App.Services.Authentication;
using ShEC.UMS.App.Services.Storage;
using Microsoft.Maui.Storage;

namespace ShEC.UMS.App;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont(
                    "OpenSans-Regular.ttf",
                    "OpenSansRegular");

                fonts.AddFont(
                    "OpenSans-Semibold.ttf",
                    "OpenSansSemibold");
            });

        builder.Services.AddSingleton(new BrandingSettings());
        builder.Services.AddSingleton(new AppSettings());

        builder.Services.AddSingleton<HttpClient>(services =>
        {
            var settings =
                services.GetRequiredService<AppSettings>();

            var address = settings.ApiBaseAddress;

            if (address.Scheme != Uri.UriSchemeHttps &&
                !(address.Scheme == Uri.UriSchemeHttp &&
                  address.IsLoopback))
            {
                throw new InvalidOperationException(
                    "HTTPS is required for non-local API connections.");
            }

            var handler = new HttpClientHandler
            {
                AllowAutoRedirect = false,
                UseCookies = false
            };

            return new HttpClient(handler)
            {
                BaseAddress = address,
                Timeout = settings.RequestTimeout
            };
        });

        builder.Services.AddSingleton<IApiClient, ApiClient>();
        builder.Services.AddSingleton<IAuthenticationApi, AuthenticationApi>();

        builder.Services.AddSingleton<ISecureStorage>(
            _ => SecureStorage.Default);

        builder.Services.AddSingleton<ISessionStorage, SecureSessionStorage>();

        builder.Services.AddSingleton<SessionState>();
        builder.Services.AddSingleton<IAuthenticationService, AuthenticationService>();
        builder.Services.AddSingleton<IAuthenticatedApiClient, AuthenticatedApiClient>();

        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<AppShellViewModel>();
        builder.Services.AddTransient<AppShell>();
        builder.Services.AddSingleton<INavigationService, NavigationService>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
