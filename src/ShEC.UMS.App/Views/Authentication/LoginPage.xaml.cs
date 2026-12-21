using ShEC.UMS.App.ViewModels.Authentication;

namespace ShEC.UMS.App.Views.Authentication;

public partial class LoginPage : ContentPage
{
    private readonly LoginViewModel _viewModel;
    private bool? _compactLayout;
    private bool _sessionRestoreAttempted;

    public bool RestoreSavedSessionOnAppearing { get; set; }

    public event EventHandler? AuthenticationSucceeded;

    public LoginPage(LoginViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = viewModel;

        _viewModel.LoginSucceeded += OnLoginSucceeded;

        SizeChanged += OnPageSizeChanged;
    }

    private void OnPageSizeChanged(
        object? sender,
        EventArgs args)
    {
        if (Width <= 0)
        {
            return;
        }

        var compact = Width < 900;

        if (_compactLayout == compact)
        {
            return;
        }

        _compactLayout = compact;

        BrandPanel.IsVisible = !compact;
        CompactBrand.IsVisible = compact;

        RootGrid.ColumnDefinitions.Clear();

        if (compact)
        {
            RootGrid.ColumnDefinitions.Add(
                new ColumnDefinition
                {
                    Width = GridLength.Star
                });

            Grid.SetColumn(FormPanel, 0);
        }
        else
        {
            RootGrid.ColumnDefinitions.Add(
                new ColumnDefinition
                {
                    Width = new GridLength(
                        5,
                        GridUnitType.Star)
                });

            RootGrid.ColumnDefinitions.Add(
                new ColumnDefinition
                {
                    Width = new GridLength(
                        6,
                        GridUnitType.Star)
                });

            Grid.SetColumn(FormPanel, 1);
        }
    }

    private void OnEmailCompleted(
        object? sender,
        EventArgs args)
    {
        PasswordEntry.Focus();
    }

    private async void OnPasswordCompleted(
        object? sender,
        EventArgs args)
    {
        PasswordEntry.Unfocus();

        await _viewModel.LoginAsync();
    }

    private void OnLoginSucceeded(
        object? sender,
        EventArgs args)
    {
        AuthenticationSucceeded?.Invoke(
            this,
            EventArgs.Empty);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (!RestoreSavedSessionOnAppearing || _sessionRestoreAttempted)
        {
            return;
        }

        _sessionRestoreAttempted = true;

        var restored = await _viewModel.RestoreSessionAsync();

        if (restored)
        {
            AuthenticationSucceeded?.Invoke(
                this,
                EventArgs.Empty);
        }
    }
}