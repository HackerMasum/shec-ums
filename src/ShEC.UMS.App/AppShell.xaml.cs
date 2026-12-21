using ShEC.UMS.App.Services.Authentication;

namespace ShEC.UMS.App;

public partial class AppShell : Shell
{
    private readonly IAuthenticationService _authentication;
    private bool _isSigningOut;

    public bool IsSigningOut => _isSigningOut;

    public event EventHandler? LogoutCompleted;

    public AppShell(IAuthenticationService authentication)
    {
        InitializeComponent();

        _authentication = authentication;
    }

    private async void OnLogoutClicked(
        object? sender,
        EventArgs args)
    {
        if (_isSigningOut)
        {
            return;
        }

        _isSigningOut = true;
        LogoutToolbarItem.IsEnabled = false;

        var signedOut = false;

        try
        {
            var confirmed = await DisplayAlertAsync(
                "Sign out",
                "Are you sure you want to sign out of ShEC UMS?",
                "Sign out",
                "Cancel");

            if (!confirmed)
            {
                return;
            }

            try
            {
                await _authentication.LogoutAsync();

                signedOut = true;
            }
            catch (Exception)
            {
                signedOut = _authentication.CurrentUser is null;

                await DisplayAlertAsync(
                    "Sign-out warning",
                    signedOut
                        ? "You have been signed out locally, but complete session cleanup could not be confirmed. Do not restart the application on a shared device until the issue is resolved. Contact your administrator."
                        : "Unable to sign out. Please try again.",
                    "OK");
            }
        }
        finally
        {
            _isSigningOut = false;
            LogoutToolbarItem.IsEnabled = true;

            if (signedOut)
            {
                LogoutCompleted?.Invoke(
                    this,
                    EventArgs.Empty);
            }
        }
    }
}