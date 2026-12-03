using Microsoft.Data.SqlClient;
using MundoMotrizJC.Models;
using MundoMotrizJC.Repositories;

namespace MundoMotrizJC.Services
{
    public class MantenimientoService : IMantenimientoService
    {
        private const int KmMaximo = 999_999;
        private const int DiasMaximosAnticipacion = 90;
        private const int ObservacionesMaximo = 300;

        private readonly IMantenimientoRepository _mantenimientos;
        private readonly IVehiculoRepository _vehiculos;
        private readonly ITipoMantenimientoRepository _tipos;
        private readonly ILogger<MantenimientoService> _logger;

        public MantenimientoService(
            IMantenimientoRepository mantenimientos,
            IVehiculoRepository vehiculos,
            ITipoMantenimientoRepository tipos,
            ILogger<MantenimientoService> logger)
        {
            _mantenimientos = mantenimientos;
            _vehiculos = vehiculos;
            _tipos = tipos;
            _logger = logger;
        }

        // ---------- Consultas ----------
        public Task<List<Mantenimiento>> ObtenerTodosAsync() => _mantenimientos.ObtenerTodosAsync();
        public Task<Mantenimiento?> ObtenerPorIdAsync(int id) => _mantenimientos.ObtenerPorIdAsync(id);
        public Task<List<Vehiculo>> ObtenerVehiculosAsync() => _vehiculos.ObtenerTodosAsync();
        public Task<List<TipoMantenimiento>> ObtenerTiposAsync() => _tipos.ObtenerTodosAsync();

        // ---------- Operaciones ----------
        public async Task<ResultadoOperacion> CrearAsync(Mantenimiento m)
        {
            Normalizar(m);
            if (string.IsNullOrEmpty(m.Estado)) m.Estado = EstadosMantenimiento.Pendiente;

            var errores = await ValidarAsync(m, original: null);
            if (errores.Count > 0)
                return ResultadoOperacion.FalloValidacion(errores);

            try
            {
                var id = await _mantenimientos.InsertarAsync(m);
                return ResultadoOperacion.Ok($"Mantenimiento N.º {id} registrado correctamente.", id);
            }
            catch (SqlException ex)
            {
                return ErrorBaseDatos(ex, "registrar");
            }
        }

        public async Task<ResultadoOperacion> CrearConVehiculoAsync(Vehiculo vehiculo, Mantenimiento m)
        {
            Normalizar(m);
            Normalizar(vehiculo);
            if (string.IsNullOrEmpty(m.Estado)) m.Estado = EstadosMantenimiento.Pendiente;

            var errores = ValidarVehiculo(vehiculo);
            foreach (var error in await ValidarAsync(m, original: null, vehiculoNuevo: true))
                errores[error.Key] = error.Value;

            if (errores.Count > 0)
                return ResultadoOperacion.FalloValidacion(errores);

            try
            {
                var id = await _mantenimientos.InsertarConVehiculoAsync(vehiculo, m);
                return ResultadoOperacion.Ok($"Vehículo {vehiculo.Placa} y mantenimiento N.º {id} registrados correctamente.", id);
            }
            catch (SqlException ex) when (ex.Number is 2601 or 2627)
            {
                _logger.LogWarning(ex, "La placa {Placa} ya está registrada.", vehiculo.Placa);
                return ResultadoOperacion.FalloValidacion(new Dictionary<string, string>
                {
                    ["Placa"] = "Ya existe un vehículo registrado con esta placa."
                });
            }
            catch (SqlException ex)
            {
                _logger.LogError(ex, "Error de base de datos al registrar un vehículo y su mantenimiento.");
                return ResultadoOperacion.Fallo(
                    "No se pudo registrar el vehículo y su mantenimiento por un problema con la base de datos. Inténtalo nuevamente.");
            }
        }

        public async Task<ResultadoOperacion> ActualizarAsync(Mantenimiento m)
        {
            Normalizar(m);

            var original = await _mantenimientos.ObtenerPorIdAsync(m.Id);
            if (original == null)
                return ResultadoOperacion.Fallo($"El mantenimiento N.º {m.Id} no existe.");

            var errores = await ValidarAsync(m, original);
            if (errores.Count > 0)
                return ResultadoOperacion.FalloValidacion(errores);

            try
            {
                var actualizado = await _mantenimientos.ActualizarAsync(m);
                return actualizado
                    ? ResultadoOperacion.Ok($"Mantenimiento N.º {m.Id} actualizado correctamente.")
                    : ResultadoOperacion.Fallo($"El mantenimiento N.º {m.Id} ya no existe.");
            }
            catch (SqlException ex)
            {
                return ErrorBaseDatos(ex, "actualizar");
            }
        }

        public async Task<ResultadoOperacion> CambiarEstadoAsync(int id, string estado)
        {
            if (!EstadosMantenimiento.Todos.Contains(estado))
                return ResultadoOperacion.Fallo("El estado seleccionado no es válido.");

            try
            {
                var cambiado = await _mantenimientos.CambiarEstadoAsync(id, estado);
                return cambiado
                    ? ResultadoOperacion.Ok($"Mantenimiento N.º {id}: estado cambiado a \"{estado}\".")
                    : ResultadoOperacion.Fallo($"El mantenimiento N.º {id} no existe.");
            }
            catch (SqlException ex)
            {
                return ErrorBaseDatos(ex, "cambiar el estado de");
            }
        }

        public async Task<ResultadoOperacion> EliminarAsync(int id)
        {
            try
            {
                var eliminado = await _mantenimientos.EliminarAsync(id);
                return eliminado
                    ? ResultadoOperacion.Ok($"Mantenimiento N.º {id} eliminado correctamente.")
                    : ResultadoOperacion.Fallo($"El mantenimiento N.º {id} no existe o ya fue eliminado.");
            }
            catch (SqlException ex)
            {
                return ErrorBaseDatos(ex, "eliminar");
            }
        }

        // ---------- Validación ----------
        private static void Normalizar(Mantenimiento m)
        {
            m.Estado = (m.Estado ?? string.Empty).Trim();
            m.Observaciones = string.IsNullOrWhiteSpace(m.Observaciones) ? null : m.Observaciones.Trim();
        }

        private static void Normalizar(Vehiculo vehiculo)
        {
            vehiculo.Placa = (vehiculo.Placa ?? string.Empty).Trim().ToUpperInvariant();
            vehiculo.Marca = (vehiculo.Marca ?? string.Empty).Trim();
            vehiculo.Modelo = (vehiculo.Modelo ?? string.Empty).Trim();
        }

        private static Dictionary<string, string> ValidarVehiculo(Vehiculo vehiculo)
        {
            var errores = new Dictionary<string, string>();
            if (string.IsNullOrWhiteSpace(vehiculo.Marca))
                errores["Marca"] = "Ingresa la marca del vehículo.";
            else if (vehiculo.Marca.Length > 30)
                errores["Marca"] = "La marca admite máximo 30 caracteres.";

            if (string.IsNullOrWhiteSpace(vehiculo.Modelo))
                errores["Modelo"] = "Ingresa el modelo del vehículo.";
            else if (vehiculo.Modelo.Length > 30)
                errores["Modelo"] = "El modelo admite máximo 30 caracteres.";

            if (string.IsNullOrWhiteSpace(vehiculo.Placa))
                errores["Placa"] = "Ingresa la placa del vehículo.";
            else if (vehiculo.Placa.Length > 8)
                errores["Placa"] = "La placa admite máximo 8 caracteres.";

            if (vehiculo.Kilometraje < 0)
                errores["KilometrajeVehiculo"] = "El kilometraje del vehículo no puede ser negativo.";
            if (vehiculo.Anio is < 1980 or > 2100)
                errores["Anio"] = "El año debe estar entre 1980 y 2100.";

            return errores;
        }

        // Devuelve campo -> mensaje. Vacío = datos válidos.
        // "original" es el registro guardado al editar: si no cambió la fecha u hora,
        // no se vuelven a exigir las reglas de agenda (se puede editar un registro antiguo).
        private async Task<Dictionary<string, string>> ValidarAsync(
            Mantenimiento m,
            Mantenimiento? original,
            bool vehiculoNuevo = false)
        {
            var errores = new Dictionary<string, string>();

            if (!vehiculoNuevo)
            {
                if (m.IdVehiculo <= 0)
                    errores["IdVehiculo"] = "Selecciona un vehículo.";
                else if (!await _vehiculos.ExisteAsync(m.IdVehiculo))
                    errores["IdVehiculo"] = "El vehículo seleccionado no existe.";
            }

            // Tipo de mantenimiento: obligatorio y la clave foránea debe existir
            if (m.IdTipoMantenimiento <= 0)
                errores["IdTipoMantenimiento"] = "Selecciona un tipo de mantenimiento.";
            else if (!await _tipos.ExisteAsync(m.IdTipoMantenimiento))
                errores["IdTipoMantenimiento"] = "El tipo de mantenimiento seleccionado no existe.";

            // Fecha
            var fechaSinCambios = original != null && original.Fecha.Date == m.Fecha.Date;
            if (m.Fecha == default)
            {
                errores["Fecha"] = "Selecciona una fecha.";
            }
            else if (!fechaSinCambios)
            {
                var error = ValidarFecha(m.Fecha.Date);
                if (error != null) errores["Fecha"] = error;
            }

            // Hora
            var horaSinCambios = fechaSinCambios && original != null && original.Hora == m.Hora;
            if (m.Hora < TimeSpan.Zero || m.Hora >= TimeSpan.FromDays(1))
            {
                errores["Hora"] = "La hora no es válida.";
            }
            else if (m.Fecha != default && !horaSinCambios)
            {
                var error = ValidarHora(m.Fecha.Date, m.Hora);
                if (error != null) errores["Hora"] = error;
            }

            // Kilometraje
            if (m.Kilometraje < 0 || m.Kilometraje > KmMaximo)
                errores["Kilometraje"] = $"El kilometraje debe ser un entero entre 0 y {KmMaximo}.";

            // Estado
            if (!EstadosMantenimiento.Todos.Contains(m.Estado))
                errores["Estado"] = "Selecciona un estado válido.";

            // Observaciones
            if (m.Observaciones != null && m.Observaciones.Length > ObservacionesMaximo)
                errores["Observaciones"] = $"Máximo {ObservacionesMaximo} caracteres.";

            return errores;
        }

        private static string? ValidarFecha(DateTime fecha)
        {
            var hoy = DateTime.Today;
            if (fecha < hoy) return "La fecha no puede estar en el pasado.";
            if (fecha > hoy.AddDays(DiasMaximosAnticipacion))
                return $"Solo se puede agendar hasta con {DiasMaximosAnticipacion} días de anticipación.";
            if (fecha.DayOfWeek == DayOfWeek.Sunday) return "No atendemos los domingos.";
            return null;
        }

        private static string? ValidarHora(DateTime fecha, TimeSpan hora)
        {
            var apertura = TimeSpan.FromHours(8);
            var cierre = fecha.DayOfWeek == DayOfWeek.Saturday
                ? TimeSpan.FromHours(12)
                : TimeSpan.FromHours(17);

            if (hora < apertura || hora > cierre)
                return $"Horario de agendamiento: 08:00 a {cierre:hh\\:mm}.";

            if (fecha == DateTime.Today && hora <= DateTime.Now.TimeOfDay)
                return "La hora debe ser posterior a la hora actual.";

            return null;
        }

        private ResultadoOperacion ErrorBaseDatos(SqlException ex, string accion)
        {
            _logger.LogError(ex, "Error de base de datos al {Accion} un mantenimiento.", accion);
            return ResultadoOperacion.Fallo(
                $"No se pudo {accion} el mantenimiento por un problema con la base de datos. Inténtalo nuevamente.");
        }
    }
}