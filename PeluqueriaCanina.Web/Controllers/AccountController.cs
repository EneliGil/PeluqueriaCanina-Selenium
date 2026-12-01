using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using PeluqueriaCanina.DAL;

namespace PeluqueriaCanina.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly UsuarioRepository _repo = new UsuarioRepository();

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(string? usuario, string? password)
        {
            usuario = (usuario ?? "").Trim();
            password ??= "";

            if (usuario == "" || password == "")
            {
                ViewBag.Error = "Usuario y contraseña son obligatorios.";
                return View();
            }
            if (usuario.Length > 50 || password.Length > 100)
            {
                ViewBag.Error = "Usuario o contraseña exceden la longitud permitida.";
                return View();
            }
            if (!_repo.Validar(usuario, password))
            {
                ViewBag.Error = "Credenciales inválidas.";
                return View();
            }

            var identidad = new ClaimsIdentity(
                new[] { new Claim(ClaimTypes.Name, usuario) },
                CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identidad));

            return RedirectToAction("Index", "Duenos");
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }
    }
}
