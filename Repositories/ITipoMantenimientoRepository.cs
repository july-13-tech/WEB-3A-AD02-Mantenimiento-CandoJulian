using MundoMotrizJC.Models;

namespace MundoMotrizJC.Repositories
{
    public interface ITipoMantenimientoRepository
    {
        Task<List<TipoMantenimiento>> ObtenerTodosAsync();
        Task<bool> ExisteAsync(int id);
    }
}
