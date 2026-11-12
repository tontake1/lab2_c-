using System.Xml;

namespace Lab2Xml.Strategies
{
    public class SaxSearchStrategy : IXmlSearchStrategy
    {
        public List<string> Search(string filePath, string targetFaculty)
        {
            var results = new List<string>();
            // SAX API: використання потокового XmlReader (швидко, мало пам'яті)
            using (XmlReader reader = XmlReader.Create(filePath))
            {
                while (reader.Read())
                {
                    if (reader.NodeType == XmlNodeType.Element && reader.Name == "Scientist")
                    {
                        string faculty = reader.GetAttribute("Faculty");
                        if (faculty == targetFaculty)
                        {
                            // Читаємо вкладений тег Name
                            reader.ReadToDescendant("Name");
                            string name = reader.ReadElementContentAsString();
                            results.Add(name);
                        }
                    }
                }
            }
            return results;
        }
    }
}