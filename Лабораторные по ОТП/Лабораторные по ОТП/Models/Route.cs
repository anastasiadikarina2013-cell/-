using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Лабораторные_по_ОТП.Models
{
    [Table("routes")]
    public class Route
    {
        [Key]
        [Column("id")]
        public int Id { get; internal set; }

        [Required]
        [Column("route_number")]
        [MaxLength(50)]
        public string RouteNumber { get; internal set; } = string.Empty;

        [Column("name")]
        [MaxLength(200)]
        public string Name { get; internal set; } = string.Empty;

        protected Route() { }

        public static Route Create(string routeNumber, string name)
        {
            if (string.IsNullOrWhiteSpace(routeNumber))
                throw new ArgumentException("Номер маршрута не может быть пустым.");

            return new Route { RouteNumber = routeNumber, Name = name };
        }
    }
}