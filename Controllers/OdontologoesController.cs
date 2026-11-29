
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmileTech.Models;
using SmileTech.Data;
using SmileTech.Repository;

public class OdontologoesController : Controller
{
    private readonly AppDbContext _context;

    private readonly OdontologoRepository _repo;

    public OdontologoesController(AppDbContext context, OdontologoRepository repo)
    {
        _repo = repo;
        _context = context;
    }

    // GET: ODONTOLOGOS
    public async Task<IActionResult> Index(int page = 1)    
    {
        int pageSize = 5; // Número de elementos por página
        var (odontologo, totalRegistros) = await _repo.ObtenerOdontologoPaginadosSP(page, pageSize);
        ViewBag.PaginaActual = page;
        ViewBag.TotalPaginas = (int)Math.Ceiling((double)totalRegistros / pageSize);
        ViewBag.Especialidades = await _context.Especialidades.ToDictionaryAsync(e => e.Id, e => e.Nombre);
        return View(odontologo);
    }

    // GET: ODONTOLOGOS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var odontologo = await _context.Odontologos
            .FirstOrDefaultAsync(m => m.Id == id);
        if (odontologo == null)
        {
            return NotFound();
        }

        return View(odontologo);
    }

    // GET: ODONTOLOGOS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: ODONTOLOGOS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Nombres,Apellidos,DocumentoIdentidad,NumeroColegiatura,Telefono,Email,EspecialidadId,Especialidad,Activo,FechaRegistro,Citas,Horarios")] Odontologo odontologo)
    {
        if (ModelState.IsValid)
        {
            _context.Add(odontologo);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(odontologo);
    }

    // GET: ODONTOLOGOS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var odontologo = await _context.Odontologos.FindAsync(id);
        if (odontologo == null)
        {
            return NotFound();
        }
        return View(odontologo);
    }

    // POST: ODONTOLOGOS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Nombres,Apellidos,DocumentoIdentidad,NumeroColegiatura,Telefono,Email,EspecialidadId,Especialidad,Activo,FechaRegistro,Citas,Horarios")] Odontologo odontologo)
    {
        if (id != odontologo.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(odontologo);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!OdontologoExists(odontologo.Id))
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
        return View(odontologo);
    }

    // GET: ODONTOLOGOS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var odontologo = await _context.Odontologos
            .FirstOrDefaultAsync(m => m.Id == id);
        if (odontologo == null)
        {
            return NotFound();
        }

        return View(odontologo);
    }

    // POST: ODONTOLOGOS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var odontologo = await _context.Odontologos.FindAsync(id);
        if (odontologo != null)
        {
            _context.Odontologos.Remove(odontologo);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool OdontologoExists(int? id)
    {
        return _context.Odontologos.Any(e => e.Id == id);
    }
}
