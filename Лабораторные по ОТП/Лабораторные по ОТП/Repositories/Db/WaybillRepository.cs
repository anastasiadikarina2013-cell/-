using System.Collections.Generic;
using System.Linq;
using Лабораторные_по_ОТП.Data;
using Лабораторные_по_ОТП.Models;

namespace Лабораторные_по_ОТП.Repositories.Db
{
    public class WaybillRepository : IWaybillRepository
    {
        private readonly DataContext _context;

        public WaybillRepository(DataContext context)
        {
            _context = context;
        }

        public IEnumerable<Waybill> GetAll()
        {
            Serilog.Log.Information("Получение списка путевых листов");
            return _context.Waybills.ToList();
        }

        public void Add(Waybill waybill)
        {
            Serilog.Log.Information("Добавление путевого листа для автобуса {BusId}", waybill.BusId);
            _context.Waybills.Add(waybill);
            _context.SaveChanges();
        }
    }
}
