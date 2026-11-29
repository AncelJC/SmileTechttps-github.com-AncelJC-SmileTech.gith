using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmileTech.Data;
using SmileTech.Models;

namespace SmileTech.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IPasswordHasher<Usuario> _passwordHasher;

        public UsuarioController(AppDbContext context, IPasswordHasher<Usuario> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        // GET: Usuarios
        public async Task<IActionResult> Index()
        {  
            var usuarios = await _context.Usuarios
                .Include(u => u.UsuarioRoles)
                    .ThenInclude(ur => ur.Rol)
                .ToListAsync();

            return View(usuarios);
        }

        // GET: Usuarios/Create
        public async Task<IActionResult> Create()
        { 
            return View();
        }

        // POST: Usuarios/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("NombreUsuario,Nombres,Apellidos,Email,Telefono,Activo")] Usuario usuario, string passwordPlano, List<int> rolesSeleccionados)
        {
            if (ModelState.IsValid)
            {
                if (!string.IsNullOrEmpty(passwordPlano))
                {
                    usuario.PasswordHash = _passwordHasher.HashPassword(usuario, passwordPlano);
                }
                else
                {
                    ModelState.AddModelError("PasswordHash", "La contraseña es obligatoria.");
                    ViewBag.Roles = await _context.Roles.Where(r => r.Activo).ToListAsync();
                    return View(usuario);
                }

                usuario.FechaCreacion = DateTime.Now;

                _context.Add(usuario);
                await _context.SaveChangesAsync();

                if (rolesSeleccionados != null && rolesSeleccionados.Any())
                {
                    foreach (var rolId in rolesSeleccionados)
                    {
                        _context.UsuarioRoles.Add(new UsuarioRol
                        {
                            UsuarioId = usuario.Id,
                            RolId = rolId
                        });
                    }
                    await _context.SaveChangesAsync();
                }

                TempData["Mensaje"] = $"¡Usuario {usuario.NombreUsuario} registrado con éxito!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Roles = await _context.Roles.Where(r => r.Activo).ToListAsync();
            return View(usuario);
        }
    }
}
