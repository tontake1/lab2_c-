using System.Xml;
using System.Xml.Linq;

namespace Kadry;

// Шаблон «Стратегія»: спільний інтерфейс
public interface ISearchStrategy
{
    List<Scientist> Search(string path, Query query);
}

// Контекст: працює з будь-якою стратегією через інтерфейс
public class SearchContext
{
    public ISearchStrategy Strategy { get; set; } = new SaxStrategy();
    public List<Scientist> Search(string path, Query query) => Strategy.Search(path, query);
}

// SAX: читаємо файл послідовно, вузол за вузлом
public class SaxStrategy : ISearchStrategy
{
    public List<Scientist> Search(string path, Query query)
    {
        var result = new List<Scientist>();
        Scientist? current = null;
        using var reader = XmlReader.Create(path);
        while (reader.Read())
        {
            bool start = reader.NodeType == XmlNodeType.Element;
            bool end = reader.NodeType == XmlNodeType.EndElement || reader.IsEmptyElement;

            if (start && reader.Name == "науковець")
                current = new Scientist(ReadAttributes(reader), new());
            if (start && reader.Name == "подія")
                current!.Events.Add(ReadAttributes(reader));
            if (end && reader.Name == "науковець" && query.Matches(current!))
                result.Add(current!);
        }
        return result;
    }

    static Dictionary<string, string> ReadAttributes(XmlReader reader)
    {
        var attributes = new Dictionary<string, string>();
        while (reader.MoveToNextAttribute())
            attributes[reader.Name] = reader.Value;
        reader.MoveToElement();
        return attributes;
    }

    public override string ToString() => "SAX";
}

// DOM: весь документ завантажується в пам'ять як дерево
public class DomStrategy : ISearchStrategy
{
    public List<Scientist> Search(string path, Query query)
    {
        var document = new XmlDocument();
        document.Load(path);
        var result = new List<Scientist>();
        foreach (XmlElement node in document.GetElementsByTagName("науковець"))
        {
            var scientist = new Scientist(ReadAttributes(node), new());
            foreach (XmlElement child in node.GetElementsByTagName("подія"))
                scientist.Events.Add(ReadAttributes(child));
            if (query.Matches(scientist))
                result.Add(scientist);
        }
        return result;
    }

    static Dictionary<string, string> ReadAttributes(XmlElement element) =>
        element.Attributes.Cast<XmlAttribute>().ToDictionary(a => a.Name, a => a.Value);

    public override string ToString() => "DOM";
}

// LINQ to XML: декларативний запит до документа
public class LinqStrategy : ISearchStrategy
{
    public List<Scientist> Search(string path, Query query) =>
        (from node in XDocument.Load(path).Descendants("науковець")
         let scientist = new Scientist(ReadAttributes(node),
             node.Elements("подія").Select(ReadAttributes).ToList())
         where query.Matches(scientist)
         select scientist).ToList();

    static Dictionary<string, string> ReadAttributes(XElement element) =>
        element.Attributes().ToDictionary(a => a.Name.LocalName, a => a.Value);

    public override string ToString() => "LINQ to XML";
}
