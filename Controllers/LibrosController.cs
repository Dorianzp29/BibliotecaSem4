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
    public class LibrosController : Controller
    {
        private readonly AppDbContext _context;

        public LibrosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Libros
        public async Task<IActionResult> Index()
        {
            var libros = await _context.Libros
                .AsNoTracking()
                .ToListAsync();

            var autoresLookup = await _context.Autores
                .AsNoTracking()
                .ToDictionaryAsync(a => a.Id, a => a.Nombre);

            ViewBag.AutoresLookup = autoresLookup;
            return View(libros);
        }

        // GET: Libros/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var librosModel = await _context.Libros
                .FirstOrDefaultAsync(m => m.Id == id);
            if (librosModel == null)
            {
                return NotFound();
            }

            return View(librosModel);
        }

        // GET: Libros/Create
        public async Task<IActionResult> Create()
        {
            await LlenarAutoresSelectList();
            return View();
        }

        // POST: Libros/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(LibrosModel libro)
        {
            if (!ModelState.IsValid)
            {
                await LlenarAutoresSelectList(libro.AutorId); // <- repoblar si hay error
                return View(libro);
            }

            _context.Add(libro);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Libros/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var libro = await _context.Libros.FindAsync(id);
            if (libro == null) return NotFound();

            await LlenarAutoresSelectList(libro.AutorId);
            return View(libro);
        }

        // POST: Libros/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        
        public async Task<IActionResult> Edit(int id, LibrosModel libro)
        {
            if (id != libro.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                await LlenarAutoresSelectList(libro.AutorId);
                return View(libro);
            }

            _context.Update(libro);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private async Task LlenarAutoresSelectList(int? seleccionado = null)
        {
            var autores = await _context.Autores
                .AsNoTracking()
                .OrderBy(a => a.Nombre)
                .ToListAsync();

            ViewData["AutorId"] = new SelectList(autores, "Id", "Nombre", seleccionado);
        }

        // GET: Libros/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var librosModel = await _context.Libros
                .FirstOrDefaultAsync(m => m.Id == id);
            if (librosModel == null)
            {
                return NotFound();
            }

            return View(librosModel);
        }

        // POST: Libros/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var librosModel = await _context.Libros.FindAsync(id);
            if (librosModel != null)
            {
                _context.Libros.Remove(librosModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool LibrosModelExists(int id)
        {
            return _context.Libros.Any(e => e.Id == id);
        }
    }
}
