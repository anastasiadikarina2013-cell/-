using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Лабораторные_по_ОТП.Enums;

namespace Лабораторные_по_ОТП.Models
{
    [Table("waybills")]
    public class Waybill
    {
        [Key]
        [Column("id")]
        public int Id { get; internal set; }

        [Column("bus_id")]
        public int BusId { get; internal set; }

        [Column("route_id")]
        public int RouteId { get; internal set; }

        [Column("driver_id")]
        public int DriverId { get; internal set; }

        [Column("date")]
        public DateTime Date { get; internal set; }

        [Column("shift")]
        public WorkShift Shift { get; internal set; }

        protected Waybill() { }

        public static Waybill Create(int busId, int routeId, int driverId, DateTime date, WorkShift shift)
        {
            if (date == default)
                throw new ArgumentException("Дата должна быть указана.");

            return new Waybill { BusId = busId, RouteId = routeId, DriverId = driverId, Date = date, Shift = shift };
        }
    }
}