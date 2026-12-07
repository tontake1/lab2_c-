using System.Xml.Xsl;

namespace Kadry;

// Трансформація XML -> HTML на основі XSL
public static class HtmlTransformer
{
    public static void Transform(string xmlPath, string xslPath, string htmlPath)
    {
        var xslt = new XslCompiledTransform();
        xslt.Load(xslPath);
        xslt.Transform(xmlPath, htmlPath);
    }
}
