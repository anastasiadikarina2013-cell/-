using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace Лабораторные_по_ОТП.Reports.Builders
{
    public class WordBuilder
    {
        private readonly Body _body;

        public WordBuilder(Body body) => _body = body;

        public WordBuilder AddHeading(string text)
        {
            var paragraph = new Paragraph(new Run(new Text(text)))
            {
                ParagraphProperties = new ParagraphProperties
                {
                    Justification = new Justification { Val = JustificationValues.Center },
                    SpacingBetweenLines = new SpacingBetweenLines { After = "200" }
                }
            };
            paragraph.ParagraphProperties.AppendChild(new RunProperties(new Bold(), new FontSize { Val = "32" }));
            _body.AppendChild(paragraph);
            return this;
        }

        public WordBuilder AddText(string text)
        {
            _body.AppendChild(new Paragraph(new Run(new Text(text))));
            return this;
        }

        public WordBuilder AddTable(IEnumerable<string[]> rows, int[] widths)
        {
            var table = new Table();
            table.AppendChild(new TableProperties(new TableBorders(
                new TopBorder { Val = BorderValues.Single },
                new BottomBorder { Val = BorderValues.Single },
                new LeftBorder { Val = BorderValues.Single },
                new RightBorder { Val = BorderValues.Single },
                new InsideHorizontalBorder { Val = BorderValues.Single },
                new InsideVerticalBorder { Val = BorderValues.Single })));

            foreach (var row in rows)
            {
                var tr = new TableRow();
                for (int i = 0; i < row.Length; i++)
                {
                    var cell = new TableCell(new Paragraph(new Run(new Text(row[i]))));
                    cell.TableCellProperties = new TableCellProperties(new TableCellWidth { Type = TableWidthUnitValues.Dxa, Width = (widths[i] * 100).ToString() });
                    tr.AppendChild(cell);
                }
                table.AppendChild(tr);
            }

            _body.AppendChild(table);
            return this;
        }

        public void Save(string filePath)
        {
            using var doc = WordprocessingDocument.Create(filePath, WordprocessingDocumentType.Document);
            var mainPart = doc.AddMainDocumentPart();
            mainPart.Document = new Document(_body);
            mainPart.Document.Save();
        }
    }
}