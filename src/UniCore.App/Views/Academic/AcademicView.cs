using System.Globalization;
using System.Text.RegularExpressions;
using UniCore.App.Models.Academic;
using UniCore.App.Services.Academic;

namespace UniCore.App.Views.Academic;

public sealed class AcademicView : ContentView
{
    private static readonly string[] Kinds = ["faculties", "departments", "programs", "semesters", "courses"];
    private static readonly string[] Titles = ["Faculties", "Departments", "Programs", "Semesters", "Courses"];
    private static readonly string[] Singular = ["Faculty", "Department", "Program", "Semester", "Course"];
    private static readonly string[] Types = ["Theory", "Lab", "Project", "Other"];
    private const int PageSize = 20;
    private readonly AcademicApi _api;
    private readonly List<AcademicResponse>[] _records = [[], [], [], [], []];
    private int _tab;
    private int _page;
    private string _query = "";
    private int _filter;
    private Guid? _parentFilter;
    private bool _busy;
    private bool _editing;
    private VerticalStackLayout _rows = new();
    private Label _message = new();
    private Label _pagination = new();
    private Button _previous = new();
    private Button _next = new();
    private Button[] _tabs = [];

    public AcademicView(AcademicApi api)
    {
        _api = api;
        RenderDirectory();
    }

    public async Task RefreshAsync()
    {
        if (_busy || _editing) return;
        _busy = true;
        IsEnabled = false;
        SetMessage("Loading academic records…");
        try
        {
            var loaded = new List<AcademicResponse>[Kinds.Length];
            // Sequential requests avoid concurrent session-refresh attempts.
            for (var i = 0; i < Kinds.Length; i++)
                loaded[i] = await _api.GetAllAsync(Kinds[i]);
            for (var i = 0; i < Kinds.Length; i++)
                _records[i] = loaded[i];
            RenderDirectory();
        }
        catch (Exception ex)
        {
            SetMessage("Could not refresh academic records. " + ex.Message, true);
        }
        finally
        {
            IsEnabled = true;
            _busy = false;
        }
    }

    private void RenderDirectory(string? message = null)
    {
        _editing = false;
        var root = new Grid { RowSpacing = 8 };
        foreach (var height in new[] { GridLength.Auto, GridLength.Auto, GridLength.Star, GridLength.Auto })
            root.RowDefinitions.Add(new RowDefinition { Height = height });

        // The workspace already supplies the module title and breadcrumb.
        var top = new Grid { ColumnSpacing = 8 };
        top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
        top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var nav = new HorizontalStackLayout { Spacing = 6, VerticalOptions = LayoutOptions.Center };
        _tabs = new Button[Kinds.Length];
        for (var i = 0; i < Kinds.Length; i++)
        {
            var index = i;
            _tabs[i] = ButtonFor(Titles[i], () =>
            {
                _tab = index;
                _page = 0;
                _query = "";
                _filter = 0;
                _parentFilter = null;
                RenderDirectory();
                return Task.CompletedTask;
            }, index == _tab);
            _tabs[i].MinimumWidthRequest = 94;
            _tabs[i].HeightRequest = 38;
            _tabs[i].Padding = new Thickness(10, 5);
            _tabs[i].FontSize = 12;
            nav.Children.Add(_tabs[i]);
        }
        top.Add(new ScrollView { Orientation = ScrollOrientation.Horizontal, Content = nav,
            VerticalOptions = LayoutOptions.Center }, 0, 0);
        var refresh = ButtonFor("Refresh", async () => await RefreshAsync());
        refresh.HeightRequest = 38;
        top.Add(refresh, 1, 0);
        var add = ButtonFor("+ Add " + Singular[_tab], () =>
        {
            ShowEditor(null);
            return Task.CompletedTask;
        }, true);
        add.HeightRequest = 38;
        top.Add(add, 2, 0);
        root.Add(top, 0, 0);
        UpdateTabs();

        var toolbar = new Grid { ColumnSpacing = 8 };
        toolbar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
        toolbar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        toolbar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var search = new Entry { Placeholder = "Search code, name or parent…", Text = _query, FontSize = 13,
            HeightRequest = 40, MinimumHeightRequest = 0, VerticalOptions = LayoutOptions.Center };
        search.SetAppThemeColor(Entry.PlaceholderColorProperty, Color.FromArgb("#64748B"), Color.FromArgb("#94A3B8"));
        search.TextChanged += (_, e) => { _query = e.NewTextValue ?? ""; _page = 0; RenderRows(); };
        toolbar.Add(search, 0, 0);
        if (_tab > 0)
        {
            var parents = _records[_tab - 1].OrderBy(x => ParentDisplay(_tab, x.Id)).ToList();
            var choices = new List<string> { "All " + Titles[_tab - 1].ToLowerInvariant() };
            choices.AddRange(parents.Select(x => ParentDisplay(_tab, x.Id)));
            var selected = _parentFilter is Guid selectedParent ? parents.FindIndex(x => x.Id == selectedParent) + 1 : 0;
            if (selected == 0) _parentFilter = null;
            var parentPicker = new Picker { ItemsSource = choices, SelectedIndex = selected,
                WidthRequest = 195, HeightRequest = 40, MinimumHeightRequest = 0, FontSize = 12,
                VerticalOptions = LayoutOptions.Center };
            parentPicker.SelectedIndexChanged += (_, _) =>
            {
                _parentFilter = parentPicker.SelectedIndex > 0 ? parents[parentPicker.SelectedIndex - 1].Id : null;
                _page = 0;
                RenderRows();
            };
            toolbar.Add(parentPicker, 1, 0);
        }
        var filter = new Picker { ItemsSource = new List<string> { "All statuses", "Active", "Archived" },
            SelectedIndex = _filter, WidthRequest = 126, HeightRequest = 40, MinimumHeightRequest = 0,
            FontSize = 12, VerticalOptions = LayoutOptions.Center };
        filter.SelectedIndexChanged += (_, _) => { _filter = Math.Max(0, filter.SelectedIndex); _page = 0; RenderRows(); };
        toolbar.Add(filter, 2, 0);
        root.Add(Card(toolbar, 6), 0, 1);

        var table = new Grid { RowSpacing = 0 };
        table.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        table.RowDefinitions.Add(new RowDefinition { Height = GridLength.Star });
        var header = RowGrid();
        header.Padding = new Thickness(10, 5);
        header.MinimumHeightRequest = 32;
        header.SetAppThemeColor(VisualElement.BackgroundColorProperty, Color.FromArgb("#F1F5F9"), Color.FromArgb("#1E293B"));
        header.Add(Text("Code", 12, true, muted: true), 0, 0);
        header.Add(Text("Name / details", 12, true, muted: true), 1, 0);
        header.Add(Text("Status", 12, true, muted: true), 2, 0);
        header.Add(Text("Action", 12, true, muted: true), 3, 0);
        table.Add(header, 0, 0);
        _rows = new VerticalStackLayout { Spacing = 0 };
        table.Add(new ScrollView { Content = _rows, VerticalOptions = LayoutOptions.Fill }, 0, 1);
        root.Add(Card(table, 0), 0, 2);

        var foot = new Grid { ColumnSpacing = 8, RowSpacing = 3 };
        foot.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        foot.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        foot.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
        foot.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        foot.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        _pagination = Text("", 13, muted: true);
        foot.Add(_pagination, 0, 0);
        _previous = ButtonFor("Previous", () => { _page--; RenderRows(); return Task.CompletedTask; });
        _next = ButtonFor("Next", () => { _page++; RenderRows(); return Task.CompletedTask; });
        _previous.HeightRequest = 32;
        _previous.MinimumHeightRequest = 0;
        _next.HeightRequest = 32;
        _next.MinimumHeightRequest = 0;
        foot.Add(_previous, 1, 0);
        foot.Add(_next, 2, 0);
        _message = Text("", 12);
        _message.IsVisible = false;
        Grid.SetColumnSpan(_message, 3);
        foot.Add(_message, 0, 1);
        root.Add(foot, 0, 3);

        Content = root;
        RenderRows();
        if (message is not null) SetMessage(message);
    }

    private void UpdateTabs()
    {
        for (var i = 0; i < _tabs.Length; i++)
            _tabs[i].Text = $"{Titles[i]}  {_records[i].Count:N0}";
    }

    private void RenderRows()
    {
        var query = _query.Trim();
        var filtered = _records[_tab].Where(row =>
            (_filter == 0 || row.Data.IsActive == (_filter == 1)) &&
            (!_parentFilter.HasValue || row.Data.ParentId == _parentFilter) &&
            (query.Length == 0 || row.Data.Code.Contains(query, StringComparison.OrdinalIgnoreCase) ||
             row.Data.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
             ParentPath(_tab, row.Data.ParentId).Contains(query, StringComparison.OrdinalIgnoreCase)))
            .OrderBy(row => row.Data.Code).ThenBy(row => row.Data.Name).ToList();
        var maxPage = Math.Max(0, (filtered.Count - 1) / PageSize);
        _page = Math.Clamp(_page, 0, maxPage);
        _rows.Children.Clear();
        foreach (var item in filtered.Skip(_page * PageSize).Take(PageSize))
        {
            var line = RowGrid();
            line.Add(Text(item.Data.Code, 13, true), 0, 0);
            var details = new VerticalStackLayout { Spacing = 1, VerticalOptions = LayoutOptions.Center };
            var name = Text(item.Data.Name, 13, true);
            name.MaxLines = 1;
            name.LineBreakMode = LineBreakMode.TailTruncation;
            details.Children.Add(name);
            var parent = ParentDisplay(_tab, item.Data.ParentId);
            var detail = _tab switch
            {
                2 => $"{item.Data.DurationYears} years",
                3 => "",
                4 => $"{item.Data.Credits:0.##} credits · {item.Data.CourseType}",
                _ => ""
            };
            var summary = string.Join("  •  ", new[] { parent, detail }.Where(s => s.Length > 0));
            if (summary.Length > 0)
            {
                var metadata = Text(summary, 11, muted: true);
                metadata.MaxLines = 1;
                metadata.LineBreakMode = LineBreakMode.TailTruncation;
                details.Children.Add(metadata);
            }
            line.Add(details, 1, 0);
            var status = Text(item.Data.IsActive ? "Active" : "Archived", 12, true);
            var statusBox = new Border
            {
                Padding = new Thickness(8, 3), StrokeThickness = 0,
                StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = new CornerRadius(7) },
                HorizontalOptions = LayoutOptions.Start, VerticalOptions = LayoutOptions.Center,
                Content = status
            };
            if (item.Data.IsActive)
            {
                statusBox.SetAppThemeColor(VisualElement.BackgroundColorProperty, Color.FromArgb("#DCFCE7"), Color.FromArgb("#14532D"));
                status.SetAppThemeColor(Label.TextColorProperty, Color.FromArgb("#166534"), Color.FromArgb("#BBF7D0"));
            }
            else
            {
                statusBox.SetAppThemeColor(VisualElement.BackgroundColorProperty, Color.FromArgb("#F1F5F9"), Color.FromArgb("#334155"));
                status.SetAppThemeColor(Label.TextColorProperty, Color.FromArgb("#475569"), Color.FromArgb("#E2E8F0"));
            }
            line.Add(statusBox, 2, 0);
            var edit = ButtonFor("Edit", () => { ShowEditor(item); return Task.CompletedTask; });
            edit.HeightRequest = 32;
            edit.MinimumHeightRequest = 0;
            edit.Padding = new Thickness(8, 3);
            line.Add(edit, 3, 0);
            _rows.Children.Add(line);
            var divider = new BoxView { HeightRequest = 1 };
            divider.SetAppThemeColor(BoxView.ColorProperty, Color.FromArgb("#E2E8F0"), Color.FromArgb("#334155"));
            _rows.Children.Add(divider);
        }
        if (filtered.Count == 0)
        {
            var empty = Text(_records[_tab].Count == 0
                ? "No records yet. Add a " + Singular[_tab].ToLowerInvariant() + " to get started."
                : "No matching records. Try another search or filter.", 14, muted: true);
            empty.Margin = new Thickness(20, 32);
            empty.HorizontalTextAlignment = TextAlignment.Center;
            _rows.Children.Add(empty);
        }
        _pagination.Text = filtered.Count == 0 ? "0 records"
            : $"Showing {_page * PageSize + 1}–{Math.Min((_page + 1) * PageSize, filtered.Count)} of {filtered.Count:N0}";
        _previous.IsEnabled = _page > 0;
        _next.IsEnabled = _page < maxPage;
    }

    private string ParentDisplay(int kind, Guid? id)
    {
        if (kind < 1 || id is null) return "";
        var parent = _records[kind - 1].FirstOrDefault(x => x.Id == id.Value);
        if (parent is null) return "Parent unavailable";
        if (kind == 4)
        {
            var program = _records[2].FirstOrDefault(x => x.Id == parent.Data.ParentId);
            return program is null ? parent.Data.Name : $"{program.Data.Code} / {parent.Data.Name}";
        }
        return $"{parent.Data.Code} · {parent.Data.Name}";
    }

    private string ParentPath(int kind, Guid? id)
    {
        if (kind < 1 || id is null) return "";
        var parent = _records[kind - 1].FirstOrDefault(x => x.Id == id.Value);
        if (parent is null) return "Parent unavailable";
        var parentPath = ParentPath(kind - 1, parent.Data.ParentId);
        var label = $"{parent.Data.Code} · {parent.Data.Name}";
        return parentPath.Length == 0 ? label : $"{parentPath} / {label}";
    }

    private void ShowEditor(AcademicResponse? item)
    {
        var data = item?.Data;
        var kind = _tab;
        var parents = kind == 0 ? new List<AcademicResponse>() :
            _records[kind - 1].Where(x => x.Data.IsActive || x.Id == data?.ParentId)
                .OrderBy(x => x.Data.Code).ToList();
        if (kind > 0 && parents.Count == 0)
        {
            SetMessage($"Create an active {Singular[kind - 1].ToLowerInvariant()} first.", true);
            return;
        }

        _editing = true;
        var root = new Grid { RowSpacing = 12 };
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Star });
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        var title = new VerticalStackLayout { Spacing = 4 };
        title.Children.Add(Text((item is null ? "Add " : "Edit ") + Singular[kind], 24, true));
        title.Children.Add(Text(kind == 0 ? "Manage the top-level academic structure."
            : $"Choose the related {Singular[kind - 1].ToLowerInvariant()} and verify the details.", 13, muted: true));
        root.Add(title, 0, 0);

        var fields = new VerticalStackLayout { Spacing = 15 };
        var code = new Entry { Text = data?.Code ?? "", Placeholder = "e.g. CSE", MaxLength = 30 };
        var name = new Entry { Text = data?.Name ?? "", Placeholder = "Enter full name", MaxLength = 150 };
        var identity = new Grid { ColumnSpacing = 16 };
        identity.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        identity.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(2, GridUnitType.Star) });
        identity.Add(Field("Code *", code), 0, 0);
        identity.Add(Field("Name *", name), 1, 0);
        fields.Children.Add(Text("Record information", 18, true));
        fields.Children.Add(identity);

        var parentPicker = new Picker
        {
            Title = "Select " + (kind == 0 ? "parent" : Singular[kind - 1]),
            ItemsSource = parents.Select(x => ParentPath(kind, x.Id)).ToList(),
            IsEnabled = item is null
        };
        if (kind > 0)
        {
            parentPicker.SelectedIndex = data?.ParentId is Guid parentId
                ? parents.FindIndex(x => x.Id == parentId) : -1;
            fields.Children.Add(Field(Singular[kind - 1] + " *", parentPicker,
                item is null ? null : "Parent is locked after creation to preserve related records."));
        }
        var duration = new Picker { Title = "Select duration", ItemsSource = Enumerable.Range(1, 8).Select(i => $"{i} years").ToList() };
        duration.SelectedIndex = data?.DurationYears is int years ? years - 1 : -1;
        if (kind == 2) fields.Children.Add(Field("Program duration *", duration));

        var semester = new Picker { Title = "Select semester", ItemsSource = Enumerable.Range(1, 16).Select(i => $"Semester {i}").ToList() };
        semester.SelectedIndex = data?.SemesterNumber is int number ? number - 1 : -1;
        if (kind == 3) fields.Children.Add(Field("Semester number *", semester));

        var credits = new Entry { Text = data?.Credits?.ToString("0.##", CultureInfo.InvariantCulture) ?? "",
            Keyboard = Keyboard.Numeric, Placeholder = "e.g. 3 or 1.5" };
        var type = new Picker { Title = "Select course type", ItemsSource = Types.ToList(), SelectedIndex = Array.IndexOf(Types, data?.CourseType ?? "") };
        if (kind == 4)
        {
            var courseDetails = new Grid { ColumnSpacing = 16 };
            courseDetails.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
            courseDetails.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
            courseDetails.Add(Field("Credits *", credits, "0.5–12 credits"), 0, 0);
            courseDetails.Add(Field("Course type *", type), 1, 0);
            fields.Children.Add(courseDetails);
        }

        var desc = new Editor { Text = data?.Description ?? "", Placeholder = "Optional notes",
            MaxLength = 500, HeightRequest = 90, AutoSize = EditorAutoSizeOption.Disabled };
        fields.Children.Add(Field("Description", desc));

        var active = new CheckBox { IsChecked = data?.IsActive ?? true, Color = Color.FromArgb("#2563EB") };
        var statusLine = new HorizontalStackLayout { Spacing = 8, Children = { active, Text("Active record", 14, true) } };
        fields.Children.Add(Text("Record status", 18, true));
        fields.Children.Add(statusLine);
        fields.Children.Add(Text("Uncheck to archive. Active child records must be archived first.", 12, muted: true));
        root.Add(new ScrollView { Content = Card(fields, 20) }, 0, 1);

        var footer = new Grid { ColumnSpacing = 10, RowSpacing = 6 };
        footer.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        footer.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        footer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
        footer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        footer.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        var error = Text("", 13);
        error.SetAppThemeColor(Label.TextColorProperty, Color.FromArgb("#B91C1C"), Color.FromArgb("#FCA5A5"));
        Grid.SetColumnSpan(error, 3);
        footer.Add(error, 0, 0);
        footer.Add(Text("* Required fields", 12, muted: true), 0, 1);
        footer.Add(ButtonFor("Cancel", async () =>
        {
            if (FindPage() is Page page && !await page.DisplayAlertAsync("Discard changes?", "Unsaved changes will be lost.", "Discard", "Keep editing"))
                return;
            RenderDirectory();
        }), 1, 1);
        footer.Add(ButtonFor(item is null ? "Create record" : "Save changes", async () =>
        {
            if (_busy) return;
            error.Text = "";
            var c = (code.Text ?? "").Trim().ToUpperInvariant();
            var n = (name.Text ?? "").Trim();
            if (!Regex.IsMatch(c, @"^[A-Z0-9][A-Z0-9_. /-]{0,29}$"))
            { error.Text = "Enter a valid code (1–30 characters)."; code.Focus(); return; }
            if (n.Length is < 2 or > 150)
            { error.Text = "Name must contain 2–150 characters."; name.Focus(); return; }
            if (kind > 0 && parentPicker.SelectedIndex < 0)
            { error.Text = "Select the related parent record."; parentPicker.Focus(); return; }
            if (kind == 2 && duration.SelectedIndex < 0)
            { error.Text = "Select the program duration."; duration.Focus(); return; }
            if (kind == 3 && semester.SelectedIndex < 0)
            { error.Text = "Select the semester number."; semester.Focus(); return; }
            decimal creditValue = 0;
            if (kind == 4 && (!decimal.TryParse(credits.Text, NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture, out creditValue) || creditValue < 0.5m || creditValue > 12m ||
                decimal.Round(creditValue, 2) != creditValue))
            { error.Text = "Enter credits between 0.5 and 12, using up to two decimal places."; credits.Focus(); return; }
            if (kind == 4 && type.SelectedIndex < 0)
            { error.Text = "Select a course type."; type.Focus(); return; }

            Guid? parent = kind == 0 ? null : parents[parentPicker.SelectedIndex].Id;
            var request = new AcademicData(c, n, desc.Text, parent,
                kind == 2 ? duration.SelectedIndex + 1 : null,
                kind == 3 ? semester.SelectedIndex + 1 : null,
                kind == 4 ? creditValue : null,
                kind == 4 ? Types[type.SelectedIndex] : null,
                active.IsChecked);
            if (_records[kind].Any(x => x.Id != item?.Id &&
                (kind != 3 || x.Data.ParentId == parent) &&
                (string.Equals(x.Data.Code, c, StringComparison.OrdinalIgnoreCase) ||
                 (kind == 3 && x.Data.SemesterNumber == request.SemesterNumber))))
            { error.Text = "This code or semester number is already in use."; code.Focus(); return; }

            _busy = true;
            IsEnabled = false;
            try
            {
                var result = await _api.SaveAsync(Kinds[kind], item?.Id, request);
                _records[kind].RemoveAll(x => x.Id == result.Id);
                _records[kind].Add(result);
                _query = "";
                _filter = 0;
                _parentFilter = null;
                _page = 0;
                RenderDirectory(item is null ? "Record created successfully." : "Record updated successfully.");
            }
            catch (Exception ex) { error.Text = "Save failed. " + ex.Message; }
            finally { IsEnabled = true; _busy = false; }
        }, true), 2, 1);
        root.Add(footer, 0, 2);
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

    private void SetMessage(string content, bool error = false)
    {
        _message.Text = content;
        _message.IsVisible = !string.IsNullOrWhiteSpace(content);
        _message.SetAppThemeColor(Label.TextColorProperty,
            Color.FromArgb(error ? "#B91C1C" : "#166534"),
            Color.FromArgb(error ? "#FCA5A5" : "#BBF7D0"));
    }

    private static Grid RowGrid()
    {
        var grid = new Grid { ColumnSpacing = 8, Padding = new Thickness(10, 5), MinimumHeightRequest = 40 };
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(98) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(86) });
        grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(66) });
        return grid;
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
