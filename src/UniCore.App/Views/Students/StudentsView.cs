using UniCore.App.Models.Students;
using UniCore.App.Services.Students;
using Microsoft.Maui.Controls.Shapes;
using System.Globalization;

namespace UniCore.App.Views.Students;

public sealed class StudentsView : ContentView
{
    private readonly IStudentApi _api;
    private readonly IStudentPhotoApi _photos;
    private IReadOnlyList<StudentResponse> _students = Array.Empty<StudentResponse>();
    private readonly VerticalStackLayout _root = new() { Spacing = 12 };
    private readonly Label _message = new() { TextColor = Color.FromArgb("#B45309"), IsVisible = false };
    private readonly Dictionary<string, Func<string?>> _fields = new();
    private readonly Dictionary<string, Label> _errors = new();
    private readonly Dictionary<Guid, StudentPhotoResponse?> _cache = new();
    private Entry _search = new();
    private Picker _department = new();
    private Picker _status = new();
    private VerticalStackLayout _rows = new();
    private int _page;
    private int _generation;
    private bool _busy;
    private static readonly string[] Statuses = ["Active", "Inactive", "On leave", "Suspended", "Dropped out", "Transferred", "Graduated", "Archived"];

    public StudentsView(IStudentApi api, IStudentPhotoApi photos)
    {
        _api = api; _photos = photos;
        _message.PropertyChanged += (_, e) => { if(e.PropertyName == nameof(Label.Text)) _message.IsVisible = !string.IsNullOrWhiteSpace(_message.Text); };
        Content = new ScrollView { Content = _root };
    }
    private static Label Text(string value, int size = 14, bool bold = false) => new()
    { Text = value, FontSize = size, FontAttributes = bold ? FontAttributes.Bold : FontAttributes.None, TextColor = Color.FromArgb("#0F172A") };
    private static Border FormCard(VerticalStackLayout section)
    {
        var grid=new Grid { ColumnSpacing=16, RowSpacing=8, ColumnDefinitions={new ColumnDefinition{Width=GridLength.Star},new ColumnDefinition{Width=GridLength.Star}} };
        var children=section.Children.OfType<View>().ToArray(); section.Children.Clear();
        if(children.Length>0) section.Children.Add(children[0]);
        for(int i=1;i<children.Length;i++) { if((i-1)%2==0) grid.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto}); grid.Add(children[i],(i-1)%2,(i-1)/2); }
        section.Children.Add(grid); return Card(section);
    }
    private static Border Card(View content) => new() { Content = content, BackgroundColor = Colors.White, Stroke = Color.FromArgb("#E2E8F0"), StrokeShape = new RoundRectangle { CornerRadius = 12 }, Padding = 10 };
    private static Button Action(string title, Func<Task> run, bool primary = false)
    {
        var b = new Button { Text = title, FontSize = 13, HeightRequest = 38, Padding = new Thickness(12, 4), CornerRadius = 8, BackgroundColor = Color.FromArgb(primary ? "#2563EB" : "#E2E8F0"), TextColor = primary ? Colors.White : Color.FromArgb("#1E3A5F") };
        b.Clicked += async (_, _) => { b.IsEnabled = false; try { await run(); } finally { b.IsEnabled = true; } };
        return b;
    }
    private void Reset(string title)
    {
        if (_message.Parent is Grid directory) directory.Children.Remove(_message);
        if (Content is not ScrollView) Content = new ScrollView { Content = _root };
        _generation++; _root.Children.Clear(); _root.Children.Add(Text(title, 24, true));
        _message.Text = ""; _root.Children.Add(_message);
    }
    private async Task Run(Func<Task> work)
    {
        if (_busy) return;
        _busy = true; _message.Text = "";
        try { await work(); } catch (Exception ex) { _message.Text = ex.Message; } finally { _busy = false; }
    }
    public Task RefreshAsync() => Run(LoadAsync);
    private async Task LoadAsync()
    {
        Reset("Student directory"); _message.Text = "Loading student records...";
        _students = await _api.GetAllAsync(); _cache.Clear();
        ShowDirectory();
    }
    private Grid _table = new();
    private Picker _semesterFilter = new();
    private Picker _sort = new();
    private Picker _pageSize = new();
    private bool _resettingFilters;

    private static string SemesterLabel(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return "Unassigned";
        var digits = new string(value.TakeWhile(char.IsDigit).ToArray());
        if (!int.TryParse(digits, out var n) || n < 1 || n > 12) return value;
        return n.ToString(CultureInfo.InvariantCulture) + (n switch { 1 => "st", 2 => "nd", 3 => "rd", _ => "th" });
    }

    private static Grid DirectoryGrid() => new()
    {
        ColumnSpacing = 10,
        ColumnDefinitions = {
            new ColumnDefinition { Width = new GridLength(2.4, GridUnitType.Star) },
            new ColumnDefinition { Width = new GridLength(1.3, GridUnitType.Star) },
            new ColumnDefinition { Width = new GridLength(1.2, GridUnitType.Star) },
            new ColumnDefinition { Width = new GridLength(.7, GridUnitType.Star) },
            new ColumnDefinition { Width = new GridLength(1.1, GridUnitType.Star) },
            new ColumnDefinition { Width = new GridLength(126) }
        }
    };

    private static Label DirectoryText(string value, bool bold = false)
    {
        var label = Text(value, 12, bold);
        label.VerticalTextAlignment = TextAlignment.Center;
        label.LineBreakMode = LineBreakMode.TailTruncation;
        return label;
    }

    private static Border StatusPill(string status)
    {
        var (fg, bg) = status switch {
            "Active" => ("#166534", "#DCFCE7"),
            "On leave" => ("#92400E", "#FEF3C7"),
            "Graduated" => ("#1D4ED8", "#DBEAFE"),
            "Suspended" or "Dropped out" => ("#991B1B", "#FEE2E2"),
            _ => ("#475569", "#F1F5F9")
        };
        var label = DirectoryText(status, true);
        label.TextColor = Color.FromArgb(fg);
        return new Border { Content = label, BackgroundColor = Color.FromArgb(bg), StrokeThickness = 0,
            StrokeShape = new RoundRectangle { CornerRadius = 12 }, Padding = new Thickness(8, 5),
            VerticalOptions = LayoutOptions.Center, HorizontalOptions = LayoutOptions.Start };
    }

    private static Picker DirectoryPicker(string title, IEnumerable<string> choices)
    {
        var picker = new Picker { Title = title, FontSize = 13, TextColor = Color.FromArgb("#0F172A") };
        foreach (var choice in choices) picker.Items.Add(choice);
        picker.SelectedIndex = 0;
        return picker;
    }

    private void ShowDirectory()
    {
        Reset("Student management");
        _root.Children.Clear();
        if (Content is ScrollView oldScroll) oldScroll.Content = null;
        Content = null;
        var layout = new Grid { RowSpacing = 6, RowDefinitions = { new RowDefinition { Height = GridLength.Auto }, new RowDefinition { Height = GridLength.Auto }, new RowDefinition { Height = GridLength.Auto }, new RowDefinition { Height = GridLength.Auto }, new RowDefinition { Height = GridLength.Star } } };
        Content = layout;
        var tools = new Grid { ColumnSpacing = 8, ColumnDefinitions = {
            new ColumnDefinition { Width = GridLength.Star }, new ColumnDefinition { Width = GridLength.Auto },
            new ColumnDefinition { Width = GridLength.Auto } } };
        var subtitle = Text("Student management", 20, true);
        subtitle.VerticalTextAlignment = TextAlignment.Center;
        tools.Add(subtitle, 0, 0);
        tools.Add(Action("Refresh", RefreshAsync), 1, 0);
        tools.Add(Action("+ Register student", () => OpenAsync(null, true), true), 2, 0);
        layout.Add(tools,0,0);
        layout.Add(_message,0,1);
        var stats = new Grid { ColumnSpacing = 10 };
        var active = _students.Count(s => (s.Profile?.Status ?? "Active") == "Active");
        var leave = _students.Count(s => s.Profile?.Status == "On leave");
        var values = new[] { ("Total students", _students.Count, "#2563EB"), ("Active", active, "#15803D"),
            ("On leave", leave, "#B45309"), ("Other statuses", _students.Count-active-leave, "#64748B") };
        for (int i=0; i<values.Length; i++) {
            stats.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
            var panel = new VerticalStackLayout { Spacing = 2, Padding = 0 };
            panel.Children.Add(new BoxView { HeightRequest = 2, WidthRequest = 24, HorizontalOptions = LayoutOptions.Start, Color = Color.FromArgb(values[i].Item3) });
            panel.Children.Add(DirectoryText(values[i].Item1));
            panel.Children.Add(Text(values[i].Item2.ToString("N0", CultureInfo.InvariantCulture), 22, true));
            var statCard = Card(panel); statCard.Padding = new Thickness(8,4); stats.Add(statCard, i, 0);
        }
        layout.Add(stats,0,2);
        _search = new Entry { Placeholder = "Search name, ID, registration, email or phone", FontSize = 13, TextColor = Color.FromArgb("#0F172A") };
        _department = DirectoryPicker("Department", new[] { "All departments" }.Concat(_students.Select(s => s.Profile?.Department).OfType<string>().Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().OrderBy(x => x)));
        _status = DirectoryPicker("Status", new[] { "All statuses" }.Concat(Statuses));
        _semesterFilter = DirectoryPicker("Semester", new[] { "All semesters" }.Concat(Enumerable.Range(1,12).Select(n => SemesterLabel(n.ToString(CultureInfo.InvariantCulture)))).Concat(_students.Select(s => SemesterLabel(s.Profile?.Semester))).Distinct());
        _sort = DirectoryPicker("Sort", new[] { "Student ID", "Name A-Z", "Name Z-A", "Department" });
        _pageSize = DirectoryPicker("Page size", new[] { "12", "25", "50" });
        var filters = new VerticalStackLayout { Spacing = 3 };
        var searchRow = new Grid { ColumnSpacing = 8, ColumnDefinitions = { new ColumnDefinition { Width = GridLength.Star }, new ColumnDefinition { Width = GridLength.Auto } } };
        searchRow.Add(_search,0,0);
        searchRow.Add(Action("Clear filters", () => {
            _resettingFilters = true;
            try { _search.Text = ""; _department.SelectedIndex = 0; _status.SelectedIndex = 0; _semesterFilter.SelectedIndex = 0; _sort.SelectedIndex = 0; _pageSize.SelectedIndex = 0; }
            finally { _resettingFilters = false; }
            _page = 0; RenderRows(); return Task.CompletedTask;
        }),1,0);
        filters.Children.Add(searchRow);
        var filterRow = new Grid { ColumnSpacing = 8 };
        View[] controls = [_department, _semesterFilter, _status, _sort, _pageSize];
        for (int i=0; i<controls.Length; i++) { filterRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star }); filterRow.Add(controls[i],i,0); }
        filters.Children.Add(filterRow); var filterCard = Card(filters); filterCard.Padding = new Thickness(6,3); layout.Add(filterCard,0,3);
        _rows = new VerticalStackLayout { Spacing = 0 };
        _table = new Grid { RowDefinitions = { new RowDefinition { Height = GridLength.Auto }, new RowDefinition { Height = GridLength.Star }, new RowDefinition { Height = GridLength.Auto } } };
        var tableCard = Card(_table); tableCard.Padding = new Thickness(4); layout.Add(tableCard,0,4);
        _page = 0;
        void Changed() { if (_resettingFilters) return; _page = 0; RenderRows(); }
        _search.TextChanged += (_,_) => Changed();
        foreach (var picker in controls.OfType<Picker>()) picker.SelectedIndexChanged += (_,_) => Changed();
        RenderRows();
    }

    private void RenderRows()
    {
        int version = ++_generation;
        _table.Children.Clear();
        _rows = new VerticalStackLayout { Spacing = 0 };
        var q = _search.Text?.Trim() ?? "";
        var filtered = _students.Where(s =>
            ($"{s.FullName} {s.StudentNumber} {s.Profile?.RegistrationNumber} {s.Profile?.BanglaName} {s.Profile?.PersonalEmail} {s.Profile?.InstitutionalEmail} {s.Profile?.Phone}").Contains(q, StringComparison.OrdinalIgnoreCase)
            && (_department.SelectedIndex <= 0 || s.Profile?.Department == (string?)_department.SelectedItem)
            && (_status.SelectedIndex <= 0 || (s.Profile?.Status ?? "Active") == (string?)_status.SelectedItem)
            && (_semesterFilter.SelectedIndex <= 0 || SemesterLabel(s.Profile?.Semester) == (string?)_semesterFilter.SelectedItem));
        var matches = (_sort.SelectedIndex switch {
            1 => filtered.OrderBy(s => s.FullName, StringComparer.OrdinalIgnoreCase),
            2 => filtered.OrderByDescending(s => s.FullName, StringComparer.OrdinalIgnoreCase),
            3 => filtered.OrderBy(s => s.Profile?.Department ?? "", StringComparer.OrdinalIgnoreCase).ThenBy(s => s.FullName),
            _ => filtered.OrderBy(s => s.StudentNumber, StringComparer.OrdinalIgnoreCase)
        }).ToList();
        int size = _pageSize.SelectedIndex switch { 1 => 25, 2 => 50, _ => 12 };
        int pages = Math.Max(1, (matches.Count + size - 1) / size);
        _page = Math.Clamp(_page, 0, pages-1);
        var header = DirectoryGrid(); header.BackgroundColor = Color.FromArgb("#F1F5F9"); header.Padding = new Thickness(8,4);
        string[] headings = ["Student", "Student ID", "Department", "Semester", "Status", "Actions"];
        for (int i=0; i<headings.Length; i++) { var label = DirectoryText(headings[i], true); label.TextColor = Color.FromArgb("#475569"); header.Add(label,i,0); }
        _table.Add(header,0,0);

        _table.Add(new ScrollView { Content = _rows },0,1);
        var pending = new List<(Guid,Image,Label)>();
        int index = 0;
        foreach (var s in matches.Skip(_page*size).Take(size)) {
            var image = new Image { WidthRequest = 34, HeightRequest = 34, Aspect = Aspect.AspectFill, IsVisible = false };
            var initials = Text(string.Concat(s.FirstName.Take(1).Concat(s.LastName.Take(1))), 14, true);
            initials.HorizontalTextAlignment = TextAlignment.Center; initials.VerticalTextAlignment = TextAlignment.Center;
            var avatar = new Grid { WidthRequest = 34, HeightRequest = 34, BackgroundColor = Color.FromArgb("#DBEAFE") };
            avatar.Children.Add(initials); avatar.Children.Add(image);
            var portrait = new Border { Content = avatar, StrokeThickness = 0, StrokeShape = new RoundRectangle { CornerRadius = 17 }, Padding = 0, VerticalOptions = LayoutOptions.Center };
            var identity = new Grid { ColumnSpacing = 8, ColumnDefinitions = { new ColumnDefinition { Width = GridLength.Auto }, new ColumnDefinition { Width = GridLength.Star } } };
            identity.Add(portrait,0,0);
            var info = new VerticalStackLayout { Spacing = 3, VerticalOptions = LayoutOptions.Center };
            info.Children.Add(DirectoryText(s.FullName,true));
            var detail = DirectoryText(s.Profile?.Batch ?? "No batch assigned"); detail.TextColor = Color.FromArgb("#64748B"); info.Children.Add(detail);
            identity.Add(info,1,0);
            var row = DirectoryGrid(); row.Padding = new Thickness(8,3); row.MinimumHeightRequest = 44;
            row.BackgroundColor = Color.FromArgb(index++ % 2 == 0 ? "#FFFFFF" : "#F8FAFC");
            row.Add(identity,0,0); row.Add(DirectoryText(s.StudentNumber),1,0);
            row.Add(DirectoryText(s.Profile?.Department ?? "Unassigned"),2,0);
            row.Add(DirectoryText(SemesterLabel(s.Profile?.Semester)),3,0);
            row.Add(StatusPill(s.Profile?.Status ?? "Active"),4,0);
            var actions = new HorizontalStackLayout { Spacing = 4, VerticalOptions = LayoutOptions.Center };
            var view = Action("View", () => OpenAsync(s,false)); view.WidthRequest = 60; view.HeightRequest = 30; view.MinimumHeightRequest = 0; view.Padding = new Thickness(4);
            var edit = Action("Edit", () => OpenAsync(s,true)); edit.WidthRequest = 60; edit.HeightRequest = 30; edit.MinimumHeightRequest = 0; edit.Padding = new Thickness(4);
            actions.Children.Add(view); actions.Children.Add(edit); row.Add(actions,5,0);
            _rows.Children.Add(row); _rows.Children.Add(new BoxView { HeightRequest = 1, Color = Color.FromArgb("#E2E8F0") });
            pending.Add((s.Id,image,initials));
        }
        if (matches.Count == 0) {
            var empty = new VerticalStackLayout { Padding = 24, Spacing = 8 };
            empty.Children.Add(Text("No matching students",18,true));
            empty.Children.Add(DirectoryText("Change the search or filters, or register a new student."));
            _rows.Children.Add(empty);
        }
        var footer = new Grid { Padding = new Thickness(8,4), ColumnSpacing = 8, ColumnDefinitions = { new ColumnDefinition { Width = GridLength.Star }, new ColumnDefinition { Width = GridLength.Auto } } };
        int first = matches.Count == 0 ? 0 : _page*size+1;
        footer.Add(DirectoryText($"Showing {first}-{Math.Min((_page+1)*size,matches.Count)} of {matches.Count} students"),0,0);
        var nav = new HorizontalStackLayout { Spacing = 8 };
        Button PageButton(string title, int target, bool enabled) {
            var button = new Button { Text = title, FontSize = 12, HeightRequest = 30, CornerRadius = 8, Padding = new Thickness(10,4), IsEnabled = enabled, BackgroundColor = Color.FromArgb("#E2E8F0"), TextColor = Color.FromArgb("#1E3A5F") };
            button.Clicked += (_,_) => { _page = target; RenderRows(); }; return button;
        }
        nav.Children.Add(PageButton("Previous",_page-1,_page>0));
        nav.Children.Add(DirectoryText($"{_page+1} / {pages}",true));
        nav.Children.Add(PageButton("Next",_page+1,_page<pages-1));
        footer.Add(nav,1,0); _table.Add(footer,0,2);
        _ = LoadPhotosAsync(pending,version);
    }

    private async Task LoadPhotosAsync(List<(Guid Id,Image Image,Label Initials)> items,int version)
    {
        foreach(var item in items)
        {
            if(version!=_generation) return;
            try { if(!_cache.TryGetValue(item.Id,out var photo)) { photo=await _photos.GetAsync(item.Id); if(version!=_generation)return; _cache[item.Id]=photo; } if(photo!=null) { item.Image.Source=StudentPhotoPicker.CreateImageSource(photo.ImageData); item.Image.IsVisible=true; item.Initials.IsVisible=false; } }
            catch { if(version==_generation) _message.Text="Some photographs could not be loaded. Refresh to retry."; }
        }
    }
    private void Field(VerticalStackLayout section,string key,string? value,bool editable)
    {
        var required = key is "StudentNumber" or "FirstName" or "LastName";
        var label = Text(System.Text.RegularExpressions.Regex.Replace(key,"([a-z])([A-Z])","$1 $2") + (required ? " *" : ""),13,true);
        var panel = new VerticalStackLayout { Spacing=5, Margin=new Thickness(0,4) };
        panel.Children.Add(label);
        section.Children.Add(panel);
        if (!editable) { panel.Children.Add(Text(string.IsNullOrWhiteSpace(value) ? "Not provided" : value)); _fields[key]=()=>value; return; }
        string[]? options = key switch {
            "Gender" => ["Male","Female","Other"],
            "StudyShift" => ["Day","Evening"],
            "BloodGroup" => ["A+","A-","B+","B-","AB+","AB-","O+","O-"],
            "Status" => Statuses,
            "Nationality" => ["Bangladeshi","Other"],
            "GuardianRelationship" => ["Father","Mother","Brother","Sister","Uncle","Aunt","Other"],
            "AdmissionType" => ["Regular","Transfer","International"],
            "Department" => ["CSE","EEE","Civil Engineering","BBA","English","Economics"],
            "Semester" => ["1","2","3","4","5","6","7","8"],
            "Section" => ["A","B","C","D"],
            _ => null
        };
        View control;
        if (options != null) {
            var choices = options.ToList();
            if (!string.IsNullOrWhiteSpace(value) && !choices.Contains(value)) choices.Add(value);
            if (key is "Gender" or "StudyShift") {
                var radios = new HorizontalStackLayout { Spacing=12 };
                var group = new List<RadioButton>();
                var groupName = Guid.NewGuid().ToString();
                foreach(var choice in choices.Prepend("Not specified")) {
                    var radio = new RadioButton { Content=choice, Value=choice, GroupName=groupName, IsChecked=choice==(value ?? "Not specified") };
                    group.Add(radio); radios.Children.Add(radio);
                }
                _fields[key]=()=> (group.FirstOrDefault(r=>r.IsChecked)?.Value as string) is string selected && selected!="Not specified" ? selected : null;
                control=radios;
            } else {
                var picker = new Picker { Title="Select an option", TextColor=Color.FromArgb("#0F172A") };
                picker.Items.Add("Not specified"); foreach(var choice in choices) picker.Items.Add(choice);
                picker.SelectedItem=value ?? (key=="Status" ? "Active" : "Not specified");
                _fields[key]=()=>picker.SelectedIndex>0 ? picker.SelectedItem as string : null;
                control=picker;
            }
        } else if (key is "DateOfBirth" or "AdmissionDate") {
            var enabled=new CheckBox { IsChecked=!string.IsNullOrWhiteSpace(value), Color=Color.FromArgb("#2563EB") };
            var date=new DatePicker { Format="dd MMM yyyy", Date=DateTime.TryParseExact(value,"yyyy-MM-dd",CultureInfo.InvariantCulture,DateTimeStyles.None,out var parsed)?parsed:DateTime.Today, IsEnabled=enabled.IsChecked };
            enabled.CheckedChanged+=(_,e)=>date.IsEnabled=e.Value;
            var line=new HorizontalStackLayout { Spacing=8 }; line.Children.Add(enabled); line.Children.Add(Text("Specify date")); line.Children.Add(date);
            _fields[key]=()=>enabled.IsChecked ? (date.Date is DateTime chosen ? chosen.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture) : null) : null;
            control=line;
        } else if (key.EndsWith("Address") || key=="Remarks") {
            var editor=new Editor { Text=value, AutoSize=EditorAutoSizeOption.TextChanges, MinimumHeightRequest=64, TextColor=Color.FromArgb("#0F172A") };
            _fields[key]=()=>editor.Text; control=editor;
        } else {
            var entry=new Entry { Text=value, Placeholder=required?"Required":"Optional", TextColor=Color.FromArgb("#0F172A"), Keyboard=key.EndsWith("Email")?Keyboard.Email:key.EndsWith("Phone")?Keyboard.Telephone:Keyboard.Default };
            _fields[key]=()=>entry.Text; control=entry;

        }
        var inputBorder = new Border
        {
            Content = control,
            Stroke = Color.FromArgb("#CBD5E1"),
            StrokeShape = new RoundRectangle { CornerRadius = 8 },
            BackgroundColor = Colors.White,
            Padding = new Thickness(10, 2)
        };

        panel.Children.Add(inputBorder);
        _fieldControls[key] = control;
        var hint = Text("",11); hint.IsVisible=false; panel.Children.Add(hint); _errors[key]=hint;
        void Check()
        {
            var error = FieldError(key);
            var value = Value(key);

            hint.Text = error
                ?? (value != null ? "Valid" : "");

            hint.TextColor = Color.FromArgb(
                error == null ? "#15803D" : "#B91C1C");

            hint.IsVisible = hint.Text.Length > 0;

            inputBorder.Stroke = Color.FromArgb(
                error != null ? "#DC2626"
                : value != null ? "#16A34A"
                : "#CBD5E1");

            inputBorder.StrokeThickness =
                error != null ? 2 : 1;

            if (error == null && key == "DateOfBirth"
                && Date(key) is DateOnly birth
                && birth > DateOnly.FromDateTime(
                    DateTime.Today.AddYears(-15)))
            {
                hint.Text =
                    "Review: unusually young for university enrollment.";
                hint.TextColor = Color.FromArgb("#B45309");
                hint.IsVisible = true;
                inputBorder.Stroke = Color.FromArgb("#D97706");
            }
        }

        _fieldChecks[key] = Check;

        void Recheck()
        {
            Check();

            if (key == "DateOfBirth"
                && _fieldChecks.TryGetValue(
                    "AdmissionDate", out var admissionCheck))
                admissionCheck();
        }

        if (control is Entry e)
            e.TextChanged += (_, _) => Recheck();

        if (control is Editor ed)
            ed.TextChanged += (_, _) => Recheck();

        if (control is Picker pk)
            pk.SelectedIndexChanged += (_, _) => Recheck();

        if (control is HorizontalStackLayout validationLayout)
        {
            foreach (var child in validationLayout.Children)
            {
                if (child is RadioButton radio)
                    radio.CheckedChanged += (_, _) => Recheck();

                if (child is CheckBox checkBox)
                    checkBox.CheckedChanged += (_, _) => Recheck();

                if (child is DatePicker datePicker)
                    datePicker.DateSelected += (_, _) => Recheck();
            }
        }

        Check();
}
    private Guid? _editingStudentId;

    private string? FieldError(string key)
    {
        if (!_fields.ContainsKey(key))
            return null;

        var value = Value(key);

        var error =
            UniCore.Validation.StudentValidation.Validate(
                key, value);

        if (error != null)
            return error;

        if (key == "StudentNumber" && value != null
            && _students.Any(s =>
                s.Id != _editingStudentId
                && string.Equals(
                    s.StudentNumber,
                    UniCore.Validation.StudentValidation
                        .NormalizeStudentNumber(value),
                    StringComparison.OrdinalIgnoreCase)))
            return "This student ID is already registered.";

        if (key == "AdmissionDate"
            && _fields.ContainsKey("DateOfBirth"))
            return UniCore.Validation.StudentValidation
                .ValidateDates(
                    Date("DateOfBirth"),
                    Date("AdmissionDate"));

        return null;
    }

    private readonly Dictionary<string, Action> _fieldChecks = new();

    private readonly Dictionary<string, View> _fieldControls = new();

private string? Value(string key) { var value=_fields[key](); return string.IsNullOrWhiteSpace(value)?null:value.Trim(); }
    private DateOnly? Date(string key) => Value(key) is string value ? DateOnly.ParseExact(value,"yyyy-MM-dd",CultureInfo.InvariantCulture) : null;
    private async Task OpenAsync(StudentResponse? student,bool editable)
    {
        await Run(async ()=> {
            Reset(student==null?"Register student":editable?"Edit student":"Student profile"); _fields.Clear(); _errors.Clear();
            _fieldChecks.Clear();
            _fieldControls.Clear();
            _editingStudentId = student?.Id;
            var top = new HorizontalStackLayout { Spacing = 8 };
            var confirm = new HorizontalStackLayout { Spacing = 8, IsVisible = false };
            top.Children.Add(Action("Back to directory", () => {
                if (!editable) return RefreshAsync();
                confirm.IsVisible = true; return Task.CompletedTask;
            }));
            if (student != null && !editable) top.Children.Add(Action("Edit profile", () => OpenAsync(student,true),true));
            confirm.Children.Add(Text("Discard unsaved changes?",13,true));
            confirm.Children.Add(Action("Discard",RefreshAsync));
            confirm.Children.Add(Action("Keep editing",()=>{confirm.IsVisible=false;return Task.CompletedTask;}));
            _root.Children.Add(top); _root.Children.Add(confirm);
            string[] titles = ["Identity", "Personal", "Contact", "Family", "Academic", editable ? "Review" : "Administration"];
            var tabs = new Grid { ColumnSpacing = 4 };
            var panels = titles.Select(_ => new VerticalStackLayout { Spacing = 8, IsVisible = false }).ToArray();
            var keys = titles.Select(_ => new List<string>()).ToArray();
            var tabButtons = new List<Button>();
            var stepLabel = Text("",14,true);
            var summary = new VerticalStackLayout { Spacing = 5 };
            int current = 0;
            Button? previous = null, next = null, save = null;
            void ShowStep(int index) {
                current = index;
                for (int i=0;i<panels.Length;i++) {
                    panels[i].IsVisible = i==index;
                    tabButtons[i].BackgroundColor = Color.FromArgb(i==index ? "#2563EB" : "#E2E8F0");
                    tabButtons[i].TextColor = i==index ? Colors.White : Color.FromArgb("#1E3A5F");
                }
                stepLabel.Text = $"{index+1} / {titles.Length} - {titles[index]}";
                if(previous!=null) previous.IsVisible=index>0;
                if(next!=null) next.IsVisible=index<titles.Length-1;
                if(save!=null) save.IsVisible=index==titles.Length-1;
                if(editable && index==5) {
                    summary.Children.Clear();
                    summary.Children.Add(Text("Review entered information",18,true));
                    foreach(var key in keys.SelectMany(x=>x)) {
                        var value=Value(key);
                        if(value!=null) summary.Children.Add(Text(System.Text.RegularExpressions.Regex.Replace(key,"([a-z])([A-Z])","$1 $2")+": "+value,13));
                    }
                }
            }
            async Task GoTo(int target) {
                if(_busy) return;
                if(editable && target>current) {
                    foreach(var key in keys.Take(target).SelectMany(x=>x)) {
                        _fieldChecks[key]();
                        if(FieldError(key)!=null) {
                            ShowStep(Array.FindIndex(keys,x=>x.Contains(key)));
                            _message.Text="Correct the highlighted field: "+key;
                            if(Content is ScrollView invalidScroll && _fieldControls.TryGetValue(key,out var control)) {
                                await invalidScroll.ScrollToAsync(control,ScrollToPosition.Center,true); control.Focus();
                            }
                            return;
                        }
                    }
                }
                _message.Text=""; ShowStep(target);
                if(Content is ScrollView scroll) await scroll.ScrollToAsync(0,0,false);
            }
            for(int i=0;i<titles.Length;i++) {
                int target=i;
                tabs.ColumnDefinitions.Add(new ColumnDefinition { Width=GridLength.Star });
                var tab=Action($"{i+1}. {titles[i]}",()=>GoTo(target)); tab.Padding=new Thickness(4); tab.FontSize=12;
                tabButtons.Add(tab); tabs.Add(tab,i,0);
            }
            _root.Children.Add(tabs); _root.Children.Add(stepLabel);
            foreach(var panel in panels) _root.Children.Add(panel);
            var p=student?.Profile ?? new StudentProfile();
            var personal=new VerticalStackLayout { Spacing=10 }; personal.Children.Add(Text("Student identity",18,true)); Field(personal,"StudentNumber",student?.StudentNumber,editable); Field(personal,"FirstName",student?.FirstName,editable); Field(personal,"LastName",student?.LastName,editable); panels[0].Children.Add(FormCard(personal)); keys[0].AddRange(new string[] {"StudentNumber","FirstName","LastName"});
            var portrait=new Image { WidthRequest=120,HeightRequest=150,Aspect=Aspect.AspectFit }; var photoPanel=new VerticalStackLayout { Spacing=6 }; photoPanel.Children.Add(Text("Photograph",18,true)); photoPanel.Children.Add(portrait);
            StudentPhotoRequest? pendingPhoto=null;
            bool removePhoto=false;
            if(student!=null) {
                try { var photo=await _photos.GetAsync(student.Id); if(photo!=null)portrait.Source=StudentPhotoPicker.CreateImageSource(photo.ImageData); } catch { _message.Text="Photograph unavailable."; }
            }
            if(editable) {
                var photoHint=Text("JPEG or PNG • Maximum 2 MB • Saved with student record",12);
                photoPanel.Children.Add(photoHint);
                photoPanel.Children.Add(Action("Choose / replace photograph",()=>Run(async()=>{
                    photoHint.Text="Opening photograph picker...";
                    StudentPhotoRequest? request;
                    try { request=await StudentPhotoPicker.PickAsync(); }
                    catch(Exception ex)
{
    photoHint.Text = "Photo selection failed: " + ex.GetType().FullName
        + " | HRESULT: 0x" + ex.HResult.ToString("X8")
        + " | " + ex.Message;

    try
    {
        var logPath = System.IO.Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "UniCore", "Diagnostics", "PhotoPicker.log");

        System.IO.Directory.CreateDirectory(
            System.IO.Path.GetDirectoryName(logPath)!);

        System.IO.File.AppendAllText(logPath,
            DateTimeOffset.Now.ToString("O") + Environment.NewLine
            + ex.ToString() + Environment.NewLine);
    }
    catch
    {
        // Preserve the original error on screen.
    }

    return;
}
                    if(request==null) { photoHint.Text="Selection cancelled. Existing selection unchanged."; return; }
                    pendingPhoto=request; removePhoto=false; portrait.Source=StudentPhotoPicker.CreateImageSource(request.ImageData); photoHint.Text="Photo selected. Save student to upload.";
                }),true));
                photoPanel.Children.Add(Action("Remove photograph",()=>{pendingPhoto=null; removePhoto=true; portrait.Source=null; photoHint.Text="Photo removal pending save."; return Task.CompletedTask;}));
            }
            panels[0].Children.Add(Card(photoPanel));
            var section11087 = new VerticalStackLayout { Spacing=10 };
            section11087.Children.Add(Text("Personal",18,true));
            Field(section11087,"BanglaName",p.BanglaName,editable);
            Field(section11087,"Gender",p.Gender,editable);
            Field(section11087,"BloodGroup",p.BloodGroup,editable);
            Field(section11087,"Nationality",p.Nationality,editable);
            Field(section11087,"DateOfBirth",p.DateOfBirth?.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture),editable);
            panels[1].Children.Add(FormCard(section11087)); keys[1].AddRange(new string[] {"BanglaName","Gender","BloodGroup","Nationality","DateOfBirth"});
            var section11663 = new VerticalStackLayout { Spacing=10 };
            section11663.Children.Add(Text("Identification",18,true));
            Field(section11663,"AdmissionNumber",p.AdmissionNumber,editable);
            Field(section11663,"RegistrationNumber",p.RegistrationNumber,editable);
            Field(section11663,"RollNumber",p.RollNumber,editable);
            panels[0].Children.Add(FormCard(section11663)); keys[0].AddRange(new string[] {"AdmissionNumber","RegistrationNumber","RollNumber"});
            var section12086 = new VerticalStackLayout { Spacing=10 };
            section12086.Children.Add(Text("Contact",18,true));
            Field(section12086,"Phone",p.Phone,editable);
            Field(section12086,"AlternativePhone",p.AlternativePhone,editable);
            Field(section12086,"PersonalEmail",p.PersonalEmail,editable);
            Field(section12086,"InstitutionalEmail",p.InstitutionalEmail,editable);
            Field(section12086,"PresentAddress",p.PresentAddress,editable);
            Field(section12086,"PermanentAddress",p.PermanentAddress,editable);
            panels[2].Children.Add(FormCard(section12086)); keys[2].AddRange(new string[] {"Phone","AlternativePhone","PersonalEmail","InstitutionalEmail","PresentAddress","PermanentAddress"});
            var section12724 = new VerticalStackLayout { Spacing=10 };
            section12724.Children.Add(Text("Family and guardian",18,true));
            Field(section12724,"FatherName",p.FatherName,editable);
            Field(section12724,"FatherOccupation",p.FatherOccupation,editable);
            Field(section12724,"FatherPhone",p.FatherPhone,editable);
            Field(section12724,"MotherName",p.MotherName,editable);
            Field(section12724,"MotherOccupation",p.MotherOccupation,editable);
            Field(section12724,"MotherPhone",p.MotherPhone,editable);
            Field(section12724,"GuardianName",p.GuardianName,editable);
            Field(section12724,"GuardianRelationship",p.GuardianRelationship,editable);
            Field(section12724,"GuardianPhone",p.GuardianPhone,editable);
            Field(section12724,"GuardianAddress",p.GuardianAddress,editable);
            panels[3].Children.Add(FormCard(section12724)); keys[3].AddRange(new string[] {"FatherName","FatherOccupation","FatherPhone","MotherName","MotherOccupation","MotherPhone","GuardianName","GuardianRelationship","GuardianPhone","GuardianAddress"});
            var section13670 = new VerticalStackLayout { Spacing=10 };
            section13670.Children.Add(Text("Academic",18,true));
            Field(section13670,"Faculty",p.Faculty,editable);
            Field(section13670,"Department",p.Department,editable);
            Field(section13670,"Program",p.Program,editable);
            Field(section13670,"AcademicSession",p.AcademicSession,editable);
            Field(section13670,"Batch",p.Batch,editable);
            Field(section13670,"Semester",p.Semester,editable);
            Field(section13670,"Section",p.Section,editable);
            Field(section13670,"AdmissionType",p.AdmissionType,editable);
            Field(section13670,"StudyShift",p.StudyShift,editable);
            Field(section13670,"AdmissionDate",p.AdmissionDate?.ToString("yyyy-MM-dd",CultureInfo.InvariantCulture),editable);
            panels[4].Children.Add(FormCard(section13670)); keys[4].AddRange(new string[] {"Faculty","Department","Program","AcademicSession","Batch","Semester","Section","AdmissionType","StudyShift","AdmissionDate"});
            var section14580 = new VerticalStackLayout { Spacing=10 };
            section14580.Children.Add(Text("Administration",18,true));
            Field(section14580,"Remarks",p.Remarks,editable);
            Field(section14580,"Status",p.Status,editable);
            panels[5].Children.Add(FormCard(section14580)); keys[5].AddRange(new string[] {"Remarks","Status"});
            if(editable) {
                panels[5].Children.Add(Card(summary));
                _root.Children.Add(Text("Fields marked * are required.",12));
                save=Action("Save student",()=>Run(async()=>{
                var invalid = new List<string>();

                foreach (var key in _errors.Keys)
                {
                    _fieldChecks[key]();

                    if (FieldError(key) != null)
                        invalid.Add(key);
                }

                if (invalid.Count > 0)
                {
                    ShowStep(Array.FindIndex(keys,x=>x.Contains(invalid[0])));
                    if (Content is ScrollView scroll
                        && _fieldControls.TryGetValue(
                            invalid[0], out var firstInvalid))
                    {
                        await scroll.ScrollToAsync(
                            firstInvalid,
                            ScrollToPosition.Center,
                            true);

                        firstInvalid.Focus();
                    }

                    throw new InvalidOperationException(
                        "Correct " + invalid.Count
                        + " invalid field(s): "
                        + string.Join(", ", invalid));
                }

var profile=new StudentProfile {
                    BanglaName=Value("BanglaName"),
                    Gender=Value("Gender"),
                    BloodGroup=Value("BloodGroup"),
                    Nationality=Value("Nationality"),
                    AdmissionNumber=Value("AdmissionNumber"),
                    RegistrationNumber=Value("RegistrationNumber"),
                    RollNumber=Value("RollNumber"),
                    Phone=Value("Phone"),
                    AlternativePhone=Value("AlternativePhone"),
                    PersonalEmail=Value("PersonalEmail"),
                    InstitutionalEmail=Value("InstitutionalEmail"),
                    PresentAddress=Value("PresentAddress"),
                    PermanentAddress=Value("PermanentAddress"),
                    FatherName=Value("FatherName"),
                    FatherOccupation=Value("FatherOccupation"),
                    FatherPhone=Value("FatherPhone"),
                    MotherName=Value("MotherName"),
                    MotherOccupation=Value("MotherOccupation"),
                    MotherPhone=Value("MotherPhone"),
                    GuardianName=Value("GuardianName"),
                    GuardianRelationship=Value("GuardianRelationship"),
                    GuardianPhone=Value("GuardianPhone"),
                    GuardianAddress=Value("GuardianAddress"),
                    Faculty=Value("Faculty"),
                    Department=Value("Department"),
                    Program=Value("Program"),
                    AcademicSession=Value("AcademicSession"),
                    Batch=Value("Batch"),
                    Semester=Value("Semester"),
                    Section=Value("Section"),
                    AdmissionType=Value("AdmissionType"),
                    StudyShift=Value("StudyShift"),
                    Remarks=Value("Remarks"),
                    DateOfBirth=Date("DateOfBirth"), AdmissionDate=Date("AdmissionDate"), Status=Value("Status") ?? "Active"
                };
                var number=Value("StudentNumber") ?? throw new InvalidOperationException("Student ID is required."); var first=Value("FirstName") ?? throw new InvalidOperationException("First name is required."); var last=Value("LastName") ?? throw new InvalidOperationException("Last name is required.");
                var saved=student==null ? await _api.CreateAsync(new CreateStudentRequest(number,first,last,profile)) : await _api.UpdateAsync(student.Id,new UpdateStudentRequest(number,first,last,profile));
                student=saved; _editingStudentId=saved.Id;
                try {
                    if(pendingPhoto!=null) await _photos.UploadAsync(saved.Id,pendingPhoto);
                    else if(removePhoto && await _photos.GetAsync(saved.Id)!=null) await _photos.RemoveAsync(saved.Id);
                } catch { throw new InvalidOperationException("Student details saved, but photo operation failed. Press Save student to retry without creating a duplicate."); }
                pendingPhoto=null; removePhoto=false;
                await LoadAsync(); _message.Text="Student saved successfully.";
            }),true);
            }
            var navigation = new HorizontalStackLayout { Spacing=8 };
            previous=Action("Previous",()=>GoTo(Math.Max(0,current-1)));
            next=Action("Next step",()=>GoTo(Math.Min(5,current+1)),true);
            navigation.Children.Add(previous); navigation.Children.Add(next);
            if(save!=null) navigation.Children.Add(save);
            _root.Children.Add(navigation);
            ShowStep(0);
        });
    }
}
