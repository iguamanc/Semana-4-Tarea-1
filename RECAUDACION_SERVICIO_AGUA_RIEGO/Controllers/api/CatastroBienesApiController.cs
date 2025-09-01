using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RECAUDACION_SERVICIO_AGUA_RIEGO.Data;
using RECAUDACION_SERVICIO_AGUA_RIEGO.Models.Entidades;

namespace RECAUDACION_SERVICIO_AGUA_RIEGO.Controllers.api
{
    [Route("api/[controller]")]
    [ApiController]
    public class CatastroBienesApiController : ControllerBase
    {
        private readonly DatosDbContext _context;

        public CatastroBienesApiController(DatosDbContext context)
        {
            _context = context;
        }

        //GET: api/CatastroBienesApi
        public async Task<ActionResult<IEnumerable<CatastroBienesModel>>> GetCatastroBienConCliente()
        {
            var bienes = await _context.CatastroBien
                                       .Include(b => b.ClientesModel)
                                       .ToListAsync();

            return Ok(bienes);
        }

        // GET: api/CatastroBienesApi
      /*  [HttpGet]
        public async Task<ActionResult<IEnumerable<CatastroBienesModel>>> GetCatastroBien()
        {
            return await _context.CatastroBien.ToListAsync();
        } */

        // GET: api/CatastroBienesApi/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CatastroBienesModel>> GetCatastroBienesModel(int id)
        {
            // var catastroBienesModel = await _context.CatastroBien.FindAsync(id);
            var catastroBienesModel = await _context.CatastroBien
            .Include(b => b.ClientesModel)
            .FirstOrDefaultAsync(b => b.Id == id);


            if (catastroBienesModel == null)
            {
                return NotFound();
            }

            return catastroBienesModel;
        }

        // PUT: api/CatastroBienesApi/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCatastroBienesModel(int id, CatastroBienesModel catastroBienesModel)
        {
            if (id != catastroBienesModel.Id)
            {
                return BadRequest();
            }

            _context.Entry(catastroBienesModel).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CatastroBienesModelExists(id))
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

        // POST: api/CatastroBienesApi
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<CatastroBienesModel>> PostCatastroBienesModel(CatastroBienesModel catastroBienesModel)
        {
            _context.CatastroBien.Add(catastroBienesModel);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetCatastroBienesModel", new { id = catastroBienesModel.Id }, catastroBienesModel);
        }

        // DELETE: api/CatastroBienesApi/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCatastroBienesModel(int id)
        {
            var catastroBienesModel = await _context.CatastroBien.FindAsync(id);
            if (catastroBienesModel == null)
            {
                return NotFound();
            }

            _context.CatastroBien.Remove(catastroBienesModel);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CatastroBienesModelExists(int id)
        {
            return _context.CatastroBien.Any(e => e.Id == id);
        }
    }
}
