using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Лабораторные_по_ОТП.Enums;

namespace Лабораторные_по_ОТП.Models
{
    [Table("employees")]
    public class Employee
    {
        [Key]
        [Column("id")]
        public int Id { get; internal set; }

        [Required]
        [Column("full_name")]
        [MaxLength(200)]
        public string FullName { get; internal set; } = string.Empty;

        [Column("role")]
        public EmployeeRole Role { get; internal set; }

        protected Employee() { }

        public static Employee Create(string fullName, EmployeeRole role)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException("ФИО не может быть пустым.");

            return new Employee { FullName = fullName, Role = role };
        }
    }
}