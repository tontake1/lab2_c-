<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="html" encoding="utf-8" indent="yes"/>

  <xsl:template match="/кадри">
    <html>
      <head>
        <title>Кадри науковців</title>
        <style>table{border-collapse:collapse} th,td{border:1px solid #555;padding:6px;vertical-align:top}</style>
      </head>
      <body>
        <h2>Кадри науковців</h2>
        <table>
          <tr>
            <th>П.І.П.</th><th>Факультет</th><th>Кафедра</th><th>Посада</th><th>Оклад</th>
            <th>Ступінь</th><th>Звання</th><th>Звільнення</th><th>Кадрова історія</th>
          </tr>
          <xsl:apply-templates select="науковець"/>
        </table>
      </body>
    </html>
  </xsl:template>

  <xsl:template match="науковець">
    <tr>
      <td><xsl:value-of select="@піп"/></td>
      <td><xsl:value-of select="@факультет"/></td>
      <td><xsl:value-of select="@кафедра"/></td>
      <td><xsl:value-of select="@посада"/></td>
      <td><xsl:value-of select="@оклад"/></td>
      <td><xsl:value-of select="@ступінь"/></td>
      <td><xsl:value-of select="@звання"/></td>
      <td><xsl:value-of select="@звільнення"/></td>
      <td>
        <xsl:for-each select="подія">
          <div>
            <xsl:value-of select="concat(@дата, ' — ', @тип, ': ', @посада, ', ', @оклад, ' грн')"/>
          </div>
        </xsl:for-each>
      </td>
    </tr>
  </xsl:template>
</xsl:stylesheet>
