using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Biblioteca.Data;
using Biblioteca.Models;

namespace Biblioteca.Controllers
{
    public class EjemplarController : Controller
    {
        private readonly AppDbContext _context;

        public EjemplarController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Ejemplar
        public async Task<IActionResult> Index()
        {
            var ejemplares = await _context.Ejemplares
                .AsNoTracking()
                .ToListAsync();

            var librosLookup = await _context.Libros
                .AsNoTracking()
                .ToDictionaryAsync(l => l.Id, l => l.Titulo);

            ViewBag.LibrosLookup = librosLookup;
            return View(ejemplares);
        }

        // GET: Ejemplar/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ejemplarModel = await _context.Ejemplares
                .FirstOrDefaultAsync(m => m.Id == id);
            if (ejemplarModel == null)
            {
                return NotFound();
            }

            return View(ejemplarModel);
        }


        private async Task LlenarLibrosSelectList(int? seleccionado = null)
        {
            var libros = await _context.Libros
                .AsNoTracking()
                .OrderBy(l => l.Titulo)
                .ToListAsync();

            ViewData["LibroId"] = new SelectList(libros, "Id", "Titulo", seleccionado);
        }

        // GET: Ejemplar/Create
        public async Task<IActionResult> Create()
        {
            await LlenarLibrosSelectList();
            return View();
        }

        // POST: Ejemplar/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EjemplarModel ejemplar)
        {
            if (!ModelState.IsValid)
            {
                await LlenarLibrosSelectList(ejemplar.LibroId);
                return View(ejemplar);
            }

            _context.Add(ejemplar);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Ejemplar/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var ejemplar = await _context.Ejemplares.FindAsync(id);
            if (ejemplar == null) return NotFound();

            await LlenarLibrosSelectList(ejemplar.LibroId);
            return View(ejemplar);
        }

        // POST: Ejemplar/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EjemplarModel ejemplar)
        {
            if (id != ejemplar.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                await LlenarLibrosSelectList(ejemplar.LibroId);
                return View(ejemplar);
            }

            _context.Update(ejemplar);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Ejemplar/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var ejemplarModel = await _context.Ejemplares
                .FirstOrDefaultAsync(m => m.Id == id);
            if (ejemplarModel == null)
            {
                return NotFound();
            }

            return View(ejemplarModel);
        }

        // POST: Ejemplar/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var ejemplarModel = await _context.Ejemplares.FindAsync(id);
            if (ejemplarModel != null)
            {
                _context.Ejemplares.Remove(ejemplarModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
