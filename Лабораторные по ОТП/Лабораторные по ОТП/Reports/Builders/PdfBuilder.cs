using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.Rendering;
using System.Collections.Generic;
using System.Linq;

namespace Лабораторные_по_ОТП.Reports.Builders
{
    public class PdfBuilder
    {
        private readonly Document _doc = new Document();

        public PdfBuilder AddHeading(string text)
        {
            var section = _doc.AddSection();
            var p = section.AddParagraph(text);
            p.Format.Font.Bold = true;
            p.Format.Font.Size = 16;
            p.Format.Alignment = ParagraphAlignment.Center;
            return this;
        }

        public PdfBuilder AddText(string text)
        {
            _doc.LastSection.AddParagraph(text);
            return this;
        }

        public PdfBuilder AddPieChart(string title, Dictionary<string, double> values)
        {
            var titleParagraph = _doc.LastSection.AddParagraph(title);
            titleParagraph.Format.Font.Bold = true;
            titleParagraph.Format.Alignment = ParagraphAlignment.Center;

            var chart = _doc.LastSection.AddChart(ChartType.Pie2D);
            chart.Width = Unit.FromCentimeter(14);
            chart.Height = Unit.FromCentimeter(10);

            var series = chart.SeriesCollection.AddSeries();
            series.Add(values.Values.ToArray());

            var xSeries = chart.XValues.AddXSeries();
            xSeries.Add(values.Keys.ToArray());

            chart.DataLabel.Type = DataLabelType.Percent;
            chart.DataLabel.Position = DataLabelPosition.OutsideEnd;

            return this;
        }

        public void Save(string filePath)
        {
            var renderer = new PdfDocumentRenderer();
            renderer.Document = _doc;
            renderer.RenderDocument();
            renderer.PdfDocument.Save(filePath);
        }
    }
}