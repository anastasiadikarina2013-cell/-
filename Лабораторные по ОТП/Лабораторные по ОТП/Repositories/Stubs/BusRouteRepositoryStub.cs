using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Лабораторные_по_ОТП.Models;

namespace Лабораторные_по_ОТП.Repositories.Stubs
{
    public class BusRouteRepositoryStub : IBusRouteRepository
    {
        private readonly BindingList<BusRouteAssignment> _assignments = new BindingList<BusRouteAssignment>();
        private int _nextId = 1;

        public IEnumerable<BusRouteAssignment> GetAll() => _assignments;

        public void Add(BusRouteAssignment assignment)
        {
            var newAssignment = BusRouteAssignment.Create(assignment.BusId, assignment.RouteId);
            typeof(BusRouteAssignment).GetProperty("Id").SetValue(newAssignment, _nextId++);
            _assignments.Add(newAssignment);
        }

        public void Delete(int id)
        {
            var assignment = _assignments.FirstOrDefault(a => a.Id == id);
            if (assignment != null) _assignments.Remove(assignment);
        }
    }
}