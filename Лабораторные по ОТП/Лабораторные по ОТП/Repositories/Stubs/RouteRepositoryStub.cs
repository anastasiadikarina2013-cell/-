using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Лабораторные_по_ОТП.Models;

namespace Лабораторные_по_ОТП.Repositories.Stubs
{
    public class RouteRepositoryStub : IRouteRepository
    {
        private readonly BindingList<Route> _routes = new BindingList<Route>();
        private int _nextId = 1;

        public IEnumerable<Route> GetAll() => _routes;

        public Route GetById(int id) => _routes.FirstOrDefault(r => r.Id == id);

        public void Add(Route route)
        {
            var newRoute = Route.Create(route.RouteNumber, route.Name);
            typeof(Route).GetProperty("Id").SetValue(newRoute, _nextId++);
            _routes.Add(newRoute);
        }

        public void Update(Route route)
        {
            var existing = GetById(route.Id);
            if (existing != null)
            {
                _routes.Remove(existing);
                _routes.Add(route);
            }
        }

        public void Delete(int id)
        {
            var route = GetById(id);
            if (route != null) _routes.Remove(route);
        }
    }
}