using System.Net;
using System.Net.Mail;
using System.Windows.Input;
using ShEC.UMS.App.Configuration;
using ShEC.UMS.App.Models.Authentication;
using ShEC.UMS.App.Services.Api;
using ShEC.UMS.App.Services.Authentication;
using ShEC.UMS.App.Services.Storage;

namespace ShEC.UMS.App.ViewModels.Authentication;

public sealed class LoginViewModel : ViewModelBase
{
    private readonly IAuthenticationService _authentication;

    private string _email = string.Empty;
    private string _password = string.Empty;
    private bool _rememberMe;
    private bool _isPasswordVisible;
    private string _statusMessage = string.Empty;

    public LoginViewModel(
        IAuthenticationService authentication,
        BrandingSettings branding)
    {
        _authentication = authentication;
        Branding = branding;

        LoginCommand = new Command(
            async () => await LoginAsync(),
            () => !IsBusy);

        TogglePasswordCommand = new Command(
            () => IsPasswordVisible = !IsPasswordVisible,
            () => !IsBusy);
    }

    public BrandingSettings Branding { get; }

    public string InstitutionLogo => Branding.InstitutionLogo;

    public string ProductName => Branding.ProductName;

    public string InstitutionName => Branding.InstitutionName;

    public string ProductDescription => Branding.ProductDescription;

    public string Version => Branding.Version;

    public event EventHandler? LoginSucceeded;

    public ICommand LoginCommand { get; }

    public ICommand TogglePasswordCommand { get; }

    public string Email
    {
        get => _email;
        set
        {
            if (SetProperty(ref _email, value ?? string.Empty))
            {
                ClearError();
            }
        }
    }

    public string Password
    {
        get => _password;
        set
        {
            if (SetProperty(ref _password, value ?? string.Empty))
            {
                ClearError();
            }
        }
    }

    public bool RememberMe
    {
        get => _rememberMe;
        set => SetProperty(ref _rememberMe, value);
    }

    public bool IsPasswordVisible
    {
        get => _isPasswordVisible;
        set
        {
            if (SetProperty(ref _isPasswordVisible, value))
            {
                OnPropertyChanged(nameof(IsPasswordHidden));
                OnPropertyChanged(nameof(PasswordToggleText));
            }
        }
    }

    public bool IsPasswordHidden => !IsPasswordVisible;

    public string PasswordToggleText =>
        IsPasswordVisible ? "Hide" : "Show";

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    public string LoginButtonText =>
        IsBusy ? "Please wait..." : "Sign in";

    public AuthenticatedUser? CurrentUser =>
        _authentication.CurrentUser;

    public async Task LoginAsync()
    {
        if (IsBusy)
        {
            return;
        }

        ClearError();

        var email = Email.Trim();

        if (!ValidateCredentials(email))
        {
            return;
        }

        var password = Password;
        var rememberMe = RememberMe;

        Password = string.Empty;
        IsPasswordVisible = false;

        SetBusy(true);
        StatusMessage = "Signing in securely...";

        var succeeded = false;

        try
        {
            await _authentication.LoginAsync(
                email,
                password,
                rememberMe);

            succeeded = true;
        }
        catch (ApiException exception)
        {
            ErrorMessage = GetApiErrorMessage(exception);
        }
        catch (SessionStorageException)
        {
            ErrorMessage =
                "Unable to save your session securely. " +
                "Please try again.";
        }
        catch (Exception)
        {
            ErrorMessage =
                "Unable to sign in. Please try again.";
        }
        finally
        {
            password = string.Empty;
            StatusMessage = string.Empty;
            SetBusy(false);
        }

        if (succeeded)
        {
            OnPropertyChanged(nameof(CurrentUser));
            LoginSucceeded?.Invoke(this, EventArgs.Empty);
        }
    }

    public async Task<bool> RestoreSessionAsync()
    {
        if (IsBusy)
        {
            return false;
        }

        ClearError();

        SetBusy(true);
        StatusMessage = "Checking your saved session...";

        try
        {
            var restored =
                await _authentication.RestoreSessionAsync();

            if (!restored)
            {
                return false;
            }

            OnPropertyChanged(nameof(CurrentUser));

            return true;
        }
        catch (SessionExpiredException)
        {
            ErrorMessage =
                "Your saved session has expired. " +
                "Please sign in again.";

            return false;
        }
        catch (ApiException exception)
        {
            ErrorMessage = GetApiErrorMessage(exception);
            return false;
        }
        catch (SessionStorageException)
        {
            ErrorMessage =
                "Unable to restore your saved session.";

            return false;
        }
        catch (Exception)
        {
            ErrorMessage =
                "Unable to check your saved session.";

            return false;
        }
        finally
        {
            StatusMessage = string.Empty;
            SetBusy(false);
        }
    }

    private bool ValidateCredentials(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            ErrorMessage = "Enter your email address.";
            return false;
        }

        if (email.Length > 256 ||
            !MailAddress.TryCreate(email, out var address) ||
            !string.Equals(
                address.Address,
                email,
                StringComparison.OrdinalIgnoreCase))
        {
            ErrorMessage = "Enter a valid email address.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Enter your password.";
            return false;
        }

        if (Password.Length > 1024)
        {
            ErrorMessage = "The supplied password is invalid.";
            return false;
        }

        return true;
    }

    private void SetBusy(bool value)
    {
        IsBusy = value;

        OnPropertyChanged(nameof(LoginButtonText));

        ((Command)LoginCommand).ChangeCanExecute();

        ((Command)TogglePasswordCommand).ChangeCanExecute();
    }

    private void ClearError()
    {
        ErrorMessage = null;
    }

    private static string GetApiErrorMessage(ApiException exception)
    {
        return exception.StatusCode switch
        {
            HttpStatusCode.Unauthorized =>
                "Incorrect email or password.",

            HttpStatusCode.Forbidden =>
                "Your account is not authorized to sign in.",

            HttpStatusCode.TooManyRequests =>
                "Too many attempts. Please wait and try again.",

            HttpStatusCode.BadRequest =>
                "Check your email and password and try again.",

            null =>
                "Unable to connect to the server. " +
                "Check your connection and try again.",

            _ =>
                "The server could not complete your request. " +
                "Please try again."
        };
    }
}