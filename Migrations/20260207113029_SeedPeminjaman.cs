using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations
{
    /// <inheritdoc />
    public partial class SeedPeminjaman : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Peminjaman",
                columns: new[] { "Id", "CreatedAt", "NamaPeminjam", "Ruangan", "Status", "Tanggal", "WaktuMulai", "WaktuSelesai" },
                values: new object[] { 2, new DateTime(2026, 2, 7, 18, 30, 29, 377, DateTimeKind.Local).AddTicks(7822), "Arul", "Lab Jaringan", "Menunggu", new DateTime(2026, 2, 7, 0, 0, 0, 0, DateTimeKind.Local), new TimeSpan(0, 9, 0, 0, 0), new TimeSpan(0, 11, 0, 0, 0) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Peminjaman",
                keyColumn: "Id",
                keyValue: 2);
        }
    }
}
