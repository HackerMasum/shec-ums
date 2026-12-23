using UniCore.App.Services.Dashboard;

namespace UniCore.App.ViewModels.Dashboard;

public sealed class DashboardViewModel : ViewModelBase
{
    private readonly IDashboardApi _api;
    private readonly bool _canViewSummary;
    private readonly bool _canViewUsers;

    private string _students = "—";
    private string _departments = "—";
    private string _courses = "—";
    private string _users = "—";
    private string _apiStatus = "Not checked";
    private string _databaseStatus = "Not checked";
    private string _lastUpdated = "Not refreshed";

    public DashboardViewModel(
        IDashboardApi api,
        string displayName,
        bool canViewSummary,
        bool canViewUsers)
    {
        _api = api;
        _canViewSummary = canViewSummary;
        _canViewUsers = canViewUsers;

        WelcomeMessage = $"Welcome, {displayName}";

        RefreshCommand = new Command(
            async () => await RefreshAsync(),
            () => !IsBusy);
    }

    public string WelcomeMessage { get; }

    public bool CanViewUsers => _canViewUsers;

    public Command RefreshCommand { get; }

    public string Students
    {
        get => _students;
        private set => SetProperty(ref _students, value);
    }

    public string Departments
    {
        get => _departments;
        private set => SetProperty(ref _departments, value);
    }

    public string Courses
    {
        get => _courses;
        private set => SetProperty(ref _courses, value);
    }

    public string Users
    {
        get => _users;
        private set => SetProperty(ref _users, value);
    }

    public string ApiStatus
    {
        get => _apiStatus;
        private set => SetProperty(ref _apiStatus, value);
    }

    public string DatabaseStatus
    {
        get => _databaseStatus;
        private set => SetProperty(ref _databaseStatus, value);
    }

    public string LastUpdated
    {
        get => _lastUpdated;
        private set => SetProperty(ref _lastUpdated, value);
    }

    public string StatisticsNote => _canViewSummary
        ? "A dash indicates unavailable information."
        : "Institutional statistics require administrator access.";

    public async Task RefreshAsync()
    {
        if (IsBusy)
        {
            return;
        }

        IsBusy = true;
        ErrorMessage = null;
        RefreshCommand.ChangeCanExecute();

        Students = "—";
        Departments = "—";
        Courses = "—";
        Users = "—";

        ApiStatus = "Checking...";
        DatabaseStatus = "Checking...";
        LastUpdated = "Refreshing...";

        try
        {
            var apiTask = ReadHealthAsync(
                () => _api.GetApiHealthAsync());

            var databaseTask = ReadHealthAsync(
                () => _api.GetDatabaseHealthAsync());

            await Task.WhenAll(apiTask, databaseTask);

            ApiStatus = await apiTask;
            DatabaseStatus = await databaseTask;

            if (!_canViewSummary)
            {
                LastUpdated = "Health checks completed";
                return;
            }

            if (ApiStatus != "Healthy" ||
                DatabaseStatus != "Healthy")
            {
                ErrorMessage =
                    "The server or database is unavailable. Please refresh.";

                LastUpdated = "Refresh incomplete";
                return;
            }

            var summary = await _api.GetSummaryAsync();

            Students = summary.TotalStudents.ToString("N0");

            Departments =
                summary.TotalDepartments?.ToString("N0") ?? "—";

            Courses =
                summary.TotalCourses?.ToString("N0") ?? "—";

            Users = _canViewUsers
                ? summary.TotalUsers?.ToString("N0") ?? "—"
                : "—";

            LastUpdated =
                $"Updated {summary.GeneratedAtUtc.ToLocalTime():dd MMM yyyy, hh:mm tt}";
        }
        catch (Exception)
        {
            ErrorMessage =
                "Unable to load dashboard statistics. Please refresh.";

            LastUpdated = "Refresh incomplete";
        }
        finally
        {
            IsBusy = false;
            RefreshCommand.ChangeCanExecute();
        }
    }

    private static async Task<string> ReadHealthAsync(
        Func<Task<UniCore.App.Models.Dashboard.HealthResponse>> request)
    {
        try
        {
            var response = await request();

            return response.IsHealthy
                ? "Healthy"
                : "Unavailable";
        }
        catch (Exception)
        {
            return "Unavailable";
        }
    }
}
