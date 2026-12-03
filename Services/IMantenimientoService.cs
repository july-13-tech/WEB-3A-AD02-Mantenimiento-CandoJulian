using MundoMotrizJC.Models;

namespace MundoMotrizJC.Services
{
    public interface IMantenimientoService
    {
        Task<List<Mantenimiento>> ObtenerTodosAsync();
        Task<Mantenimiento?> ObtenerPorIdAsync(int id);

        // Catálogos para los combobox (siempre desde la BD)
        Task<List<Vehiculo>> ObtenerVehiculosAsync();
        Task<List<TipoMantenimiento>> ObtenerTiposAsync();

        Task<ResultadoOperacion> CrearAsync(Mantenimiento mantenimiento);
        Task<ResultadoOperacion> CrearConVehiculoAsync(Vehiculo vehiculo, Mantenimiento mantenimiento);
        Task<ResultadoOperacion> ActualizarAsync(Mantenimiento mantenimiento);
        Task<ResultadoOperacion> CambiarEstadoAsync(int id, string estado);
        Task<ResultadoOperacion> EliminarAsync(int id);
    }
}