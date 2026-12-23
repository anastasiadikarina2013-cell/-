using Serilog;
using Лабораторные_по_ОТП.Repositories;
using Лабораторные_по_ОТП.Reports.Builders;

namespace Лабораторные_по_ОТП.Reports
{
    public class ExcelReport
    {
        private readonly IWaybillRepository _waybillRepo;
        private readonly IBusRepository _busRepo;

        public ExcelReport(IWaybillRepository waybillRepo, IBusRepository busRepo)
        {
            _waybillRepo = waybillRepo;
            _busRepo = busRepo;
        }

        public void Generate(string filePath, DateTime from, DateTime to)
        {
            try
            {
                var waybills = _waybillRepo.GetAll()
                    .Where(w => w.Date.Date >= from.Date && w.Date.Date <= to.Date)
                    .ToList();

                var buses = _busRepo.GetAll().ToDictionary(b => b.Id, b => b.BoardNumber);

                var headers = new[] { "Дата", "Автобус", "Маршрут", "Водитель" };
                var rows = waybills.Select(w => new[]
                {
                    w.Date.ToString("dd.MM.yyyy"),
                    buses.TryGetValue(w.BusId, out var bn) ? bn : w.BusId.ToString(),
                    w.RouteId.ToString(),
                    w.DriverId.ToString()
                });

                var totalRow = new[] { "Итого", waybills.Count.ToString(), "", "" };

                var builder = new ExcelBuilder();
                builder.AddHeading($"Путевые листы за {from:dd.MM.yyyy} – {to:dd.MM.yyyy}");
                builder.AddTable(rows, headers, true, totalRow);
                builder.Save(filePath);

                Log.Information("Excel-отчёт сформирован: {Path}", filePath);
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Ошибка формирования Excel-отчёта");
                throw;
            }
        }
    }
}