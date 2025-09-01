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
    public class CatalogoServiciosController : Controller
    {
        private readonly DatosDbContext _context;

        public CatalogoServiciosController(DatosDbContext context)
        {
            _context = context;
        }

        // GET: CatalogoServicios
        public async Task<IActionResult> Index()
        {
            return View(await _context.CatalogoServicios.ToListAsync());
        }

        // GET: CatalogoServicios/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var catalogoServiciosModel = await _context.CatalogoServicios
                .FirstOrDefaultAsync(m => m.Id == id);
            if (catalogoServiciosModel == null)
            {
                return NotFound();
            }

            return View(catalogoServiciosModel);
        }

        // GET: CatalogoServicios/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CatalogoServicios/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nombres,UnidadMedida,Precio,ZonaGeografica,Id,Create_At,Update_At,isDelete")] CatalogoServiciosModel catalogoServiciosModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(catalogoServiciosModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(catalogoServiciosModel);
        }

        // GET: CatalogoServicios/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var catalogoServiciosModel = await _context.CatalogoServicios.FindAsync(id);
            if (catalogoServiciosModel == null)
            {
                return NotFound();
            }
            return View(catalogoServiciosModel);
        }

        // POST: CatalogoServicios/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Nombres,UnidadMedida,Precio,ZonaGeografica,Id,Create_At,Update_At,isDelete")] CatalogoServiciosModel catalogoServiciosModel)
        {
            if (id != catalogoServiciosModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(catalogoServiciosModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CatalogoServiciosModelExists(catalogoServiciosModel.Id))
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
            return View(catalogoServiciosModel);
        }

        // GET: CatalogoServicios/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var catalogoServiciosModel = await _context.CatalogoServicios
                .FirstOrDefaultAsync(m => m.Id == id);
            if (catalogoServiciosModel == null)
            {
                return NotFound();
            }

            return View(catalogoServiciosModel);
        }

        // POST: CatalogoServicios/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var catalogoServiciosModel = await _context.CatalogoServicios.FindAsync(id);
            if (catalogoServiciosModel != null)
            {
                _context.CatalogoServicios.Remove(catalogoServiciosModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CatalogoServiciosModelExists(int id)
        {
            return _context.CatalogoServicios.Any(e => e.Id == id);
        }
    }
}
