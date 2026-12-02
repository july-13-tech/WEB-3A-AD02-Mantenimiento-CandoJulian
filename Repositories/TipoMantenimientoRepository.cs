using Microsoft.Data.SqlClient;
using MundoMotrizJC.Models;

namespace MundoMotrizJC.Repositories
{
    public class TipoMantenimientoRepository : BaseRepository, ITipoMantenimientoRepository
    {
        public TipoMantenimientoRepository(IConfiguration configuracion) : base(configuracion) { }

        public async Task<List<TipoMantenimiento>> ObtenerTodosAsync()
        {
            const string sql = @"SELECT Id, Nombre, Descripcion, Categoria, PrecioDesde, Icono
                                 FROM dbo.TiposMantenimiento
                                 ORDER BY Nombre";
            var lista = new List<TipoMantenimiento>();

            using var conexion = CrearConexion();
            using var comando = new SqlCommand(sql, conexion);
            await conexion.OpenAsync();
            using var r = await comando.ExecuteReaderAsync();
            while (await r.ReadAsync())
            {
                var posDescripcion = r.GetOrdinal("Descripcion");
                lista.Add(new TipoMantenimiento
                {
                    Id = r.GetInt32(r.GetOrdinal("Id")),
                    Nombre = r.GetString(r.GetOrdinal("Nombre")),
                    Descripcion = r.IsDBNull(posDescripcion) ? null : r.GetString(posDescripcion),
                    Categoria = r.GetString(r.GetOrdinal("Categoria")),
                    PrecioDesde = r.GetDecimal(r.GetOrdinal("PrecioDesde")),
                    Icono = r.GetString(r.GetOrdinal("Icono"))
                });
            }
            return lista;
        }

        public async Task<bool> ExisteAsync(int id)
        {
            const string sql = "SELECT COUNT(1) FROM dbo.TiposMantenimiento WHERE Id = @Id";

            using var conexion = CrearConexion();
            using var comando = new SqlCommand(sql, conexion);
            comando.Parameters.AddWithValue("@Id", id);
            await conexion.OpenAsync();
            return (int)(await comando.ExecuteScalarAsync())! > 0;
        }
    }
}
