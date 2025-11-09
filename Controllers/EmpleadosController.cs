using Microsoft.AspNetCore.Mvc;
using SEG_BACKEND.Models;
using System;
using Microsoft.EntityFrameworkCore;

namespace SEG_BACKEND.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmpleadosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EmpleadosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/empleados
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<Empleado>>> GetEmpleados()
        {
            return await _context.Empleados.ToListAsync();
        }

        // GET: api/empleados?search=jose
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<Empleado>>> GetEmpleadosPorCampo([FromQuery] string? value)
        {
            IQueryable<Empleado> query = _context.Empleados;

            if (!string.IsNullOrWhiteSpace(value))
            {

                query = query.Where(e =>
                    e.Id.ToString().Contains(value) ||
                    e.NombreCompleto.Contains(value));
            }

            return await query.ToListAsync();
            
        }


        // GET: api/empleados/5
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<Empleado>> GetEmpleado(int id)
        {
            var empleado = await _context.Empleados.FindAsync(id);
            if (empleado == null) return NotFound();
            return empleado;
        }

        // POST: api/empleados
        [HttpPost]
        public async Task<ActionResult<Empleado>> PostEmpleado(Empleado empleado)
        {
            // Validar que el Id no exista
            if (await _context.Empleados.AnyAsync(e => e.Id == empleado.Id))
            {
                return BadRequest("Ya existe un empleado con ese Id.");
            }

            _context.Empleados.Add(empleado);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetEmpleado), new { id = empleado.Id }, empleado);
        }

        // PUT: api/empleados/5
        [HttpPut("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> PutEmpleado(int id, Empleado empleado)
        {
            if (id != empleado.Id) return BadRequest();

            _context.Entry(empleado).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/empleados/5
        [HttpDelete("{id}")]

        public async Task<IActionResult> DeleteEmpleado(int id)
        {
            var empleado = await _context.Empleados.FindAsync(id);
            if (empleado == null) return NotFound();

            _context.Empleados.Remove(empleado);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
