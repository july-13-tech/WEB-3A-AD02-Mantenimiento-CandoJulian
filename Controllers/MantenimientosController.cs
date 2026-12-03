using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using MundoMotrizJC.Models;
using MundoMotrizJC.Services;
using MundoMotrizJC.ViewModels;

namespace MundoMotrizJC.Controllers
{
    public class MantenimientosController : Controller
    {
        private readonly IMantenimientoService _servicio;

        public MantenimientosController(IMantenimientoService servicio)
        {
            _servicio = servicio;
        }

        public async Task<IActionResult> Index(string? buscar, string? estado)
        {
            var todos = await _servicio.ObtenerTodosAsync();

            IEnumerable<Mantenimiento> filtrados = todos;

            if (!string.IsNullOrWhiteSpace(buscar))
            {
                var t = buscar.Trim();
                filtrados = filtrados.Where(m =>
                    m.Placa.Contains(t, StringComparison.OrdinalIgnoreCase) ||
                    m.Marca.Contains(t, StringComparison.OrdinalIgnoreCase) ||
                    m.Modelo.Contains(t, StringComparison.OrdinalIgnoreCase) ||
                    m.TipoNombre.Contains(t, StringComparison.OrdinalIgnoreCase) ||
                    (m.Observaciones?.Contains(t, StringComparison.OrdinalIgnoreCase) ?? false));
            }

            if (!string.IsNullOrEmpty(estado))
                filtrados = filtrados.Where(m => m.Estado == estado);

            var vm = new MantenimientoIndexViewModel
            {
                Mantenimientos = filtrados.ToList(),
                ConteoPorEstado = EstadosMantenimiento.Todos
                    .ToDictionary(e => e, e => todos.Count(m => m.Estado == e)),
                Buscar = buscar,
                EstadoFiltro = estado
            };
            return View(vm);
        }

        public async Task<IActionResult> Create()
        {
            var vm = new MantenimientoFormViewModel();
            await CargarCatalogosAsync(vm);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MantenimientoFormViewModel vm)
        {
            LimpiarValidacionModoVehiculo(vm);

            if (ModelState.IsValid)
            {
                var resultado = vm.RegistrarVehiculoNuevo
                    ? await _servicio.CrearConVehiculoAsync(vm.CrearVehiculo(), vm.ToModel())
                    : await _servicio.CrearAsync(vm.ToModel());
                if (resultado.Exito)
                {
                    TempData["Exito"] = resultado.Mensaje;
                    return RedirectToAction(nameof(Index));
                }
                AgregarErrores(resultado);
            }

            await CargarCatalogosAsync(vm);
            return View(vm);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var mantenimiento = await _servicio.ObtenerPorIdAsync(id);
            if (mantenimiento == null)
            {
                TempData["Error"] = $"El mantenimiento N.º {id} no existe.";
                return RedirectToAction(nameof(Index));
            }

            var vm = MantenimientoFormViewModel.FromModel(mantenimiento);
            await CargarCatalogosAsync(vm);   // deja seleccionados los valores actuales
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MantenimientoFormViewModel vm)
        {
            if (id != vm.Id) return BadRequest();
            LimpiarValidacionModoVehiculo(vm);

            if (ModelState.IsValid)
            {
                var resultado = await _servicio.ActualizarAsync(vm.ToModel());
                if (resultado.Exito)
                {
                    TempData["Exito"] = resultado.Mensaje;
                    return RedirectToAction(nameof(Index));
                }
                AgregarErrores(resultado);
            }

            await CargarCatalogosAsync(vm);
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int id, string estado)
        {
            var resultado = await _servicio.CambiarEstadoAsync(id, estado);
            TempData[resultado.Exito ? "Exito" : "Error"] = resultado.Mensaje;
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var resultado = await _servicio.EliminarAsync(id);
            TempData[resultado.Exito ? "Exito" : "Error"] = resultado.Mensaje;
            return RedirectToAction(nameof(Index));
        }

       
        private void LimpiarValidacionModoVehiculo(MantenimientoFormViewModel vm)
        {
            if (vm.RegistrarVehiculoNuevo && !vm.EsEdicion)
            {
                ModelState.Remove(nameof(vm.IdVehiculo));
                return;
            }

            ModelState.Remove(nameof(vm.Marca));
            ModelState.Remove(nameof(vm.Modelo));
            ModelState.Remove(nameof(vm.Placa));
            ModelState.Remove(nameof(vm.KilometrajeVehiculo));
            ModelState.Remove(nameof(vm.Anio));
        }

        private async Task CargarCatalogosAsync(MantenimientoFormViewModel vm)
        {
            var vehiculos = await _servicio.ObtenerVehiculosAsync();
            var tipos = await _servicio.ObtenerTiposAsync();

            vm.Vehiculos = new SelectList(vehiculos, nameof(Vehiculo.Id), nameof(Vehiculo.Descripcion), vm.IdVehiculo);
            vm.Tipos = new SelectList(tipos, nameof(TipoMantenimiento.Id), nameof(TipoMantenimiento.Nombre), vm.IdTipoMantenimiento);
        }

        private void AgregarErrores(ResultadoOperacion resultado)
        {
            if (resultado.Errores.Count == 0)
            {
                ModelState.AddModelError(string.Empty, resultado.Mensaje);
                return;
            }
            foreach (var error in resultado.Errores)
                ModelState.AddModelError(error.Key, error.Value);
        }
    }
}