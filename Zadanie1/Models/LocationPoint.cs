using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Zadanie1.Models
{
    public class LocationPoint
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Szerokość geograficzna")]
        public double Latitude { get; set; }

        [Required]
        [Display(Name = "Długość geograficzna")]
        public double Longitude { get; set; }

        [Display(Name = "Data pomiaru")]
        [DataType(DataType.Date)]
        public DateTime? MeasurementDate { get; set; }

        [Display(Name = "Data utworzenia")]
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [Display(Name = "Data aktualizacji")]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;

        public int RoomId { get; set; }
        
        [ForeignKey("RoomId")]
        public Room? Room { get; set; }
    }
}