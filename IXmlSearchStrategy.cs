using System.Collections.Generic;

namespace Lab2Xml.Strategies
{
    // Шаблон "Стратегія": єдиний інтерфейс для різних алгоритмів парсингу
    public interface IXmlSearchStrategy
    {
        List<string> Search(string filePath, string targetFaculty);
    }
}