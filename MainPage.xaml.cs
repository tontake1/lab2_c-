using Lab2Xml.Strategies;
using Lab2Xml.Services;
using System.Xml.Linq;

namespace Lab2Xml
{
    public partial class MainPage : ContentPage
    {
        private string xmlFilePath;
        private string xsltFilePath;
        private string htmlFilePath;

        public MainPage()
        {
            InitializeComponent();
            SetupFiles();
            LoadAttributesIntoPicker();
        }

        // Ініціалізація та генерація XML-файлу з різною кількістю атрибутів
        private void SetupFiles()
        {
            string docsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            xmlFilePath = Path.Combine(docsPath, "data.xml");
            xsltFilePath = Path.Combine(docsPath, "template.xsl");
            htmlFilePath = Path.Combine(docsPath, "output.html");

            if (!File.Exists(xmlFilePath))
            {
                // Головний вузол має РІЗНУ кількість атрибутів (вимога 1) і 2-рівневу структуру (вимога 2)
                string xmlContent = @"<?xml version=""1.0"" encoding=""utf-8""?>
<StaffRegistry>
    <Scientist id=""1"" Faculty=""ФІТ"" Position=""Професор"" Degree=""Доктор наук"">
        <Name>Іванов Іван Петрович</Name>
        <Department>Інженерії ПЗ</Department>
    </Scientist>
    <Scientist id=""2"" Faculty=""Кібернетики"" Position=""Доцент"">
        <Name>Коваленко Олена Сергіївна</Name>
        <Department>Теоретичної кібернетики</Department>
    </Scientist>
    <Scientist id=""3"" Faculty=""ФІТ"">
        <Name>Сидоров Петро Іванович</Name>
        <Department>Комп'ютерних мереж</Department>
    </Scientist>
</StaffRegistry>";
                File.WriteAllText(xmlFilePath, xmlContent);
            }

            if (!File.Exists(xsltFilePath))
            {
                string xsltContent = @"<?xml version=""1.0"" encoding=""utf-8""?>
<xsl:stylesheet version=""1.0"" xmlns:xsl=""http://www.w3.org/1999/XSL/Transform"">
  <xsl:template match=""/"">
    <html><body>
      <h2>Штатний розпис науковців</h2>
      <table border=""1"">
        <tr><th>П.І.Б.</th><th>Факультет</th><th>Посада</th></tr>
        <xsl:for-each select=""StaffRegistry/Scientist"">
          <tr>
            <td><xsl:value-of select=""Name""/></td>
            <td><xsl:value-of select=""@Faculty""/></td>
            <td><xsl:value-of select=""@Position""/></td>
          </tr>
        </xsl:for-each>
      </table>
    </body></html>
  </xsl:template>
</xsl:stylesheet>";
                File.WriteAllText(xsltFilePath, xsltContent);
            }
        }

        // Підгрузка даних атрибутів (Вимога 1 до інтерфейсу)
        private void LoadAttributesIntoPicker()
        {
            XDocument doc = XDocument.Load(xmlFilePath);
            var faculties = doc.Descendants("Scientist")
                               .Select(x => x.Attribute("Faculty")?.Value)
                               .Where(val => !string.IsNullOrEmpty(val))
                               .Distinct()
                               .ToList();

            FacultyPicker.ItemsSource = faculties;
        }

        // Пошук з використанням патерну "Стратегія"
        private void OnSearchClicked(object sender, EventArgs e)
        {
            if (ApiPicker.SelectedIndex == -1 || FacultyPicker.SelectedIndex == -1)
            {
                DisplayAlert("Помилка", "Оберіть API та факультет", "OK");
                return;
            }

            string selectedFaculty = FacultyPicker.SelectedItem.ToString();
            IXmlSearchStrategy strategy = null;

            // Відсутність антишаблону магічної кнопки: UI просто обирає контекст, логіка - в класах стратегій
            switch (ApiPicker.SelectedIndex)
            {
                case 0: strategy = new SaxSearchStrategy(); break;
                case 1: strategy = new DomSearchStrategy(); break;
                case 2: strategy = new LinqSearchStrategy(); break;
            }

            List<string> results = strategy.Search(xmlFilePath, selectedFaculty);
            
            ResultEditor.Text = results.Count > 0 
                ? $"Знайдено співробітників:\n- {string.Join("\n- ", results)}" 
                : "Нікого не знайдено.";
        }

        // Кнопка Clear (Вимога 3 до інтерфейсу)
        private void OnClearClicked(object sender, EventArgs e)
        {
            ApiPicker.SelectedIndex = -1;
            FacultyPicker.SelectedIndex = -1;
            ResultEditor.Text = string.Empty;
        }

        // Трансформація у HTML
        private async void OnTransformClicked(object sender, EventArgs e)
        {
            XsltService.Transform(xmlFilePath, xsltFilePath, htmlFilePath);
            await DisplayAlert("Успіх", $"Файл збережено в: {htmlFilePath}", "OK");
        }

        // Підтвердження виходу (Вимога 2 до інтерфейсу)
        private async void OnExitClicked(object sender, EventArgs e)
        {
            bool answer = await DisplayAlert("Підтвердження", "Чи дійсно ви хочете завершити роботу з програмою?", "Так", "Ні");
            if (answer)
            {
                Application.Current.Quit();
            }
        }
    }
}