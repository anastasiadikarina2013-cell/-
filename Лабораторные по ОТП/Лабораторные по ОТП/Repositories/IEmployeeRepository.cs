using System;
using System.Collections.Generic;
using System.Text;
using Лабораторные_по_ОТП.Models;

namespace Лабораторные_по_ОТП.Repositories
{
    public interface IEmployeeRepository
    {
        IEnumerable<Employee> GetAll();
        Employee GetById(int id);
        void Add(Employee employee);
        void Update(Employee employee);
        void Delete(int id);
    }
}