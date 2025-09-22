using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace Zadanie1.Models
{
    public class Room
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Nazwa jest wymagana")]
        [StringLength(100, ErrorMessage = "Nazwa nie może przekraczać 100 znaków")]
        [Display(Name = "Nazwa pokoju")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Wielkość jest wymagana")]
        [Range(1, 1000, ErrorMessage = "Wielkość musi być między 1 a 1000 m²")]
        [Display(Name = "Wielkość (m²)")]
        public double Size { get; set; }

        [Display(Name = "Opis")]
        public string? Description { get; set; }

        [Display(Name = "Miniatura")]
        public string? ThumbnailUrl { get; set; }

        [Required(ErrorMessage = "Szerokość geograficzna jest wymagana")]
        [Display(Name = "Szerokość geograficzna")]
        public double Latitude { get; set; }

        [Required(ErrorMessage = "Długość geograficzna jest wymagana")]
        [Display(Name = "Długość geograficzna")]
        public double Longitude { get; set; }

        [Required(ErrorMessage = "Data pomiaru jest wymagana")]
        [DataType(DataType.Date)]
        [Display(Name = "Data pomiaru")]
        public DateTime MeasurementDate { get; set; }

        [Required]
        public string UserId { get; set; }

        [ForeignKey("UserId")]
        public IdentityUser User { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
    }
}