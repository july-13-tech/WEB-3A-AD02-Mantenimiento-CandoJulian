using Microsoft.Data.SqlClient;
using MundoMotrizJC.Models;

namespace MundoMotrizJC.Repositories
{
    public class VehiculoRepository : BaseRepository, IVehiculoRepository
    {
        public VehiculoRepository(IConfiguration configuracion) : base(configuracion) { }

        public async Task<List<Vehiculo>> ObtenerTodosAsync()
        {
            const string sql = @"SELECT Id, Placa, Marca, Modelo, Anio, Kilometraje
                                 FROM dbo.Vehiculos
                                 ORDER BY Placa";
            var lista = new List<Vehiculo>();

            using var conexion = CrearConexion();
            using var comando = new SqlCommand(sql, conexion);
            await conexion.OpenAsync();
            using var lector = await comando.ExecuteReaderAsync();
            while (await lector.ReadAsync())
                lista.Add(Mapear(lector));

            return lista;
        }

        public async Task<Vehiculo?> ObtenerPorIdAsync(int id)
        {
            const string sql = @"SELECT Id, Placa, Marca, Modelo, Anio, Kilometraje
                                 FROM dbo.Vehiculos
                                 WHERE Id = @Id";

            using var conexion = CrearConexion();
            using var comando = new SqlCommand(sql, conexion);
            comando.Parameters.AddWithValue("@Id", id);
            await conexion.OpenAsync();
            using var lector = await comando.ExecuteReaderAsync();
            return await lector.ReadAsync() ? Mapear(lector) : null;
        }

        public async Task<bool> ExisteAsync(int id)
        {
            const string sql = "SELECT COUNT(1) FROM dbo.Vehiculos WHERE Id = @Id";

            using var conexion = CrearConexion();
            using var comando = new SqlCommand(sql, conexion);
            comando.Parameters.AddWithValue("@Id", id);
            await conexion.OpenAsync();
            return (int)(await comando.ExecuteScalarAsync())! > 0;
        }

        private static Vehiculo Mapear(SqlDataReader r) => new Vehiculo
        {
            Id = r.GetInt32(r.GetOrdinal("Id")),
            Placa = r.GetString(r.GetOrdinal("Placa")),
            Marca = r.GetString(r.GetOrdinal("Marca")),
            Modelo = r.GetString(r.GetOrdinal("Modelo")),
            Anio = r.GetInt32(r.GetOrdinal("Anio")),
            Kilometraje = r.GetInt32(r.GetOrdinal("Kilometraje"))
        };
    }
}
