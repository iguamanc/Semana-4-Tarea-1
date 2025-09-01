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
    public class RecaudacionARController : Controller
    {
        private readonly DatosDbContext _context;

        public RecaudacionARController(DatosDbContext context)
        {
            _context = context;
        }

        // GET: RecaudacionAR
        public async Task<IActionResult> Index()
        {
            var datosDbContext = _context.RecaudacionServicio.Include(r => r.CatastroBienesModel);
            return View(await datosDbContext.ToListAsync());
        }

        // GET: RecaudacionAR/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recaudacionARModel = await _context.RecaudacionServicio
                .Include(r => r.CatastroBienesModel)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (recaudacionARModel == null)
            {
                return NotFound();
            }

            return View(recaudacionARModel);
        }

        // GET: RecaudacionAR/Create
        public IActionResult Create()
        {
            ViewData["CatastroBienesModelId"] = new SelectList(_context.CatastroBien, "Id", "Id");
            return View();
        }

        // POST: RecaudacionAR/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CatastroBienesModelId,Mes,Anio,Precio,Cantidad,Monto,Estado,Id,Create_At,Update_At,isDelete")] RecaudacionARModel recaudacionARModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(recaudacionARModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CatastroBienesModelId"] = new SelectList(_context.CatastroBien, "Id", "Id", recaudacionARModel.CatastroBienesModelId);
            return View(recaudacionARModel);
        }

        // GET: RecaudacionAR/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recaudacionARModel = await _context.RecaudacionServicio.FindAsync(id);
            if (recaudacionARModel == null)
            {
                return NotFound();
            }
            ViewData["CatastroBienesModelId"] = new SelectList(_context.CatastroBien, "Id", "Id", recaudacionARModel.CatastroBienesModelId);
            return View(recaudacionARModel);
        }

        // POST: RecaudacionAR/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CatastroBienesModelId,Mes,Anio,Precio,Cantidad,Monto,Estado,Id,Create_At,Update_At,isDelete")] RecaudacionARModel recaudacionARModel)
        {
            if (id != recaudacionARModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(recaudacionARModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RecaudacionARModelExists(recaudacionARModel.Id))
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
            ViewData["CatastroBienesModelId"] = new SelectList(_context.CatastroBien, "Id", "Id", recaudacionARModel.CatastroBienesModelId);
            return View(recaudacionARModel);
        }

        // GET: RecaudacionAR/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var recaudacionARModel = await _context.RecaudacionServicio
                .Include(r => r.CatastroBienesModel)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (recaudacionARModel == null)
            {
                return NotFound();
            }

            return View(recaudacionARModel);
        }

        // POST: RecaudacionAR/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var recaudacionARModel = await _context.RecaudacionServicio.FindAsync(id);
            if (recaudacionARModel != null)
            {
                _context.RecaudacionServicio.Remove(recaudacionARModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RecaudacionARModelExists(int id)
        {
            return _context.RecaudacionServicio.Any(e => e.Id == id);
        }
    }
}
