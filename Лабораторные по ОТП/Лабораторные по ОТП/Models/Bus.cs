using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Лабораторные_по_ОТП.Models
{
    [Table("buses")]
    public class Bus
    {
        [Key]
        [Column("id")]
        public int Id { get; internal set; }

        [Required]
        [Column("board_number")]
        [MaxLength(50)]
        public string BoardNumber { get; internal set; } = string.Empty;

        [Required]
        [Column("model")]
        [MaxLength(100)]
        public string Model { get; internal set; } = string.Empty;

        protected Bus() { }

        public static Bus Create(string boardNumber, string model)
        {
            if (string.IsNullOrWhiteSpace(boardNumber))
                throw new ArgumentException("Бортовой номер не может быть пустым.");
            if (string.IsNullOrWhiteSpace(model))
                throw new ArgumentException("Модель не может быть пустой.");

            return new Bus { BoardNumber = boardNumber, Model = model };
        }
    }
}