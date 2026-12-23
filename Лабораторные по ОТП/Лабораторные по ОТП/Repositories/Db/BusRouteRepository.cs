using System.Collections.Generic;
using System.Linq;
using Лабораторные_по_ОТП.Data;
using Лабораторные_по_ОТП.Models;

namespace Лабораторные_по_ОТП.Repositories.Db
{
    public class BusRouteRepository : IBusRouteRepository
    {
        private readonly DataContext _context;

        public BusRouteRepository(DataContext context)
        {
            _context = context;
        }

        public IEnumerable<BusRouteAssignment> GetAll()
        {
            Serilog.Log.Information("Получение списка закреплений");
            return _context.BusRouteAssignments.ToList();
        }

        public void Add(BusRouteAssignment assignment)
        {
            Serilog.Log.Information("Добавление закрепления BusId={BusId} RouteId={RouteId}", assignment.BusId, assignment.RouteId);
            using var transaction = _context.Database.BeginTransaction();
            try
            {
                _context.BusRouteAssignments.Add(assignment);
                _context.SaveChanges();
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public void Delete(int id)
        {
            Serilog.Log.Information("Удаление закрепления Id={Id}", id);
            using var transaction = _context.Database.BeginTransaction();
            try
            {
                var assignment = _context.BusRouteAssignments.FirstOrDefault(a => a.Id == id);
                if (assignment != null)
                {
                    _context.BusRouteAssignments.Remove(assignment);
                    _context.SaveChanges();
                }
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }
}