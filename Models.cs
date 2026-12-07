namespace Kadry;

// Науковець: його атрибути та кадрова історія (дочірні вузли)
public record Scientist(Dictionary<string, string> Attributes, List<Dictionary<string, string>> Events)
{
    public override string ToString() =>
        Format(Attributes) + string.Concat(Events.Select(e => "\n    - " + Format(e)));

    static string Format(Dictionary<string, string> data) =>
        string.Join("; ", data.Select(p => $"{p.Key}: {p.Value}"));
}

// Запит, який динамічно формується з вибору користувача
public record Query(string Keyword, Dictionary<string, string> Filters)
{
    public bool Matches(Scientist s) =>
        // усі вибрані атрибути збігаються
        Filters.All(f => s.Attributes.GetValueOrDefault(f.Key) == f.Value) &&
        // ключове слово є хоча б в одному значенні
        s.Events.Prepend(s.Attributes).SelectMany(d => d.Values)
            .Any(v => v.Contains(Keyword, StringComparison.OrdinalIgnoreCase));
}
