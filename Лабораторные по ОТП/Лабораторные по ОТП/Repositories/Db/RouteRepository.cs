using System.Collections.Generic;
using System.Linq;
using Лабораторные_по_ОТП.Data;
using Лабораторные_по_ОТП.Models;

namespace Лабораторные_по_ОТП.Repositories.Db
{
    public class RouteRepository : IRouteRepository
    {
        private readonly DataContext _context;

        public RouteRepository(DataContext context)
        {
            _context = context;
        }

        public IEnumerable<Route> GetAll()
        {
            Serilog.Log.Information("Получение списка маршрутов");
            return _context.Routes.ToList();
        }

        public Route GetById(int id)
        {
            Serilog.Log.Information("Получение маршрута Id={Id}", id);
            return _context.Routes.FirstOrDefault(r => r.Id == id);
        }

        public void Add(Route route)
        {
            Serilog.Log.Information("Добавление маршрута {RouteNumber}", route.RouteNumber);
            _context.Routes.Add(route);
            _context.SaveChanges();
        }

        public void Update(Route route)
        {
            Serilog.Log.Information("Обновление маршрута Id={Id}", route.Id);
            _context.Routes.Update(route);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            Serilog.Log.Information("Удаление маршрута Id={Id}", id);
            var route = _context.Routes.FirstOrDefault(r => r.Id == id);
            if (route != null)
            {
                _context.Routes.Remove(route);
                _context.SaveChanges();
            }
        }
    }
}