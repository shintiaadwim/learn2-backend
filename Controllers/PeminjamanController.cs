using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Backend.Data;
using Backend.Models;

namespace Backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PeminjamanController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PeminjamanController(AppDbContext context)
        {
            _context = context;
        }

        // ===============================
        // GET: api/peminjaman
        // ===============================
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Peminjaman>>> GetAll()
        {
            var data = await _context.Peminjaman
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return Ok(data);
        }

        // ===============================
        // GET: api/peminjaman/{id}
        // ===============================
        [HttpGet("{id}")]
        public async Task<ActionResult<Peminjaman>> GetById(int id)
        {
            var peminjaman = await _context.Peminjaman.FindAsync(id);

            if (peminjaman == null)
            {
                return NotFound(new { message = "Data peminjaman tidak ditemukan" });
            }

            return Ok(peminjaman);
        }

        // ===============================
        // POST: api/peminjaman
        // ===============================
        [HttpPost]
        public async Task<ActionResult<Peminjaman>> Create(Peminjaman peminjaman)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _context.Peminjaman.Add(peminjaman);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = peminjaman.Id }, peminjaman);
        }

        // ===============================
        // PUT: api/peminjaman/{id}
        // ===============================
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Peminjaman peminjaman)
        {
            if (id != peminjaman.Id)
            {
                return BadRequest(new { message = "ID tidak cocok" });
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _context.Entry(peminjaman).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Peminjaman.Any(p => p.Id == id))
                {
                    return NotFound(new { message = "Data peminjaman tidak ditemukan" });
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // ===============================
        // DELETE: api/peminjaman/{id}
        // ===============================
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var peminjaman = await _context.Peminjaman.FindAsync(id);

            if (peminjaman == null)
            {
                return NotFound(new { message = "Data peminjaman tidak ditemukan" });
            }

            _context.Peminjaman.Remove(peminjaman);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Data peminjaman berhasil dihapus" });
        }
    }
}
