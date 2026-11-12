using System.Xml.Linq;

namespace Lab2Xml.Strategies
{
    public class LinqSearchStrategy : IXmlSearchStrategy
    {
        public List<string> Search(string filePath, string targetFaculty)
        {
            // LINQ to XML: декларативний та найкоротший підхід
            XDocument doc = XDocument.Load(filePath);
            var results = doc.Descendants("Scientist")
                             .Where(x => x.Attribute("Faculty")?.Value == targetFaculty)
                             .Select(x => x.Element("Name")?.Value)
                             .ToList();
            return results;
        }
    }
}