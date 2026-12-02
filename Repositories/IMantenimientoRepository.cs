using MundoMotrizJC.Models;

namespace MundoMotrizJC.Repositories
{
    public interface IMantenimientoRepository
    {
        /// <summary>Listado con placa, marca, modelo y nombre del tipo (JOIN).</summary>
        Task<List<Mantenimiento>> ObtenerTodosAsync();

        Task<Mantenimiento?> ObtenerPorIdAsync(int id);

        /// <summary>Inserta y devuelve el Id generado.</summary>
        Task<int> InsertarAsync(Mantenimiento mantenimiento);

        /// <summary>Devuelve false si el Id no existe.</summary>
        Task<bool> ActualizarAsync(Mantenimiento mantenimiento);

        Task<bool> CambiarEstadoAsync(int id, string estado);

        Task<bool> EliminarAsync(int id);
    }
}
