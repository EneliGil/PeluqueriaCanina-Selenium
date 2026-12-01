using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PeluqueriaCanina.BLL.Modelos;
using PeluqueriaCanina.DAL;
using PeluqueriaCanina.Web.Models;

namespace PeluqueriaCanina.Web.Controllers
{
    [Authorize]
    public class DuenosController : Controller
    {
        private readonly DuenoRepository _repo = new DuenoRepository();

        // READ (con búsqueda)
        public IActionResult Index(string? q)
        {
            var lista = _repo.ObtenerTodos();
            q = q?.Trim();
            if (!string.IsNullOrEmpty(q))
            {
                lista = lista.Where(d =>
                    d.NombreCompleto.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                    d.Telefono.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            ViewBag.Q = q;
            return View(lista);
        }

        // CREATE
        [HttpGet]
        public IActionResult Create() => View(new DuenoVM());

        [HttpPost]
        public IActionResult Create(DuenoVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var nuevo = new Dueno
            {
                Id = 0,
                NombreCompleto = vm.NombreCompleto.Trim(),
                Telefono = vm.Telefono.Trim(),
                Email = vm.Email?.Trim() ?? string.Empty
            };

            if (_repo.Agregar(nuevo))
            {
                TempData["Mensaje"] = "Dueño creado correctamente.";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "No se pudo guardar el dueño.");
            return View(vm);
        }

        // UPDATE
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var d = _repo.ObtenerPorId(id);
            if (d == null) return NoEncontrado();

            return View(new DuenoVM
            {
                Id = d.Id,
                NombreCompleto = d.NombreCompleto,
                Telefono = d.Telefono,
                Email = d.Email
            });
        }

        [HttpPost]
        public IActionResult Edit(DuenoVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var actualizado = new Dueno
            {
                Id = vm.Id,
                NombreCompleto = vm.NombreCompleto.Trim(),
                Telefono = vm.Telefono.Trim(),
                Email = vm.Email?.Trim() ?? string.Empty
            };

            if (_repo.Actualizar(actualizado))
            {
                TempData["Mensaje"] = "Dueño actualizado correctamente.";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "No se pudo actualizar el dueño.");
            return View(vm);
        }

        // DELETE
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var d = _repo.ObtenerPorId(id);
            if (d == null) return NoEncontrado();
            return View(d);
        }

        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            if (_repo.ObtenerPorId(id) == null) return NoEncontrado();

            if (_repo.Eliminar(id))
                TempData["Mensaje"] = "Dueño eliminado correctamente.";
            else
                TempData["Error"] = "No se puede eliminar: el dueño tiene mascotas asociadas.";

            return RedirectToAction(nameof(Index));
        }

        private IActionResult NoEncontrado()
        {
            Response.StatusCode = 404;
            return View("NoEncontrado");
        }
    }
}
