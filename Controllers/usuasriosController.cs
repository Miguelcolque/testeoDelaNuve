using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using eliminar2.Data;
using eliminar2.entidades;

namespace eliminar2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class usuasriosController : ControllerBase
    {
        private readonly eliminar2Context _context;

        public usuasriosController(eliminar2Context context)
        {
            _context = context;
        }

        // GET: api/usuasrios
        [HttpGet]
        public async Task<ActionResult<IEnumerable<usuasrio>>> Getusuasrio()
        {
            return await _context.usuasrio.ToListAsync();
        }

        // GET: api/usuasrios/5
        [HttpGet("{id}")]
        public async Task<ActionResult<usuasrio>> Getusuasrio(int id)
        {
            var usuasrio = await _context.usuasrio.FindAsync(id);

            if (usuasrio == null)
            {
                return NotFound();
            }

            return usuasrio;
        }

        // PUT: api/usuasrios/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> Putusuasrio(int id, usuasrio usuasrio)
        {
            if (id != usuasrio.id)
            {
                return BadRequest();
            }

            _context.Entry(usuasrio).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!usuasrioExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/usuasrios
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<usuasrio>> Postusuasrio(usuasrio usuasrio)
        {
            _context.usuasrio.Add(usuasrio);
            await _context.SaveChangesAsync();

            return CreatedAtAction("Getusuasrio", new { id = usuasrio.id }, usuasrio);
        }

        // DELETE: api/usuasrios/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Deleteusuasrio(int id)
        {
            var usuasrio = await _context.usuasrio.FindAsync(id);
            if (usuasrio == null)
            {
                return NotFound();
            }

            _context.usuasrio.Remove(usuasrio);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool usuasrioExists(int id)
        {
            return _context.usuasrio.Any(e => e.id == id);
        }
    }
}
