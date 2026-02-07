using Microsoft.EntityFrameworkCore;
using Backend.Models;

namespace Backend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Peminjaman> Peminjaman { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Peminjaman>().HasData(
                new Peminjaman
                {
                    Id = 2,
                    NamaPeminjam = "Arul",
                    Ruangan = "Lab Jaringan",
                    Tanggal = DateTime.Today,
                    WaktuMulai = new TimeSpan(9, 0, 0),
                    WaktuSelesai = new TimeSpan(11, 0, 0),
                    Status = "Menunggu"
                }
            );
        }
    }
}
