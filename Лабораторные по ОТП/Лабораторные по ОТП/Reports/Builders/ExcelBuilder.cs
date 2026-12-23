using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace Лабораторные_по_ОТП.Reports.Builders
{
    public class ExcelBuilder
    {
        private readonly SheetData _sheetData = new SheetData();
        private uint _rowIndex = 1;

        public ExcelBuilder AddHeading(string text)
        {
            var row = new Row { RowIndex = _rowIndex++ };
            row.AppendChild(new Cell
            {
                DataType = CellValues.String,
                CellValue = new CellValue(text),
                StyleIndex = 1
            });
            _sheetData.AppendChild(row);
            return this;
        }

        public ExcelBuilder AddTable(IEnumerable<string[]> rows, string[] headers, bool addTotal = false, string[]? totalRow = null)
        {
            var headerRow = new Row { RowIndex = _rowIndex++ };
            foreach (var h in headers)
                headerRow.AppendChild(new Cell { DataType = CellValues.String, CellValue = new CellValue(h), StyleIndex = 1 });
            _sheetData.AppendChild(headerRow);

            foreach (var row in rows)
            {
                var r = new Row { RowIndex = _rowIndex++ };
                foreach (var val in row)
                    r.AppendChild(new Cell { DataType = CellValues.String, CellValue = new CellValue(val) });
                _sheetData.AppendChild(r);
            }

            if (addTotal && totalRow != null)
            {
                var r = new Row { RowIndex = _rowIndex++ };
                foreach (var val in totalRow)
                    r.AppendChild(new Cell { DataType = CellValues.String, CellValue = new CellValue(val), StyleIndex = 1 });
                _sheetData.AppendChild(r);
            }
            return this;
        }

        public void Save(string filePath)
        {
            using var doc = SpreadsheetDocument.Create(filePath, SpreadsheetDocumentType.Workbook);
            var wbPart = doc.AddWorkbookPart();
            wbPart.Workbook = new Workbook();
            var wsPart = wbPart.AddNewPart<WorksheetPart>();
            wsPart.Worksheet = new Worksheet(_sheetData);
            var sheets = wbPart.Workbook.AppendChild(new Sheets());
            sheets.AppendChild(new Sheet { Id = wbPart.GetIdOfPart(wsPart), SheetId = 1, Name = "Отчет" });
            wbPart.Workbook.Save();
        }
    }
}