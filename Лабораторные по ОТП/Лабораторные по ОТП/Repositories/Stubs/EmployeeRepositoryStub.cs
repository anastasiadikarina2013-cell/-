using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Лабораторные_по_ОТП.Models;

namespace Лабораторные_по_ОТП.Repositories.Stubs
{
    public class EmployeeRepositoryStub : IEmployeeRepository
    {
        private readonly BindingList<Employee> _employees = new BindingList<Employee>();
        private int _nextId = 1;

        public IEnumerable<Employee> GetAll() => _employees;

        public Employee GetById(int id) => _employees.FirstOrDefault(e => e.Id == id);

        public void Add(Employee employee)
        {
            var newEmp = Employee.Create(employee.FullName, employee.Role);
            typeof(Employee).GetProperty("Id").SetValue(newEmp, _nextId++);
            _employees.Add(newEmp);
        }

        public void Update(Employee employee)
        {
            var existing = GetById(employee.Id);
            if (existing != null)
            {
                _employees.Remove(existing);
                _employees.Add(employee);
            }
        }

        public void Delete(int id)
        {
            var emp = GetById(id);
            if (emp != null) _employees.Remove(emp);
        }
    }
}