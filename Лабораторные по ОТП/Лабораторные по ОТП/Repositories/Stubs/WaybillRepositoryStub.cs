using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Лабораторные_по_ОТП.Models;

namespace Лабораторные_по_ОТП.Repositories.Stubs
{
    public class WaybillRepositoryStub : IWaybillRepository
    {
        private readonly BindingList<Waybill> _waybills = new BindingList<Waybill>();
        private int _nextId = 1;

        public IEnumerable<Waybill> GetAll() => _waybills;

        public void Add(Waybill waybill)
        {
            var newWaybill = Waybill.Create(waybill.BusId, waybill.RouteId, waybill.DriverId, waybill.Date, waybill.Shift);
            typeof(Waybill).GetProperty("Id").SetValue(newWaybill, _nextId++);
            _waybills.Add(newWaybill);
        }
    }
}