using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RECAUDACION_SERVICIO_AGUA_RIEGO.Data;
using RECAUDACION_SERVICIO_AGUA_RIEGO.Models.Entidades;

namespace RECAUDACION_SERVICIO_AGUA_RIEGO.Controllers
{
    public class CatastroBienesController : Controller
    {
        private readonly DatosDbContext _context;

        public CatastroBienesController(DatosDbContext context)
        {
            _context = context;
        }

        // GET: CatastroBienes
        public async Task<IActionResult> Index()
        {
            var datosDbContext = _context.CatastroBien.Include(c => c.CatalogoServiciosModel).Include(c => c.ClientesModel);
            return View(await datosDbContext.ToListAsync());
        }

        // GET: CatastroBienes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var catastroBienesModel = await _context.CatastroBien
                .Include(c => c.CatalogoServiciosModel)
                .Include(c => c.ClientesModel)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (catastroBienesModel == null)
            {
                return NotFound();
            }

            return View(catastroBienesModel);
        }

        // GET: CatastroBienes/Create
        public IActionResult Create()
        {
            ViewData["CatalogoServiciosId"] = new SelectList(_context.CatalogoServicios, "Id", "Nombres");
            ViewData["ClientesModelId"] = new SelectList(_context.Clientes, "Id", "Cedula_RUC");
            return View();
        }

        // POST: CatastroBienes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ClientesModelId,Metros2,Ubicacion,CatalogoServiciosId,Id,Create_At,Update_At,isDelete")] CatastroBienesModel catastroBienesModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(catastroBienesModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CatalogoServiciosId"] = new SelectList(_context.CatalogoServicios, "Id", "Nombres", catastroBienesModel.CatalogoServiciosId);
            ViewData["ClientesModelId"] = new SelectList(_context.Clientes, "Id", "Cedula_RUC", catastroBienesModel.ClientesModelId);
            return View(catastroBienesModel);
        }

        // GET: CatastroBienes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var catastroBienesModel = await _context.CatastroBien.FindAsync(id);
            if (catastroBienesModel == null)
            {
                return NotFound();
            }
            ViewData["CatalogoServiciosId"] = new SelectList(_context.CatalogoServicios, "Id", "Nombres", catastroBienesModel.CatalogoServiciosId);
            ViewData["ClientesModelId"] = new SelectList(_context.Clientes, "Id", "Cedula_RUC", catastroBienesModel.ClientesModelId);
            return View(catastroBienesModel);
        }

        // POST: CatastroBienes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ClientesModelId,Metros2,Ubicacion,CatalogoServiciosId,Id,Create_At,Update_At,isDelete")] CatastroBienesModel catastroBienesModel)
        {
            if (id != catastroBienesModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(catastroBienesModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CatastroBienesModelExists(catastroBienesModel.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["CatalogoServiciosId"] = new SelectList(_context.CatalogoServicios, "Id", "Nombres", catastroBienesModel.CatalogoServiciosId);
            ViewData["ClientesModelId"] = new SelectList(_context.Clientes, "Id", "Cedula_RUC", catastroBienesModel.ClientesModelId);
            return View(catastroBienesModel);
        }

        // GET: CatastroBienes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var catastroBienesModel = await _context.CatastroBien
                .Include(c => c.CatalogoServiciosModel)
                .Include(c => c.ClientesModel)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (catastroBienesModel == null)
            {
                return NotFound();
            }

            return View(catastroBienesModel);
        }

        // POST: CatastroBienes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var catastroBienesModel = await _context.CatastroBien.FindAsync(id);
            if (catastroBienesModel != null)
            {
                _context.CatastroBien.Remove(catastroBienesModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CatastroBienesModelExists(int id)
        {
            return _context.CatastroBien.Any(e => e.Id == id);
        }
    }
}
