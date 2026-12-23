using Serilog;
using Лабораторные_по_ОТП.Repositories;
using Лабораторные_по_ОТП.Reports.Builders;

namespace Лабораторные_по_ОТП.Reports
{
    public class PdfReport
    {
        private readonly IWaybillRepository _waybillRepo;

        public PdfReport(IWaybillRepository waybillRepo) => _waybillRepo = waybillRepo;

        public void Generate(string filePath, DateTime date)
        {
            try
            {
                var waybills = _waybillRepo.GetAll()
                    .Where(w => w.Date.Date == date.Date)
                    .ToList();

                var grouped = waybills
                    .GroupBy(w => w.RouteId.ToString())
                    .ToDictionary(g => "Маршрут " + g.Key, g => (double)g.Count());

                var builder = new PdfBuilder();
                builder.AddHeading($"Путевые листы на {date:dd.MM.yyyy}");
                builder.AddText($"Всего записей: {waybills.Count}");
                builder.AddPieChart("Распределение по маршрутам", grouped);
                builder.Save(filePath);

                Log.Information("PDF-отчёт сформирован: {Path}", filePath);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Ошибка формирования PDF-отчёта");
                throw;
            }
        }
    }
}