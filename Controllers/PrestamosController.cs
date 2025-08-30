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
    public class PrestamosController : Controller
    {
        private readonly AppDbContext _context;

        public PrestamosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Prestamos
        public async Task<IActionResult> Index()
        {
            var prestamos = await _context.Prestamos
                .AsNoTracking()
                .ToListAsync();

            var usuariosLookup = await _context.Usuarios
                .AsNoTracking()
                .ToDictionaryAsync(u => u.Id, u => u.Nombres + " " + u.Apellidos);

            var ejemplaresLookup = await _context.Ejemplares
                .Join(_context.Libros,
                      e => e.LibroId,
                      l => l.Id,
                      (e, l) => new { e.Id, Texto = l.Titulo }) // usa l.Titulo o $"{e.CodigoUnico} - {l.Titulo}"
                .AsNoTracking()
                .ToDictionaryAsync(x => x.Id, x => x.Texto);

            ViewBag.UsuariosLookup = usuariosLookup;
            ViewBag.EjemplaresLookup = ejemplaresLookup;

            return View(prestamos);
        }

        // GET: Prestamos/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var prestamosModel = await _context.Prestamos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (prestamosModel == null)
            {
                return NotFound();
            }

            return View(prestamosModel);
        }

        // GET: Prestamos/Create
        public async Task<IActionResult> Create()
        {
            var usuarios = await _context.Usuarios
                .Select(u => new { u.Id, Nombre = u.Nombres + " " + u.Apellidos })
                .OrderBy(u => u.Nombre)
                .ToListAsync();
            ViewData["UsuarioId"] = new SelectList(usuarios, "Id", "Nombre");

            var ejemplares = await _context.Ejemplares
                .Join(_context.Libros, e => e.LibroId, l => l.Id,
                     (e, l) => new { e.Id, Texto = e.CodigoUnico + " - " + l.Titulo })
                .OrderBy(x => x.Texto)
                .ToListAsync();
            ViewData["EjemplarId"] = new SelectList(ejemplares, "Id", "Texto");

            return View();
        }

        // POST: Prestamos/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,FechaPrestamo,FechaCompromiso,UsuarioId,EjemplarId,FechaDevolucion")] PrestamosModel prestamo)
        {
            if (!ModelState.IsValid)
            {
                var usuarios = await _context.Usuarios
                    .Select(u => new { u.Id, Nombre = u.Nombres + " " + u.Apellidos })
                    .OrderBy(u => u.Nombre)
                    .ToListAsync();
                ViewData["UsuarioId"] = new SelectList(usuarios, "Id", "Nombre", prestamo.UsuarioId);

                var ejemplares = await _context.Ejemplares
                    .Join(_context.Libros, e => e.LibroId, l => l.Id,
                         (e, l) => new { e.Id, Texto = e.CodigoUnico + " - " + l.Titulo })
                    .OrderBy(x => x.Texto)
                    .ToListAsync();
                ViewData["EjemplarId"] = new SelectList(ejemplares, "Id", "Texto", prestamo.EjemplarId);

                return View(prestamo);
            }

            _context.Add(prestamo);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }


        // GET: Prestamos/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var prestamo = await _context.Prestamos.FindAsync(id);
            if (prestamo == null) return NotFound();

            var usuarios = await _context.Usuarios
                .Select(u => new { u.Id, Nombre = u.Nombres + " " + u.Apellidos })
                .OrderBy(u => u.Nombre)
                .ToListAsync();
            ViewData["UsuarioId"] = new SelectList(usuarios, "Id", "Nombre", prestamo.UsuarioId);

            var ejemplares = await _context.Ejemplares
                .Join(_context.Libros, e => e.LibroId, l => l.Id,
                     (e, l) => new { e.Id, Texto = e.CodigoUnico + " - " + l.Titulo })
                .OrderBy(x => x.Texto)
                .ToListAsync();
            ViewData["EjemplarId"] = new SelectList(ejemplares, "Id", "Texto", prestamo.EjemplarId);

            return View(prestamo);
        }

        // POST: Prestamos/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FechaPrestamo,FechaCompromiso,UsuarioId,EjemplarId,FechaDevolucion")] PrestamosModel prestamo)
        {
            if (id != prestamo.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                var usuarios = await _context.Usuarios
                    .Select(u => new { u.Id, Nombre = u.Nombres + " " + u.Apellidos })
                    .OrderBy(u => u.Nombre)
                    .ToListAsync();
                ViewData["UsuarioId"] = new SelectList(usuarios, "Id", "Nombre", prestamo.UsuarioId);

                var ejemplares = await _context.Ejemplares
                    .Join(_context.Libros, e => e.LibroId, l => l.Id,
                         (e, l) => new { e.Id, Texto = e.CodigoUnico + " - " + l.Titulo })
                    .OrderBy(x => x.Texto)
                    .ToListAsync();
                ViewData["EjemplarId"] = new SelectList(ejemplares, "Id", "Texto", prestamo.EjemplarId);

                return View(prestamo);
            }

            _context.Update(prestamo);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Prestamos/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var prestamosModel = await _context.Prestamos
                .FirstOrDefaultAsync(m => m.Id == id);
            if (prestamosModel == null)
            {
                return NotFound();
            }

            return View(prestamosModel);
        }

        // POST: Prestamos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var prestamosModel = await _context.Prestamos.FindAsync(id);
            if (prestamosModel != null)
            {
                _context.Prestamos.Remove(prestamosModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        
    }
}
