using System.Collections.Generic;
using System.Linq;
using Microsoft.Extensions.Logging;
using Лабораторные_по_ОТП.Data;
using Лабораторные_по_ОТП.Models;

namespace Лабораторные_по_ОТП.Repositories.Db
{
    public class BusRepository : IBusRepository
    {
        private readonly DataContext _context;

        public BusRepository(DataContext context)
        {
            _context = context;
        }

        public IEnumerable<Bus> GetAll()
        {
            Serilog.Log.Information("Получение списка автобусов");
            return _context.Buses.ToList();
        }

        public Bus GetById(int id)
        {
            Serilog.Log.Information("Получение автобуса Id={Id}", id);
            return _context.Buses.FirstOrDefault(b => b.Id == id);
        }

        public void Add(Bus bus)
        {
            Serilog.Log.Information("Добавление автобуса {BoardNumber}", bus.BoardNumber);
            _context.Buses.Add(bus);
            _context.SaveChanges();
        }

        public void Update(Bus bus)
        {
            Serilog.Log.Information("Обновление автобуса Id={Id}", bus.Id);
            _context.Buses.Update(bus);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            Serilog.Log.Information("Удаление автобуса Id={Id}", id);
            var bus = _context.Buses.FirstOrDefault(b => b.Id == id);
            if (bus != null)
            {
                _context.Buses.Remove(bus);
                _context.SaveChanges();
            }
        }
    }
}