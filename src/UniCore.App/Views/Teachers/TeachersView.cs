using System.Globalization;
using System.Net.Mail;
using System.Text.RegularExpressions;
using UniCore.App.Models.Academic;
using UniCore.App.Models.Teachers;
using UniCore.App.Services.Academic;
using UniCore.App.Services.Teachers;

namespace UniCore.App.Views.Teachers;

public sealed class TeachersView : ContentView
{
    private const int PageSize = 20;
    private static readonly string[] Statuses = ["Active", "On leave", "Inactive"];
    private static readonly string[] EmploymentTypes = ["Full-time", "Part-time", "Visiting", "Contract"];
    private static readonly string[] Genders = ["Male", "Female", "Other", "Prefer not to say"];
    private readonly TeacherApi _api;
    private readonly AcademicApi _academic;
    private List<TeacherResponse> _records = [];
    private List<AcademicResponse> _departments = [];
    private List<AcademicResponse> _courses = [];
    private string _query = "";
    private Guid? _departmentFilter;
    private int _statusFilter;
    private int _page;
    private bool _busy;
    private bool _detail;
    private VerticalStackLayout _rows = new();
    private Label _message = new();
    private Label _pagination = new();
    private Button _previous = new();
    private Button _next = new();

    public TeachersView(TeacherApi api, AcademicApi academic)
    {
        _api = api;
        _academic = academic;
        RenderDirectory();
    }

    public async Task RefreshAsync()
    {
        if (_busy || _detail) return;
        _busy = true;
        IsEnabled = false;
        Message("Loading teacher records…");
        try
        {
            var records = await _api.GetAllAsync();
            var departments = await _academic.GetAllAsync("departments");
            var courses = await _academic.GetAllAsync("courses");
            _records = records;
            _departments = departments;
            _courses = courses;
            RenderDirectory();
        }
        catch (Exception ex) { Message("Unable to refresh teachers. " + ex.Message, true); }
        finally { _busy = false; IsEnabled = true; }
    }

    private void RenderDirectory(string? notice = null)
    {
        _detail = false;
        var root = GridWithRows(GridLength.Auto, GridLength.Auto, GridLength.Star, GridLength.Auto);
        var top = new Grid { ColumnSpacing = 8 };
        top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
        top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var stats = new HorizontalStackLayout { Spacing = 6, VerticalOptions = LayoutOptions.Center };
        stats.Children.Add(Stat("Total", _records.Count));
        stats.Children.Add(Stat("Active", _records.Count(x => x.Data.Status == "Active")));
        stats.Children.Add(Stat("On leave", _records.Count(x => x.Data.Status == "On leave")));
        stats.Children.Add(Stat("Inactive", _records.Count(x => x.Data.Status == "Inactive")));
        top.Add(new ScrollView { Orientation = ScrollOrientation.Horizontal, Content = stats }, 0, 0);
        top.Add(CompactButton("Refresh", RefreshAsync), 1, 0);
        top.Add(CompactButton("+ Add teacher", () => { ShowEditor(null); return Task.CompletedTask; }, true), 2, 0);
        root.Add(top, 0, 0);

        var tools = new Grid { ColumnSpacing = 8 };
        tools.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
        tools.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        tools.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var search = new Entry { Text = _query, Placeholder = "Search ID, name, email or department…",
            HeightRequest = 40, MinimumHeightRequest = 0, FontSize = 13 };
        search.SetAppThemeColor(Entry.PlaceholderColorProperty, Color.FromArgb("#64748B"), Color.FromArgb("#94A3B8"));
        search.TextChanged += (_, e) => { _query = e.NewTextValue ?? ""; _page = 0; RenderRows(); };
        tools.Add(search, 0, 0);
        var depts = _departments.OrderBy(x => x.Data.Code).ToList();
        var deptLabels = new List<string> { "All departments" };
        deptLabels.AddRange(depts.Select(x => x.Data.Code + " · " + x.Data.Name));
        var deptIndex = _departmentFilter is Guid selected ? depts.FindIndex(x => x.Id == selected) + 1 : 0;
        if (deptIndex == 0) _departmentFilter = null;
        var deptFilter = new Picker { ItemsSource = deptLabels, SelectedIndex = deptIndex, WidthRequest = 175,
            HeightRequest = 40, MinimumHeightRequest = 0, FontSize = 12 };
        deptFilter.SelectedIndexChanged += (_, _) =>
        {
            _departmentFilter = deptFilter.SelectedIndex > 0 ? depts[deptFilter.SelectedIndex - 1].Id : null;
            _page = 0; RenderRows();
        };
        tools.Add(deptFilter, 1, 0);
        var statusFilter = new Picker { ItemsSource = new List<string> { "All statuses", "Active", "On leave", "Inactive" },
            SelectedIndex = _statusFilter, WidthRequest = 125, HeightRequest = 40, MinimumHeightRequest = 0, FontSize = 12 };
        statusFilter.SelectedIndexChanged += (_, _) => { _statusFilter = Math.Max(0, statusFilter.SelectedIndex); _page = 0; RenderRows(); };
        tools.Add(statusFilter, 2, 0);
        root.Add(Card(tools, 6), 0, 1);

        var table = GridWithRows(GridLength.Auto, GridLength.Star);
        table.RowSpacing = 0;
        var header = RowGrid();
        header.MinimumHeightRequest = 32;
        SetHeader(header);
        var headings = new[] { "Employee ID", "Teacher / designation", "Department", "Status", "Actions" };
        for (var i = 0; i < headings.Length; i++) header.Add(Text(headings[i], 11, true, true), i, 0);
        table.Add(header, 0, 0);
        _rows = new VerticalStackLayout { Spacing = 0 };
        table.Add(new ScrollView { Content = _rows }, 0, 1);
        root.Add(Card(table, 0), 0, 2);

        var footer = GridWithRows(GridLength.Auto, GridLength.Auto);
        footer.RowSpacing = 3;
        footer.ColumnSpacing = 8;
        footer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
        footer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        footer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        _pagination = Text("", 12, muted: true);
        footer.Add(_pagination, 0, 0);
        _previous = CompactButton("Previous", () => { _page--; RenderRows(); return Task.CompletedTask; });
        _next = CompactButton("Next", () => { _page++; RenderRows(); return Task.CompletedTask; });
        footer.Add(_previous, 1, 0);
        footer.Add(_next, 2, 0);
        _message = Text("", 12);
        _message.IsVisible = false;
        Grid.SetColumnSpan(_message, 3);
        footer.Add(_message, 0, 1);
        root.Add(footer, 0, 3);
        Content = root;
        RenderRows();
        if (notice is not null) Message(notice);
    }

    private void RenderRows()
    {
        var query = _query.Trim();
        var filtered = _records.Where(x =>
            (!_departmentFilter.HasValue || x.Data.DepartmentId == _departmentFilter) &&
            (_statusFilter == 0 || x.Data.Status == Statuses[_statusFilter - 1]) &&
            (query.Length == 0 || x.Data.FullName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                x.Data.EmployeeNumber.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                (x.Data.Email?.Contains(query, StringComparison.OrdinalIgnoreCase) ?? false) ||
                x.DepartmentName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                x.DepartmentCode.Contains(query, StringComparison.OrdinalIgnoreCase)))
            .OrderBy(x => x.Data.EmployeeNumber).ToList();
        _page = Math.Clamp(_page, 0, Math.Max(0, (filtered.Count - 1) / PageSize));
        _rows.Children.Clear();
        foreach (var item in filtered.Skip(_page * PageSize).Take(PageSize))
        {
            var row = RowGrid();
            row.Add(Line(item.Data.EmployeeNumber, 12, true), 0, 0);
            var name = new VerticalStackLayout { Spacing = 1, VerticalOptions = LayoutOptions.Center };
            name.Children.Add(Line(item.Data.FullName, 13, true));
            name.Children.Add(Line(item.Data.Designation + " · " + item.Data.EmploymentType, 11, muted: true));
            row.Add(name, 1, 0);
            var department = new VerticalStackLayout { Spacing = 1, VerticalOptions = LayoutOptions.Center };
            department.Children.Add(Line(item.DepartmentCode, 12, true));
            department.Children.Add(Line($"{item.AssignedCourseCount} course(s)", 11, muted: true));
            row.Add(department, 2, 0);
            row.Add(StatusBadge(item.Data.Status), 3, 0);
            var actions = new HorizontalStackLayout { Spacing = 4, VerticalOptions = LayoutOptions.Center };
            actions.Children.Add(CompactButton("Edit", () => { ShowEditor(item); return Task.CompletedTask; }));
            actions.Children.Add(CompactButton("Courses", () => OpenAssignmentsAsync(item)));
            row.Add(actions, 4, 0);
            _rows.Children.Add(row);
            _rows.Children.Add(Divider());
        }
        if (filtered.Count == 0)
        {
            var empty = Text(_records.Count == 0 ? "No teachers yet. Add your first teacher." : "No teachers match the current filters.", 14, muted: true);
            empty.Margin = new Thickness(16, 20);
            empty.HorizontalTextAlignment = TextAlignment.Center;
            _rows.Children.Add(empty);
        }
        _pagination.Text = filtered.Count == 0 ? "0 teachers" :
            $"Showing {_page * PageSize + 1}–{Math.Min((_page + 1) * PageSize, filtered.Count)} of {filtered.Count:N0}";
        _previous.IsEnabled = _page > 0;
        _next.IsEnabled = (_page + 1) * PageSize < filtered.Count;
    }

    private void ShowEditor(TeacherResponse? item)
    {
        var data = item?.Data;
        var departments = _departments.Where(x => x.Data.IsActive || x.Id == data?.DepartmentId).OrderBy(x => x.Data.Code).ToList();
        if (departments.Count == 0) { Message("Create an active academic department first.", true); return; }
        _detail = true;
        var root = GridWithRows(GridLength.Auto, GridLength.Star, GridLength.Auto);
        root.Add(Text(item is null ? "Register teacher" : "Edit teacher", 21, true), 0, 0);
        var fields = new VerticalStackLayout { Spacing = 12 };
        fields.Children.Add(Text("Identity and contact", 17, true));
        var id = Input(data?.EmployeeNumber, "e.g. UC-T-001", 30);
        var name = Input(data?.FullName, "Full name", 120);
        var gender = NewPicker(Genders, data?.Gender, "Select gender");
        var email = Input(data?.Email, "name@example.com", 160);
        email.Keyboard = Keyboard.Email;
        var phone = Input(data?.Phone, "017… or +880…", 20);
        phone.Keyboard = Keyboard.Telephone;
        var address = new Editor { Text = data?.Address ?? "", Placeholder = "Mailing address (optional)", MaxLength = 400, HeightRequest = 65 };
        fields.Children.Add(Pair(Field("Employee ID *", id), Field("Full name *", name)));
        fields.Children.Add(Pair(Field("Gender", gender), Field("Email", email)));
        fields.Children.Add(Pair(Field("Phone", phone), Field("Address", address)));

        fields.Children.Add(Text("Academic and employment details", 17, true));
        var dept = new Picker { Title = "Select department", ItemsSource = departments.Select(x => x.Data.Code + " · " + x.Data.Name).ToList(),
            SelectedIndex = data is null ? -1 : departments.FindIndex(x => x.Id == data.DepartmentId) };
        var designation = Input(data?.Designation, "e.g. Lecturer", 80);
        var employment = NewPicker(EmploymentTypes, data?.EmploymentType ?? "Full-time", "Select employment type");
        var status = NewPicker(Statuses, data?.Status ?? "Active", "Select status");
        var joining = new DatePicker { MinimumDate = new DateTime(1950, 1, 1), MaximumDate = DateTime.Today,
            Date = data?.JoiningDate.ToDateTime(TimeOnly.MinValue) ?? DateTime.Today };
        var room = Input(data?.OfficeRoom, "Room number", 50);
        var qualification = Input(data?.Qualification, "Highest degree", 160);
        var specialization = Input(data?.Specialization, "Subject expertise", 160);
        var notes = new Editor { Text = data?.Notes ?? "", Placeholder = "Optional notes", HeightRequest = 75, MaxLength = 500 };
        fields.Children.Add(Pair(Field("Department *", dept), Field("Designation *", designation)));
        fields.Children.Add(Pair(Field("Employment type *", employment), Field("Joining date *", joining)));
        fields.Children.Add(Pair(Field("Employment status *", status), Field("Office room", room)));
        fields.Children.Add(Pair(Field("Qualification", qualification), Field("Specialization", specialization)));
        fields.Children.Add(Field("Notes", notes));
        root.Add(new ScrollView { Content = Card(fields, 16) }, 0, 1);

        var footer = GridWithRows(GridLength.Auto, GridLength.Auto);
        footer.ColumnSpacing = 8;
        footer.RowSpacing = 4;
        footer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
        footer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        footer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var error = ErrorLabel();
        Grid.SetColumnSpan(error, 3);
        footer.Add(error, 0, 0);
        footer.Add(Text("* Required fields", 12, muted: true), 0, 1);
        footer.Add(ButtonFor("Cancel", async () =>
        {
            if (FindPage() is Page page && !await page.DisplayAlertAsync("Discard changes?", "Unsaved changes will be lost.", "Discard", "Keep editing")) return;
            RenderDirectory();
        }), 1, 1);
        footer.Add(ButtonFor(item is null ? "Register teacher" : "Save changes", async () =>
        {
            if (_busy) return;
            error.Text = "";
            var employee = (id.Text ?? "").Trim().ToUpperInvariant();
            var fullName = string.Join(' ', (name.Text ?? "").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
            var job = (designation.Text ?? "").Trim();
            var mail = Optional(email.Text)?.ToLowerInvariant();
            var contact = Optional(phone.Text);
            if (!Regex.IsMatch(employee, @"^[A-Z0-9][A-Z0-9/_.-]{0,29}$"))
            { error.Text = "Enter a valid employee number."; id.Focus(); return; }
            if (fullName.Length is < 2 or > 120 || !Regex.IsMatch(fullName, @"^[\p{L}\p{M}][\p{L}\p{M} .'-]*$"))
            { error.Text = "Enter a valid full name."; name.Focus(); return; }
            if (mail is not null && (!MailAddress.TryCreate(mail, out var parsed) || parsed.Address != mail || !parsed.Host.Contains('.')))
            { error.Text = "Enter a valid email address."; email.Focus(); return; }
            if (contact is not null && !Regex.IsMatch(contact, @"^\+?[0-9]{7,15}$"))
            { error.Text = "Phone must contain 7–15 digits with optional +."; phone.Focus(); return; }
            if (dept.SelectedIndex < 0) { error.Text = "Select a department."; dept.Focus(); return; }
            if (job.Length is < 2 or > 80) { error.Text = "Enter a designation."; designation.Focus(); return; }
            if (employment.SelectedIndex < 0 || status.SelectedIndex < 0) { error.Text = "Select valid employment and status values."; return; }
            var date = DateOnly.FromDateTime(Convert.ToDateTime(joining.Date, CultureInfo.InvariantCulture));
            if (date < new DateOnly(1950, 1, 1) || date > DateOnly.FromDateTime(DateTime.Today))
            { error.Text = "Joining date is invalid."; return; }
            if (_records.Any(x => x.Id != item?.Id && (x.Data.EmployeeNumber == employee ||
                (mail is not null && string.Equals(x.Data.Email, mail, StringComparison.OrdinalIgnoreCase)))))
            { error.Text = "Employee ID or email is already in use."; return; }
            var request = new TeacherData(employee, fullName, departments[dept.SelectedIndex].Id, job,
                EmploymentTypes[employment.SelectedIndex], Statuses[status.SelectedIndex], date,
                gender.SelectedIndex >= 0 ? Genders[gender.SelectedIndex] : null,
                mail, contact, Optional(qualification.Text), Optional(specialization.Text), Optional(room.Text),
                Optional(address.Text), Optional(notes.Text));
            _busy = true;
            IsEnabled = false;
            try
            {
                var saved = await _api.SaveAsync(item?.Id, request);
                _records.RemoveAll(x => x.Id == saved.Id);
                _records.Add(saved);
                _query = ""; _statusFilter = 0; _departmentFilter = null; _page = 0;
                RenderDirectory(item is null ? "Teacher registered successfully." : "Teacher updated successfully.");
            }
            catch (Exception ex) { error.Text = "Save failed. " + ex.Message; }
            finally { _busy = false; IsEnabled = true; }
        }, true), 2, 1);
        root.Add(footer, 0, 2);
        Content = root;
    }

    private async Task OpenAssignmentsAsync(TeacherResponse teacher)
    {
        if (_busy) return;
        _busy = true;
        IsEnabled = false;
        Message("Loading assigned courses…");
        try
        {
            var assignments = await _api.GetAssignmentsAsync(teacher.Id);
            RenderAssignments(teacher, assignments);
        }
        catch (Exception ex) { Message("Unable to load assignments. " + ex.Message, true); }
        finally { _busy = false; IsEnabled = true; }
    }

    private void RenderAssignments(TeacherResponse teacher, List<TeacherAssignmentResponse> assignments, string? notice = null)
    {
        _detail = true;
        var index = _records.FindIndex(x => x.Id == teacher.Id);
        if (index >= 0) _records[index] = _records[index] with { AssignedCourseCount = assignments.Count };
        var root = GridWithRows(GridLength.Auto, GridLength.Auto, GridLength.Star, GridLength.Auto);
        var head = new Grid { ColumnSpacing = 8 };
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
        head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var titles = new VerticalStackLayout { Spacing = 2 };
        titles.Children.Add(Text("Course assignments · " + teacher.Data.FullName, 19, true));
        titles.Children.Add(Text($"{teacher.Data.EmployeeNumber} · {teacher.DepartmentCode} · {assignments.Count} assigned", 12, muted: true));
        head.Add(titles, 0, 0);
        head.Add(ButtonFor("Back to teachers", () => { RenderDirectory(); return Task.CompletedTask; }), 1, 0);
        root.Add(head, 0, 0);
        var error = ErrorLabel();
        var panel = GridWithRows(GridLength.Auto, GridLength.Auto);
        panel.ColumnSpacing = 8;
        panel.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
        panel.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var search = Input(null, "Search available course code or name", 100);
        search.HeightRequest = 40;
        Grid.SetColumnSpan(search, 2);
        panel.Add(search, 0, 0);
        var picker = new Picker { Title = "Select course", HeightRequest = 48 };
        panel.Add(picker, 0, 1);
        var options = new List<AcademicResponse>();
        void UpdateOptions()
        {
            var q = (search.Text ?? "").Trim();
            options = _courses.Where(x => x.Data.IsActive &&
                !assignments.Any(a => a.CourseId == x.Id) &&
                (q.Length == 0 || x.Data.Code.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    x.Data.Name.Contains(q, StringComparison.OrdinalIgnoreCase)))
                .OrderBy(x => x.Data.Code).ToList();
            picker.ItemsSource = options.Select(x => $"{x.Data.Code} · {x.Data.Name}").ToList();
            picker.SelectedIndex = -1;
        }
        UpdateOptions();
        search.TextChanged += (_, _) => UpdateOptions();
        var assign = ButtonFor("Assign course", async () =>
        {
            if (_busy) return;
            if (picker.SelectedIndex < 0 || picker.SelectedIndex >= options.Count) { error.Text = "Select a course first."; return; }
            _busy = true;
            IsEnabled = false;
            try
            {
                var added = await _api.AssignAsync(teacher.Id, options[picker.SelectedIndex].Id);
                assignments.Add(added);
                RenderAssignments(teacher, assignments, "Course assigned successfully.");
            }
            catch (Exception ex) { error.Text = "Could not assign course. " + ex.Message; }
            finally { _busy = false; IsEnabled = true; }
        }, true);
        assign.IsEnabled = teacher.Data.Status == "Active";
        panel.Add(assign, 1, 1);
        root.Add(Card(panel, 8), 0, 1);
        var list = new VerticalStackLayout { Spacing = 0 };
        foreach (var assignment in assignments.OrderBy(x => x.CourseCode))
        {
            var line = new Grid { Padding = new Thickness(10, 6), ColumnSpacing = 8 };
            line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
            line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            var details = new VerticalStackLayout { Spacing = 2 };
            details.Children.Add(Text($"{assignment.CourseCode} · {assignment.CourseName}", 13, true));
            details.Children.Add(Text($"{assignment.Credits:0.##} credits · {assignment.CourseType}" +
                (assignment.CourseIsActive ? "" : " · Archived course"), 11, muted: true));
            line.Add(details, 0, 0);
            line.Add(CompactButton("Remove", async () =>
            {
                if (_busy) return;
                if (FindPage() is Page page && !await page.DisplayAlertAsync("Remove assignment?", "The teacher and course records will not be deleted.", "Remove", "Cancel")) return;
                _busy = true;
                IsEnabled = false;
                try
                {
                    await _api.RemoveAssignmentAsync(teacher.Id, assignment.Id);
                    assignments.RemoveAll(x => x.Id == assignment.Id);
                    RenderAssignments(teacher, assignments, "Course assignment removed.");
                }
                catch (Exception ex) { error.Text = "Could not remove assignment. " + ex.Message; }
                finally { _busy = false; IsEnabled = true; }
            }), 1, 0);
            list.Children.Add(line);
            list.Children.Add(Divider());
        }
        if (assignments.Count == 0)
        {
            var empty = Text("No courses assigned yet.", 14, muted: true);
            empty.Margin = new Thickness(14, 18);
            list.Children.Add(empty);
        }
        root.Add(Card(new ScrollView { Content = list }, 0), 0, 2);
        var footer = new VerticalStackLayout { Spacing = 3 };
        footer.Children.Add(Text(teacher.Data.Status == "Active"
            ? notice ?? "Assign existing catalog courses. Remove only the current assignment link."
            : "New course assignments require an active teacher.", 12, muted: true));
        footer.Children.Add(error);
        root.Add(footer, 0, 3);
        Content = root;
    }

    private Page? FindPage()
    {
        Element? element = this;
        while (element is not null)
        {
            if (element is Page page) return page;
            element = element.Parent;
        }
        return null;
    }

    private void Message(string message, bool error = false)
    {
        _message.Text = message;
        _message.IsVisible = !string.IsNullOrWhiteSpace(message);
        _message.SetAppThemeColor(Label.TextColorProperty, Color.FromArgb(error ? "#B91C1C" : "#166534"),
            Color.FromArgb(error ? "#FCA5A5" : "#BBF7D0"));
    }

    private static string? Optional(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static Entry Input(string? value, string placeholder, int maxLength)
        => new() { Text = value ?? "", Placeholder = placeholder, MaxLength = maxLength };

    private static Picker NewPicker(string[] values, string? value, string title)
        => new() { Title = title, ItemsSource = values.ToList(), SelectedIndex = value is null ? -1 : Array.IndexOf(values, value) };

    private static Grid Pair(View left, View right)
    {
        var g = new Grid { ColumnSpacing = 14 };
        g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
        g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
        g.Add(left, 0, 0);
        g.Add(right, 1, 0);
        return g;
    }

    private static Grid GridWithRows(params GridLength[] heights)
    {
        var grid = new Grid { RowSpacing = 8 };
        foreach (var height in heights) grid.RowDefinitions.Add(new RowDefinition { Height = height });
        return grid;
    }

    private static Grid RowGrid()
    {
        var grid = new Grid { ColumnSpacing = 6, Padding = new Thickness(9, 5), MinimumHeightRequest = 44 };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(90) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(95) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(86) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(140) });
        return grid;
    }

    private static View Stat(string label, int number)
    {
        var content = new HorizontalStackLayout { Spacing = 5, Children = { Text(label, 12, muted: true), Text(number.ToString("N0"), 15, true) } };
        return Card(content, 8);
    }

    private static View StatusBadge(string status)
    {
        var text = Text(status, 11, true);
        var badge = new Border
        {
            StrokeThickness = 0, Padding = new Thickness(7, 3),
            HorizontalOptions = LayoutOptions.Start, VerticalOptions = LayoutOptions.Center,
            StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = new CornerRadius(6) },
            Content = text
        };
        var colors = status switch
        {
            "Active" => ("#DCFCE7", "#166534", "#14532D", "#BBF7D0"),
            "On leave" => ("#FEF3C7", "#92400E", "#78350F", "#FDE68A"),
            _ => ("#E2E8F0", "#475569", "#334155", "#E2E8F0")
        };
        badge.SetAppThemeColor(VisualElement.BackgroundColorProperty, Color.FromArgb(colors.Item1), Color.FromArgb(colors.Item3));
        text.SetAppThemeColor(Label.TextColorProperty, Color.FromArgb(colors.Item2), Color.FromArgb(colors.Item4));
        return badge;
    }

    private static Label Line(string value, double size, bool bold = false, bool muted = false)
    {
        var line = Text(value, size, bold, muted);
        line.MaxLines = 1;
        line.LineBreakMode = LineBreakMode.TailTruncation;
        return line;
    }

    private static BoxView Divider()
    {
        var divider = new BoxView { HeightRequest = 1 };
        divider.SetAppThemeColor(BoxView.ColorProperty, Color.FromArgb("#E2E8F0"), Color.FromArgb("#334155"));
        return divider;
    }
    private static void SetHeader(Grid header)
        => header.SetAppThemeColor(VisualElement.BackgroundColorProperty, Color.FromArgb("#F1F5F9"), Color.FromArgb("#1E293B"));
    private static Label ErrorLabel()
    {
        var error = Text("", 13);
        error.SetAppThemeColor(Label.TextColorProperty, Color.FromArgb("#B91C1C"), Color.FromArgb("#FCA5A5"));
        return error;
    }
    private static Button CompactButton(string label, Func<Task> action, bool primary = false)
    {
        var button = ButtonFor(label, action, primary);
        button.HeightRequest = 36;
        button.MinimumHeightRequest = 0;
        button.Padding = new Thickness(8, 3);
        button.FontSize = 12;
        return button;
    }

    private static Label Text(string content, double size, bool bold = false, bool muted = false)
    {
        var label = new Label { Text = content, FontSize = size, FontFamily = bold ? "OpenSansSemibold" : "OpenSansRegular",
            VerticalTextAlignment = TextAlignment.Center, LineBreakMode = LineBreakMode.WordWrap };
        label.SetAppThemeColor(Label.TextColorProperty, Color.FromArgb(muted ? "#64748B" : "#0F172A"),
            Color.FromArgb(muted ? "#94A3B8" : "#F8FAFC"));
        return label;
    }

    private static Border Card(View content, double padding)
    {
        var border = new Border
        {
            StrokeThickness = 1,
            StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = new CornerRadius(12) },
            Padding = new Thickness(padding), Content = content
        };
        border.SetAppThemeColor(VisualElement.BackgroundColorProperty, Color.FromArgb("#FFFFFF"), Color.FromArgb("#0F172A"));
        border.SetAppTheme<Brush>(Border.StrokeProperty, new SolidColorBrush(Color.FromArgb("#E2E8F0")),
            new SolidColorBrush(Color.FromArgb("#334155")));
        return border;
    }

    private static VerticalStackLayout Field(string name, View input, string? hint = null)
    {
        var field = new VerticalStackLayout { Spacing = 5 };
        field.Children.Add(Text(name, 13, true));
        field.Children.Add(input);
        if (hint is not null) field.Children.Add(Text(hint, 12, muted: true));
        return field;
    }

    private static Button ButtonFor(string caption, Func<Task> action, bool primary = false)
    {
        var button = new Button { Text = caption, FontSize = 13, FontFamily = "OpenSansSemibold",
            Padding = new Thickness(13, 7), CornerRadius = 8, MinimumHeightRequest = 36 };
        if (primary)
        {
            button.BackgroundColor = Color.FromArgb("#2563EB");
            button.TextColor = Colors.White;
        }
        else
        {
            button.SetAppThemeColor(VisualElement.BackgroundColorProperty, Color.FromArgb("#E2E8F0"), Color.FromArgb("#334155"));
            button.SetAppThemeColor(Button.TextColorProperty, Color.FromArgb("#0F172A"), Color.FromArgb("#F8FAFC"));
        }
        button.Clicked += async (_, _) => await action();
        return button;
    }
}
