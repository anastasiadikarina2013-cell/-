using System.Collections.Generic;
using System.Linq;
using Лабораторные_по_ОТП.Data;
using Лабораторные_по_ОТП.Models;

namespace Лабораторные_по_ОТП.Repositories.Db
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly DataContext _context;

        public EmployeeRepository(DataContext context)
        {
            _context = context;
        }

        public IEnumerable<Employee> GetAll()
        {
            Serilog.Log.Information("Получение списка сотрудников");
            return _context.Employees.ToList();
        }

        public Employee GetById(int id)
        {
            Serilog.Log.Information("Получение сотрудника Id={Id}", id);
            return _context.Employees.FirstOrDefault(e => e.Id == id);
        }

        public void Add(Employee employee)
        {
            Serilog.Log.Information("Добавление сотрудника {FullName}", employee.FullName);
            _context.Employees.Add(employee);
            _context.SaveChanges();
        }

        public void Update(Employee employee)
        {
            Serilog.Log.Information("Обновление сотрудника Id={Id}", employee.Id);
            _context.Employees.Update(employee);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            Serilog.Log.Information("Удаление сотрудника Id={Id}", id);
            var emp = _context.Employees.FirstOrDefault(e => e.Id == id);
            if (emp != null)
            {
                _context.Employees.Remove(emp);
                _context.SaveChanges();
            }
        }
    }
}