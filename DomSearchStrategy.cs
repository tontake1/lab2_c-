using System.Xml;

namespace Lab2Xml.Strategies
{
    public class DomSearchStrategy : IXmlSearchStrategy
    {
        public List<string> Search(string filePath, string targetFaculty)
        {
            var results = new List<string>();
            // DOM API: завантаження всього дерева в пам'ять
            XmlDocument doc = new XmlDocument();
            doc.Load(filePath);

            XmlNodeList nodes = doc.SelectNodes("//Scientist");
            foreach (XmlNode node in nodes)
            {
                if (node.Attributes["Faculty"]?.Value == targetFaculty)
                {
                    string name = node.SelectSingleNode("Name")?.InnerText;
                    results.Add(name);
                }
            }
            return results;
        }
    }
}