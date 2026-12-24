using UniCore.App.Services.Students;
using UniCore.App.Services.Dashboard;
using UniCore.App.ViewModels.Shell;
using UniCore.App.Services.Navigation;
using UniCore.App.Views.Authentication;
using UniCore.App.ViewModels.Authentication;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using UniCore.App.Configuration;
using UniCore.App.Services.Api;
using UniCore.App.Services.Authentication;
using UniCore.App.Services.Storage;
using Microsoft.Maui.Storage;

namespace UniCore.App;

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
        builder.Services.AddSingleton<IDashboardApi, DashboardApi>();
        builder.Services.AddSingleton<IStudentApi, StudentApi>();
        builder.Services.AddSingleton<IStudentPhotoApi, StudentPhotoApi>();
        builder.Services.AddSingleton<UniCore.App.Services.Academic.AcademicApi>();
        builder.Services.AddSingleton<UniCore.App.Services.Teachers.TeacherApi>();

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
