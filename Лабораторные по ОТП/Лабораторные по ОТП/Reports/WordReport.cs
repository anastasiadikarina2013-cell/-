using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Serilog;
using Лабораторные_по_ОТП.Repositories;
using Лабораторные_по_ОТП.Reports.Builders;

namespace Лабораторные_по_ОТП.Reports
{
    public class WordReport
    {
        private readonly IBusRepository _busRepo;
        private readonly IRouteRepository _routeRepo;
        private readonly IEmployeeRepository _empRepo;

        public WordReport(IBusRepository busRepo, IRouteRepository routeRepo, IEmployeeRepository empRepo)
        {
            _busRepo = busRepo;
            _routeRepo = routeRepo;
            _empRepo = empRepo;
        }

        public void Generate(string filePath, bool includeBuses, bool includeRoutes, bool includeEmployees)
        {
            try
            {
                using var doc = WordprocessingDocument.Create(filePath, WordprocessingDocumentType.Document);
                var mainPart = doc.AddMainDocumentPart();
                mainPart.Document = new Document();
                var body = mainPart.Document.AppendChild(new Body());

                var builder = new WordBuilder(body);

                if (includeBuses)
                {
                    builder.AddHeading("Справочник автобусов");
                    var rows = _busRepo.GetAll()
                        .Select(b => new[] { b.BoardNumber, b.Model })
                        .Prepend(new[] { "Бортовой номер", "Модель" });
                    builder.AddTable(rows, new[] { 20, 30 });
                }

                if (includeRoutes)
                {
                    builder.AddHeading("Справочник маршрутов");
                    var rows = _routeRepo.GetAll()
                        .Select(r => new[] { r.RouteNumber, r.Name })
                        .Prepend(new[] { "Номер", "Название" });
                    builder.AddTable(rows, new[] { 20, 30 });
                }

                if (includeEmployees)
                {
                    builder.AddHeading("Справочник сотрудников");
                    var rows = _empRepo.GetAll()
                        .Select(e => new[] { e.FullName, e.Role.ToString() })
                        .Prepend(new[] { "ФИО", "Роль" });
                    builder.AddTable(rows, new[] { 30, 20 });
                }

                mainPart.Document.Save();
                Log.Information("Word-отчёт сформирован: {Path}", filePath);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Ошибка формирования Word-отчёта");
                throw;
            }
        }
    }
}