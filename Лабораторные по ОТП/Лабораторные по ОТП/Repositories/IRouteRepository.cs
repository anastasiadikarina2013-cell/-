using System;
using System.Collections.Generic;
using System.Text;
using Лабораторные_по_ОТП.Models;

namespace Лабораторные_по_ОТП.Repositories
{
    public interface IRouteRepository
    {
        IEnumerable<Route> GetAll();
        Route GetById(int id);
        void Add(Route route);
        void Update(Route route);
        void Delete(int id);
    }
}