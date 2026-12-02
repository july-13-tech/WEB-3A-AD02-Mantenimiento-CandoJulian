using MundoMotrizJC.Models;

namespace MundoMotrizJC.Repositories
{
    public interface IVehiculoRepository
    {
        Task<List<Vehiculo>> ObtenerTodosAsync();
        Task<Vehiculo?> ObtenerPorIdAsync(int id);
        Task<bool> ExisteAsync(int id);
    }
}
