using System.ComponentModel;
using ShEC.UMS.App.Models.Navigation;
using ShEC.UMS.App.ViewModels.Shell;

namespace ShEC.UMS.App.Views.Workspace;

public partial class WorkspacePage : ContentPage
{
    private readonly AppShellViewModel _viewModel;

    private readonly Dictionary<ModuleKey, Button> _navigationButtons =
        new();

    private bool? _compactLayout;
    private bool _isSubscribed;

    public event EventHandler? SignOutRequested;

    public WorkspacePage(AppShellViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = viewModel;

        SizeChanged += OnWorkspaceSizeChanged;

        BuildNavigation();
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
                    Margin = new Thickness(8, 12, 0, 4)
                };

                NavigationPanel.Children.Add(heading);
            }

            foreach (var module in group)
            {
                var button = new Button
                {
                    Text = _viewModel.IsSidebarExpanded
                        ? module.Title
                        : module.ShortLabel,

                    FontSize = _viewModel.IsSidebarExpanded
                        ? 13
                        : 11,

                    FontFamily = "OpenSansSemibold",
                    CornerRadius = 8,
                    HeightRequest = 44,

                    Padding = _viewModel.IsSidebarExpanded
                        ? new Thickness(10, 4)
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

                _navigationButtons.Add(module.Key, button);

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
        WorkspaceGrid.ColumnDefinitions[0].Width =
            new GridLength(_viewModel.SidebarWidth);

        SignOutButton.Text =
            _viewModel.IsSidebarExpanded ? "Sign out" : "Out";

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
        var module = _viewModel.SelectedModule;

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
