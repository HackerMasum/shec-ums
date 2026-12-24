using UniCore.App.Services.Dashboard;
using UniCore.App.Services.Authentication;
using UniCore.App.ViewModels.Shell;
using UniCore.App.Views.Workspace;

namespace UniCore.App;

public partial class AppShell : Shell
{
    private readonly IAuthenticationService _authentication;
    private readonly WorkspacePage _workspace;

    private bool _isSigningOut;

    public bool IsSigningOut => _isSigningOut;

    public event EventHandler? LogoutCompleted;

    public AppShell(
        IAuthenticationService authentication,
        AppShellViewModel viewModel, IDashboardApi dashboardApi, UniCore.App.Services.Students.IStudentApi studentApi, UniCore.App.Services.Students.IStudentPhotoApi photoApi, UniCore.App.Services.Academic.AcademicApi academicApi, UniCore.App.Services.Teachers.TeacherApi teacherApi)
    {
        InitializeComponent();

        _authentication = authentication;

        _workspace = new WorkspacePage(viewModel, dashboardApi, studentApi, photoApi, academicApi, teacherApi);

        _workspace.SignOutRequested += OnLogoutClicked;

        WorkspaceContent.Content = _workspace;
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
        _workspace.SetSignOutEnabled(false);

        var signedOut = false;

        try
        {
            var confirmed = await DisplayAlertAsync(
                "Sign out",
                "Are you sure you want to sign out of UniCore?",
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

            _workspace.SetSignOutEnabled(true);

            if (signedOut)
            {
                LogoutCompleted?.Invoke(
                    this,
                    EventArgs.Empty);
            }
        }
    }
}
