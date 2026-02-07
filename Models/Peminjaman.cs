using System;
using System.ComponentModel.DataAnnotations;

namespace Backend.Models
{
    public class Peminjaman
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string NamaPeminjam { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Ruangan { get; set; } = string.Empty;

        [Required]
        public DateTime Tanggal { get; set; }

        [Required]
        public TimeSpan WaktuMulai { get; set; }

        [Required]
        public TimeSpan WaktuSelesai { get; set; }

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = "Menunggu";

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
