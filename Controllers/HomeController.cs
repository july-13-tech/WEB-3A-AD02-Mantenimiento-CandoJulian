using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MundoMotrizJC.Models;
using MundoMotrizJC.Services;

namespace MundoMotrizJC.Controllers
{
    public class HomeController : Controller
    {
        private readonly IMantenimientoService _servicio;

        public HomeController(IMantenimientoService servicio)
        {
            _servicio = servicio;
        }
        public async Task<IActionResult> Index()
        {
            var tipos = await _servicio.ObtenerTiposAsync();
            return View(tipos);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}