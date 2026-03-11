using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Jarmukolcsonzo.API.Data;
using Jarmukolcsonzo.Shared.Models;

namespace Jarmukolcsonzo.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UgyfelekController : ControllerBase
    {
        private readonly JKContext _context;

        public UgyfelekController(JKContext context)
        {
            _context = context;
        }

        // GET: api/Ugyfelek
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Ugyfel>>> Getugyfelek()
        {
            return await _context.ugyfelek.ToListAsync();
        }

        // GET: api/Ugyfelek/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Ugyfel>> GetUgyfel(int id)
        {
            var ugyfel = await _context.ugyfelek.FindAsync(id);

            if (ugyfel == null)
            {
                return NotFound();
            }

            return ugyfel;
        }

        // PUT: api/Ugyfelek/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutUgyfel(int id, Ugyfel ugyfel)
        {
            if (id != ugyfel.id)
            {
                return BadRequest();
            }

            _context.Entry(ugyfel).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!UgyfelExists(id))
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

        // POST: api/Ugyfelek
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Ugyfel>> PostUgyfel(Ugyfel ugyfel)
        {
            _context.ugyfelek.Add(ugyfel);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetUgyfel", new { id = ugyfel.id }, ugyfel);
        }

        // DELETE: api/Ugyfelek/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUgyfel(int id)
        {
            var ugyfel = await _context.ugyfelek.FindAsync(id);
            if (ugyfel == null)
            {
                return NotFound();
            }

            _context.ugyfelek.Remove(ugyfel);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool UgyfelExists(int id)
        {
            return _context.ugyfelek.Any(e => e.id == id);
        }
    }
}
