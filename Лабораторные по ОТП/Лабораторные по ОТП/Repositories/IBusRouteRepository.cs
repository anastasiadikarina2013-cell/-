using System;
using System.Collections.Generic;
using System.Text;
using Лабораторные_по_ОТП.Models;

namespace Лабораторные_по_ОТП.Repositories
{
    public interface IBusRouteRepository
    {
        IEnumerable<BusRouteAssignment> GetAll();
        void Add(BusRouteAssignment assignment);
        void Delete(int id);
    }
}
