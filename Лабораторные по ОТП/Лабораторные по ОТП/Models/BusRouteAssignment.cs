using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Лабораторные_по_ОТП.Models
{
    [Table("bus_route_assignments")]
    public class BusRouteAssignment
    {
        [Key]
        [Column("id")]
        public int Id { get; internal set; }

        [Column("bus_id")]
        public int BusId { get; internal set; }

        [Column("route_id")]
        public int RouteId { get; internal set; }

        protected BusRouteAssignment() { }

        public static BusRouteAssignment Create(int busId, int routeId)
        {
            return new BusRouteAssignment { BusId = busId, RouteId = routeId };
        }
    }
}