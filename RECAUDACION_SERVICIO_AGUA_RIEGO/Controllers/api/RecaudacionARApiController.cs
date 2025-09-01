using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RECAUDACION_SERVICIO_AGUA_RIEGO.Data;
using RECAUDACION_SERVICIO_AGUA_RIEGO.Models.Entidades;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace RECAUDACION_SERVICIO_AGUA_RIEGO.Controllers.api
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecaudacionARApiController : ControllerBase
    {
        private readonly DatosDbContext _context;

        public RecaudacionARApiController(DatosDbContext context)
        {
            _context = context;
        }

        // GET: api/RecaudacionARApi
        [HttpGet]
        public async Task<ActionResult<IEnumerable<RecaudacionARModel>>> GetRecaudacionServicio()
        {
            return await _context.RecaudacionServicio.ToListAsync();
        }

        // GET: api/RecaudacionARApi/5
        [HttpGet("{id}")]
        public async Task<ActionResult<RecaudacionARModel>> GetRecaudacionARModel(int id)
        {
            var recaudacionARModel = await _context.RecaudacionServicio.FindAsync(id);

            if (recaudacionARModel == null)
            {
                return NotFound();
            }

            return recaudacionARModel;
        }

        // PUT: api/RecaudacionARApi/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        /*[HttpPut("{id}")]
        public async Task<IActionResult> PutRecaudacionARModel(int id, RecaudacionARModel recaudacionARModel)
        {
            if (id != recaudacionARModel.Id)
            {
                return BadRequest();
            }

            _context.Entry(recaudacionARModel).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RecaudacionARModelExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }*/

        // PUT: api/RecaudacionARApi/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{pagoid}")]
        public async Task<IActionResult> PutPagoRecaudacionARModel(int pagoid, RecaudacionARModel recaudacionARModel)
        {
            if (pagoid != recaudacionARModel.Id)
            {
                return BadRequest("id nulos" + pagoid);
            }

            var existingEntity = await _context.RecaudacionServicio.FindAsync(pagoid);
            if (existingEntity == null)
            {
                return NotFound();
            }

            // Solo actualiza las propiedades necesarias
            existingEntity.Estado = "P";
            existingEntity.Update_At = DateTime.Now;
            // Agrega aquí otras propiedades que sí deseas modificar

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RecaudacionARModelExists(pagoid))
                {
                    return NotFound();
                }
                else if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: RecaudacionAR/ConfirmarPago/5
        // Para proteger contra ataques de sobrepublicación, habilita las propiedades específicas que deseas enlazar.
        // Más detalles en http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost("ConfirmarPago")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarPago(int id, [Bind("Id")] RecaudacionARModel recaudacionARModel)
        {
            if (id != recaudacionARModel.Id)
            {
                return BadRequest("El ID proporcionado no coincide con el modelo."); // Más claro que NotFound
            }

            var existingEntity = await _context.RecaudacionServicio.FindAsync(id);
            if (existingEntity == null)
            {
                return NotFound($"No se encontró la entidad con ID {id}.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState); // Devuelve errores de validación si los hay
            }

            try
            {
                // Actualiza solo las propiedades necesarias
                existingEntity.Estado = "P"; // Estado confirmado
                existingEntity.Update_At = DateTime.Now;

                await _context.SaveChangesAsync();

                return Ok(existingEntity); // Devuelve la entidad actualizada
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!RecaudacionARModelExists(recaudacionARModel.Id))
                {
                    return NotFound($"La entidad con ID {recaudacionARModel.Id} ya no existe.");
                }

                throw; // Re-lanza la excepción si no es por eliminación
            }
        }

        // POST: api/RecaudacionARApi
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<RecaudacionARModel>> PostRecaudacionARModel(RecaudacionARModel recaudacionARModel)
        {
            _context.RecaudacionServicio.Add(recaudacionARModel);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetRecaudacionARModel", new { id = recaudacionARModel.Id }, recaudacionARModel);
        }

        // DELETE: api/RecaudacionARApi/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRecaudacionARModel(int id)
        {
            var recaudacionARModel = await _context.RecaudacionServicio.FindAsync(id);
            if (recaudacionARModel == null)
            {
                return NotFound();
            }

            _context.RecaudacionServicio.Remove(recaudacionARModel);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool RecaudacionARModelExists(int id)
        {
            return _context.RecaudacionServicio.Any(e => e.Id == id);
        }
    }
}
