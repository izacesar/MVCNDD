using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MVCNDD.Data;
using MVCNDD.Models;

namespace MVCNDD.Controllers
{
    [Authorize(Roles = "DocumentosTemporarios, Admin")]
    public class DocumentosTemporariosController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DocumentosTemporariosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: DocumentosTemporarios
        [Authorize]
        public async Task<IActionResult> Index()
        {
            return View(await _context.DocumentosTemporarios.ToListAsync());
        }

        // GET: DocumentosTemporarios/Details/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var documentosTemporarios = await _context.DocumentosTemporarios
                .FirstOrDefaultAsync(m => m.Id == id);
            if (documentosTemporarios == null)
            {
                return NotFound();
            }

            return View(documentosTemporarios);
        }

        // GET: DocumentosTemporarios/Create
        [Authorize(Roles = "Admin")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: DocumentosTemporarios/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,DataCriacao,DataUpload,NomeArquivo,CaminhoArquivo,Tipo,Responsavel")] DocumentosTemporarios documentosTemporarios)
        {
            if (ModelState.IsValid)
            {
                _context.Add(documentosTemporarios);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(documentosTemporarios);
        }

        // GET: DocumentosTemporarios/Edit/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var documentosTemporarios = await _context.DocumentosTemporarios.FindAsync(id);
            if (documentosTemporarios == null)
            {
                return NotFound();
            }
            return View(documentosTemporarios);
        }

        // POST: DocumentosTemporarios/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,DataCriacao,DataUpload,NomeArquivo,CaminhoArquivo,Tipo,Responsavel")] DocumentosTemporarios documentosTemporarios)
        {
            if (id != documentosTemporarios.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(documentosTemporarios);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DocumentosTemporariosExists(documentosTemporarios.Id))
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
            return View(documentosTemporarios);
        }

        // GET: DocumentosTemporarios/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var documentosTemporarios = await _context.DocumentosTemporarios
                .FirstOrDefaultAsync(m => m.Id == id);
            if (documentosTemporarios == null)
            {
                return NotFound();
            }

            return View(documentosTemporarios);
        }

        // POST: DocumentosTemporarios/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var documentosTemporarios = await _context.DocumentosTemporarios.FindAsync(id);
            if (documentosTemporarios != null)
            {
                _context.DocumentosTemporarios.Remove(documentosTemporarios);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DocumentosTemporariosExists(int id)
        {
            return _context.DocumentosTemporarios.Any(e => e.Id == id);
        }
    }
}
