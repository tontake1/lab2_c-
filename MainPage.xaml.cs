namespace Kadry;

// Тільки інтерфейс: уся логіка винесена в окремі класи
public partial class MainPage : ContentPage
{
    readonly SearchContext context = new();
    string path = "";

    public MainPage()
    {
        InitializeComponent();
        MethodPicker.ItemsSource = new ISearchStrategy[] { new SaxStrategy(), new DomStrategy(), new LinqStrategy() };
        MethodPicker.SelectedIndex = 0;
    }

    async void OnOpen(object? sender, EventArgs e)
    {
        var file = await FilePicker.Default.PickAsync();
        if (file == null) return;
        try
        {
            path = file.FullPath;
            LoadFilters();
            Output.Text = "Відкрито: " + path;
        }
        catch (Exception ex)
        {
            path = "";
            FiltersLayout.Clear();
            Output.Text = ex.Message;
        }
    }

    // «Підгрузка даних»: списки значень беруться з файлу
    void LoadFilters()
    {
        var all = Find(new Query("", new()));
        FiltersLayout.Clear();
        foreach (var name in all.SelectMany(s => s.Attributes.Keys).Distinct())
        {
            var values = all.Where(s => s.Attributes.ContainsKey(name))
                            .Select(s => s.Attributes[name]).Distinct().Order().ToList();
            FiltersLayout.Add(new Picker { Title = name, ItemsSource = values, WidthRequest = 250, Margin = 5 });
        }
    }

    List<Scientist> Find(Query query)
    {
        context.Strategy = (ISearchStrategy)MethodPicker.SelectedItem!;
        return context.Search(path, query);
    }

    void OnSearch(object? sender, EventArgs e)
    {
        if (path == "")
        {
            Output.Text = "Спочатку відкрийте XML-файл";
            return;
        }
        var filters = FiltersLayout.Children.OfType<Picker>()
            .Where(p => p.SelectedIndex >= 0)
            .ToDictionary(p => p.Title, p => p.SelectedItem!.ToString()!);

        var found = Find(new Query(KeywordEntry.Text ?? "", filters));
        Output.Text = $"{context.Strategy}. Знайдено: {found.Count}\n\n" + string.Join("\n\n", found);
    }

    void OnClear(object? sender, EventArgs e)
    {
        foreach (var picker in FiltersLayout.Children.OfType<Picker>())
            picker.SelectedIndex = -1;
        KeywordEntry.Text = "";
        Output.Text = "";
    }

    void OnTransform(object? sender, EventArgs e)
    {
        if (path == "")
        {
            Output.Text = "Спочатку відкрийте XML-файл";
            return;
        }
        try
        {
            var html = Path.ChangeExtension(path, ".html");
            HtmlTransformer.Transform(path, Path.ChangeExtension(path, ".xsl"), html);
            Output.Text = "HTML створено: " + html;
        }
        catch (Exception ex)
        {
            Output.Text = ex.Message;
        }
    }
}
