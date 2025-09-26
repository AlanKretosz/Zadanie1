using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Zadanie1.Models
{
    public class RoomFile
    {
        public int Id { get; set; }

        [Required]
        public int RoomId { get; set; }

        [Required]
        [StringLength(255)]
        public string FileName { get; set; } = string.Empty;

        [Required]
        [StringLength(1024)]
        public string FilePath { get; set; } = string.Empty; 

        [StringLength(255)]
        public string? ContentType { get; set; }

        public long Size { get; set; }

        [ForeignKey("RoomId")]
        public virtual Room Room { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
