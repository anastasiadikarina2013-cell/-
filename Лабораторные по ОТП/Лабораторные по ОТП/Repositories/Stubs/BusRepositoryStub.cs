using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Лабораторные_по_ОТП.Models;

namespace Лабораторные_по_ОТП.Repositories.Stubs
{
    public class BusRepositoryStub : IBusRepository
    {
        private readonly BindingList<Bus> _buses = new BindingList<Bus>();
        private int _nextId = 1;

        public IEnumerable<Bus> GetAll() => _buses;

        public Bus GetById(int id) => _buses.FirstOrDefault(b => b.Id == id);

        public void Add(Bus bus)
        {
            var newBus = Bus.Create(bus.BoardNumber, bus.Model);
            typeof(Bus).GetProperty("Id").SetValue(newBus, _nextId++);
            _buses.Add(newBus);
        }

        public void Update(Bus bus)
        {
            var existing = GetById(bus.Id);
            if (existing != null)
            {
                _buses.Remove(existing);
                _buses.Add(bus);
            }
        }

        public void Delete(int id)
        {
            var bus = GetById(id);
            if (bus != null) _buses.Remove(bus);
        }
    }
}