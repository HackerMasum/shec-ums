using UniCore.App.Services.Dashboard;
using UniCore.App.ViewModels.Dashboard;
using UniCore.App.Views.Dashboard;

using System.ComponentModel;
using UniCore.App.Models.Navigation;
using UniCore.App.ViewModels.Shell;

namespace UniCore.App.Views.Workspace;

public partial class WorkspacePage : ContentPage
{
    private readonly AppShellViewModel _viewModel;
    private readonly UniCore.App.Views.Students.StudentsView _studentsView; private readonly DashboardViewModel _dashboardViewModel;
    private readonly DashboardView _dashboardView;
    private readonly UniCore.App.Views.Academic.AcademicView _academicView;
    private readonly UniCore.App.Views.Teachers.TeachersView _teachersView;

    private readonly Dictionary<ModuleKey, Button> _navigationButtons =
        new();

    private bool? _compactLayout;
    private bool _isSubscribed;

    public event EventHandler? SignOutRequested;

    public WorkspacePage(
        AppShellViewModel viewModel,
        IDashboardApi dashboardApi, UniCore.App.Services.Students.IStudentApi studentApi, UniCore.App.Services.Students.IStudentPhotoApi photoApi, UniCore.App.Services.Academic.AcademicApi academicApi, UniCore.App.Services.Teachers.TeacherApi teacherApi)
    {
        InitializeComponent(); _studentsView = new UniCore.App.Views.Students.StudentsView(studentApi, photoApi);
        _academicView = new UniCore.App.Views.Academic.AcademicView(academicApi);
        _teachersView = new UniCore.App.Views.Teachers.TeachersView(teacherApi, academicApi);

        _viewModel = viewModel;
        BindingContext = viewModel;

        var isSuperAdmin =
            viewModel.User.Roles.Contains("SuperAdmin");

        var isAdministrator =
            isSuperAdmin ||
            viewModel.User.Roles.Contains("Admin");

        _dashboardViewModel = new DashboardViewModel(
            dashboardApi,
            viewModel.DisplayName,
            isAdministrator,
            isSuperAdmin);

        _dashboardView = new DashboardView(_dashboardViewModel);

        SizeChanged += OnWorkspaceSizeChanged;

        UpdateSidebar();
        RenderModule();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (!_isSubscribed)
        {
            _viewModel.PropertyChanged += OnViewModelPropertyChanged;
            _isSubscribed = true;
        }

        UpdateSidebar();
        RenderModule();
    }

    protected override void OnDisappearing()
    {
        if (_isSubscribed)
        {
            _viewModel.PropertyChanged -= OnViewModelPropertyChanged;
            _isSubscribed = false;
        }

        base.OnDisappearing();
    }

    public void SetSignOutEnabled(bool enabled)
    {
        SignOutButton.IsEnabled = enabled;
    }

    private static string GetNavigationIcon(ModuleKey key)
    {
        return key switch
        {
            ModuleKey.Dashboard => "nav_dashboard.png",
            ModuleKey.Students => "nav_students.png",
            ModuleKey.Academic => "nav_academic.png",
            ModuleKey.Teachers => "nav_teachers.png",
            ModuleKey.Attendance => "nav_attendance.png",
            ModuleKey.Examinations => "nav_examinations.png",
            ModuleKey.Accounts => "nav_accounts.png",
            ModuleKey.Users => "nav_users.png",
            ModuleKey.Settings => "nav_settings.png",
            _ => "nav_dashboard.png"
        };
    }

    private void BuildNavigation()
    {
        NavigationPanel.Children.Clear();
        _navigationButtons.Clear();

        foreach (var group in _viewModel.Modules.GroupBy(
            module => module.Group))
        {
            if (_viewModel.IsSidebarExpanded)
            {
                var heading = new Label
                {
                    Text = group.Key.ToUpperInvariant(),
                    TextColor = Color.FromArgb("#94A3B8"),
                    FontSize = 10,
                    FontFamily = "OpenSansSemibold",
                    Margin = new Thickness(8, 4, 0, 1)
                };

                NavigationPanel.Children.Add(heading);
            }

            foreach (var module in group)
            {
                var button = new Button
                {
                    Text = _viewModel.IsSidebarExpanded
                        ? module.Title
                        : string.Empty,

                    ImageSource = GetNavigationIcon(module.Key),

                    ContentLayout = new Button.ButtonContentLayout(
                        Button.ButtonContentLayout.ImagePosition.Left,
                        _viewModel.IsSidebarExpanded ? 10 : 0),

                    FontSize = _viewModel.IsSidebarExpanded
                        ? 13
                        : 11,

                    FontFamily = "OpenSansSemibold",
                    CornerRadius = 7,
                    HeightRequest = 34,

                    Padding = _viewModel.IsSidebarExpanded
                        ? new Thickness(10, 0)
                        : new Thickness(0),

                    HorizontalOptions = LayoutOptions.Fill,

                    Command = _viewModel.SelectModuleCommand,
                    CommandParameter = module
                };

                SemanticProperties.SetDescription(
                    button,
                    module.IsAvailable
                        ? module.Title
                        : $"{module.Title}, not yet available");

#if WINDOWS
                button.HandlerChanged += (_, _) =>
                {
                    if (button.Handler?.PlatformView is
                        Microsoft.UI.Xaml.Controls.Button nativeButton)
                    {
                        nativeButton.HorizontalContentAlignment =
                            _viewModel.IsSidebarExpanded
                                ? Microsoft.UI.Xaml.HorizontalAlignment.Left
                                : Microsoft.UI.Xaml.HorizontalAlignment.Center;

                        nativeButton.MinHeight = 0;

                        nativeButton.VerticalContentAlignment =
                            Microsoft.UI.Xaml.VerticalAlignment.Center;
                    }
                };
#endif

                _navigationButtons.Add(module.Key, button);

                ToolTipProperties.SetText(button, module.Title);

                NavigationPanel.Children.Add(button);
            }
        }

        UpdateSelection();
    }

    private void UpdateSelection()
    {
        foreach (var entry in _navigationButtons)
        {
            var selected =
                entry.Key == _viewModel.SelectedModule.Key;

            entry.Value.BackgroundColor = Color.FromArgb(
                selected ? "#2563EB" : "#0F172A");

            entry.Value.TextColor = Color.FromArgb(
                selected ? "#FFFFFF" : "#CBD5E1");
        }
    }

    private void UpdateSidebar()
    {
        SidebarPanel.WidthRequest = _viewModel.SidebarWidth;

        WorkspaceGrid.ColumnDefinitions[0].Width =
            new GridLength(_viewModel.SidebarWidth);

        SignOutButton.Text =
            _viewModel.IsSidebarExpanded ? "Sign out" : string.Empty;

        BuildNavigation();
    }

    private void OnViewModelPropertyChanged(
        object? sender,
        PropertyChangedEventArgs args)
    {
        switch (args.PropertyName)
        {
            case nameof(AppShellViewModel.SelectedModule):

                UpdateSelection();
                RenderModule();

                break;

            case nameof(AppShellViewModel.IsSidebarExpanded):

                UpdateSidebar();

                break;
        }
    }

    private void RenderModule()
    {
        var module = _viewModel.SelectedModule; if (module.Key == ModuleKey.Students) { ModuleHost.Content = _studentsView; _ = _studentsView.RefreshAsync(); return; }

        if (module.Key == ModuleKey.Teachers)
        {
            ModuleHost.Content = _teachersView;
            _ = _teachersView.RefreshAsync();
            return;
        }

        if (module.Key == ModuleKey.Academic)
        {
            ModuleHost.Content = _academicView;
            _ = _academicView.RefreshAsync();
            return;
        }

        if (module.Key == ModuleKey.Dashboard)
        {
            ModuleHost.Content = _dashboardView;
            _ = _dashboardViewModel.RefreshAsync();
            return;
        }

        var heading = new Label
        {
            Text = module.Key == ModuleKey.Dashboard
                ? $"Welcome, {_viewModel.DisplayName}"
                : module.Title,

            FontFamily = "OpenSansSemibold",
            FontSize = 22
        };

        heading.SetAppThemeColor(
            Label.TextColorProperty,
            Color.FromArgb("#0F172A"),
            Color.FromArgb("#F8FAFC"));

        var description = new Label
        {
            Text = module.Key == ModuleKey.Dashboard
                ? "Your institutional workspace is ready. Live dashboard data will be connected in the next development stage."
                : "This module is not available in the current development build.",

            FontSize = 14,
            LineBreakMode = LineBreakMode.WordWrap
        };

        description.SetAppThemeColor(
            Label.TextColorProperty,
            Color.FromArgb("#64748B"),
            Color.FromArgb("#94A3B8"));

        var status = new Label
        {
            Text = module.Key == ModuleKey.Dashboard
                ? "Workspace initialized"
                : "Under development",

            FontFamily = "OpenSansSemibold",
            FontSize = 12
        };

        status.SetAppThemeColor(
            Label.TextColorProperty,
            Color.FromArgb("#92400E"),
            Color.FromArgb("#FCD34D"));

        var content = new VerticalStackLayout
        {
            Spacing = 16,
            Children =
            {
                heading,
                description,
                status
            }
        };

        var card = new Border
        {
            StrokeThickness = 1,
            StrokeShape =
                new Microsoft.Maui.Controls.Shapes.RoundRectangle
                {
                    CornerRadius = new CornerRadius(12)
                },

            Padding = new Thickness(24),
            VerticalOptions = LayoutOptions.Start,
            Content = content
        };

        card.SetAppThemeColor(
            VisualElement.BackgroundColorProperty,
            Color.FromArgb("#FFFFFF"),
            Color.FromArgb("#1E293B"));

        card.SetAppTheme<Brush>(
            Border.StrokeProperty,
            new SolidColorBrush(Color.FromArgb("#E2E8F0")),
            new SolidColorBrush(Color.FromArgb("#334155")));

        ModuleHost.Content = new ScrollView
        {
            Content = card
        };
    }

    private void OnWorkspaceSizeChanged(
        object? sender,
        EventArgs args)
    {
        if (Width <= 0)
        {
            return;
        }

        var compact = Width < 900;

        ProfileDetails.IsVisible = Width >= 760;

        if (_compactLayout != compact)
        {
            _compactLayout = compact;

            _viewModel.SetSidebarExpanded(!compact);
        }
    }

    private void OnSignOutClicked(
        object? sender,
        EventArgs args)
    {
        SignOutRequested?.Invoke(this, EventArgs.Empty);
    }
}
