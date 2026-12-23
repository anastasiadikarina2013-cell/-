using System;
using System.Collections.Generic;
using System.Text;
using Лабораторные_по_ОТП.Models;

namespace Лабораторные_по_ОТП.Repositories
{
    public interface IWaybillRepository
    {
        IEnumerable<Waybill> GetAll();
        void Add(Waybill waybill);
    }
}