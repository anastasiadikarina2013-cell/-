using System;
using System.Collections.Generic;
using System.Text;
using Лабораторные_по_ОТП.Models;

namespace Лабораторные_по_ОТП.Repositories
{
    public interface IBusRepository
    {
        IEnumerable<Bus> GetAll();
        Bus GetById(int id);
        void Add(Bus bus);
        void Update(Bus bus);
        void Delete(int id);
    }
}