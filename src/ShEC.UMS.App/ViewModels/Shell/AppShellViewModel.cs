using System.Windows.Input;
using ShEC.UMS.App.Configuration;
using ShEC.UMS.App.Models.Authentication;
using ShEC.UMS.App.Models.Navigation;
using ShEC.UMS.App.Services.Authentication;
using ShEC.UMS.App.Services.Navigation;

namespace ShEC.UMS.App.ViewModels.Shell;

public sealed class AppShellViewModel : ViewModelBase
{
    private readonly IAuthenticationService _authentication;
    private readonly INavigationService _navigation;

    private NavigationModule _selectedModule;
    private bool _isSidebarExpanded = true;

    public AppShellViewModel(
        BrandingSettings branding,
        IAuthenticationService authentication,
        INavigationService navigation)
    {
        Branding = branding;
        _authentication = authentication;
        _navigation = navigation;

        var user = authentication.CurrentUser
            ?? throw new InvalidOperationException(
                "An authenticated session is required.");

        User = user;

        Modules = navigation.GetModules(user);

        _selectedModule = Modules.First(
            module => module.Key == ModuleKey.Dashboard);

        SelectModuleCommand =
            new Command<NavigationModule>(SelectModule);

        ToggleSidebarCommand =
            new Command(ToggleSidebar);
    }

    public BrandingSettings Branding { get; }

    public AuthenticatedUser User { get; }

    public IReadOnlyList<NavigationModule> Modules { get; }

    public string ProductName => Branding.ProductName;

    public string InstitutionName => Branding.InstitutionName;

    public string InstitutionLogo => Branding.InstitutionLogo;

    public string ProductVersion => Branding.Version;

    public string DisplayName => User.DisplayName;

    public string Email => User.Email;

    public string RoleDisplay =>
        User.Roles.Count == 0
            ? "User"
            : string.Join(", ", User.Roles);

    public string UserInitials
    {
        get
        {
            var parts = DisplayName.Split(
                ' ',
                StringSplitOptions.RemoveEmptyEntries |
                StringSplitOptions.TrimEntries);

            if (parts.Length == 0)
            {
                return "U";
            }

            return string.Concat(
                parts.Take(2)
                    .Select(part =>
                        char.ToUpperInvariant(part[0])));
        }
    }

    public NavigationModule SelectedModule
    {
        get => _selectedModule;

        private set
        {
            if (!SetProperty(ref _selectedModule, value))
            {
                return;
            }

            OnPropertyChanged(nameof(PageTitle));
            OnPropertyChanged(nameof(PageDescription));
            OnPropertyChanged(nameof(Breadcrumb));
            OnPropertyChanged(nameof(IsModuleAvailable));
            OnPropertyChanged(nameof(IsModuleUnavailable));
        }
    }

    public string PageTitle => SelectedModule.Title;

    public string PageDescription =>
        SelectedModule.Description;

    public string Breadcrumb =>
        $"{SelectedModule.Group} / {SelectedModule.Title}";

    public bool IsModuleAvailable =>
        SelectedModule.IsAvailable;

    public bool IsModuleUnavailable =>
        !IsModuleAvailable;

    public bool IsSidebarExpanded
    {
        get => _isSidebarExpanded;

        private set
        {
            if (!SetProperty(ref _isSidebarExpanded, value))
            {
                return;
            }

            OnPropertyChanged(nameof(IsSidebarCollapsed));
            OnPropertyChanged(nameof(SidebarWidth));
            OnPropertyChanged(nameof(SidebarToggleText));
        }
    }

    public bool IsSidebarCollapsed =>
        !IsSidebarExpanded;

    public double SidebarWidth =>
        IsSidebarExpanded ? 248 : 72;

    public string SidebarToggleText =>
        IsSidebarExpanded
            ? "Collapse menu"
            : "Expand menu";

    public ICommand SelectModuleCommand { get; }

    public ICommand ToggleSidebarCommand { get; }

    public void SetSidebarExpanded(bool expanded)
    {
        IsSidebarExpanded = expanded;
    }

    private void ToggleSidebar()
    {
        IsSidebarExpanded = !IsSidebarExpanded;
    }

    private void SelectModule(NavigationModule? module)
    {
        if (module is null)
        {
            return;
        }

        var currentUser = _authentication.CurrentUser;

        if (currentUser is null ||
            currentUser.Id != User.Id)
        {
            ErrorMessage =
                "Your session is no longer available.";

            return;
        }

        if (!_navigation.CanAccess(currentUser, module.Key))
        {
            ErrorMessage =
                "You do not have access to this module.";

            return;
        }

        var registeredModule = Modules.FirstOrDefault(
            item => item.Key == module.Key);

        if (registeredModule is null)
        {
            ErrorMessage =
                "The requested module is not registered.";

            return;
        }

        ErrorMessage = null;

        SelectedModule = registeredModule;
    }
}
