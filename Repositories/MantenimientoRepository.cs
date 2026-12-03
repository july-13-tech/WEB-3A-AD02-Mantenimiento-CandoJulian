using System.Data;
using Microsoft.Data.SqlClient;
using MundoMotrizJC.Models;

namespace MundoMotrizJC.Repositories
{
    public class MantenimientoRepository : BaseRepository, IMantenimientoRepository
    {
        // Consulta base: une las tres tablas para mostrar nombres y no solo Ids.
        private const string SqlSelect = @"
            SELECT m.Id, m.IdVehiculo, m.IdTipoMantenimiento, m.Fecha, m.Hora,
                   m.Kilometraje, m.Estado, m.Observaciones,
                   v.Placa, v.Marca, v.Modelo,
                   t.Nombre AS TipoNombre
            FROM dbo.Mantenimientos m
            INNER JOIN dbo.Vehiculos          v ON v.Id = m.IdVehiculo
            INNER JOIN dbo.TiposMantenimiento t ON t.Id = m.IdTipoMantenimiento";

        public MantenimientoRepository(IConfiguration configuracion) : base(configuracion) { }

        public async Task<List<Mantenimiento>> ObtenerTodosAsync()
        {
            const string sql = SqlSelect + " ORDER BY m.Fecha DESC, m.Hora DESC, m.Id DESC";
            var lista = new List<Mantenimiento>();

            using var conexion = CrearConexion();
            using var comando = new SqlCommand(sql, conexion);
            await conexion.OpenAsync();
            using var lector = await comando.ExecuteReaderAsync();
            while (await lector.ReadAsync())
                lista.Add(Mapear(lector));

            return lista;
        }

        public async Task<Mantenimiento?> ObtenerPorIdAsync(int id)
        {
            const string sql = SqlSelect + " WHERE m.Id = @Id";

            using var conexion = CrearConexion();
            using var comando = new SqlCommand(sql, conexion);
            comando.Parameters.AddWithValue("@Id", id);
            await conexion.OpenAsync();
            using var lector = await comando.ExecuteReaderAsync();
            return await lector.ReadAsync() ? Mapear(lector) : null;
        }

        public async Task<int> InsertarAsync(Mantenimiento m)
        {
            using var conexion = CrearConexion();
            await conexion.OpenAsync();
            return await InsertarMantenimientoAsync(conexion, transaction: null, m);
        }

        public async Task<int> InsertarConVehiculoAsync(Vehiculo vehiculo, Mantenimiento m)
        {
            const string sqlVehiculo = @"
                INSERT INTO dbo.Vehiculos (Placa, Marca, Modelo, Anio, Kilometraje)
                OUTPUT INSERTED.Id
                VALUES (@Placa, @Marca, @Modelo, @Anio, @Kilometraje)";

            using var conexion = CrearConexion();
            await conexion.OpenAsync();
            using var transaccion = (SqlTransaction)await conexion.BeginTransactionAsync();

            try
            {
                using (var comandoVehiculo = new SqlCommand(sqlVehiculo, conexion, transaccion))
                {
                    comandoVehiculo.Parameters.Add("@Placa", SqlDbType.NVarChar, 8).Value = vehiculo.Placa;
                    comandoVehiculo.Parameters.Add("@Marca", SqlDbType.NVarChar, 30).Value = vehiculo.Marca;
                    comandoVehiculo.Parameters.Add("@Modelo", SqlDbType.NVarChar, 30).Value = vehiculo.Modelo;
                    comandoVehiculo.Parameters.Add("@Anio", SqlDbType.Int).Value = vehiculo.Anio;
                    comandoVehiculo.Parameters.Add("@Kilometraje", SqlDbType.Int).Value = vehiculo.Kilometraje;
                    m.IdVehiculo = Convert.ToInt32(await comandoVehiculo.ExecuteScalarAsync());
                }

                var id = await InsertarMantenimientoAsync(conexion, transaccion, m);
                await transaccion.CommitAsync();
                return id;
            }
            catch
            {
                await transaccion.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> ActualizarAsync(Mantenimiento m)
        {
            const string sql = @"
                UPDATE dbo.Mantenimientos
                SET IdVehiculo          = @IdVehiculo,
                    IdTipoMantenimiento = @IdTipo,
                    Fecha               = @Fecha,
                    Hora                = @Hora,
                    Kilometraje         = @Kilometraje,
                    Estado              = @Estado,
                    Observaciones       = @Observaciones
                WHERE Id = @Id";

            using var conexion = CrearConexion();
            using var comando = new SqlCommand(sql, conexion);
            AgregarParametros(comando, m);
            comando.Parameters.AddWithValue("@Id", m.Id);
            await conexion.OpenAsync();
            return await comando.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> CambiarEstadoAsync(int id, string estado)
        {
            const string sql = "UPDATE dbo.Mantenimientos SET Estado = @Estado WHERE Id = @Id";

            using var conexion = CrearConexion();
            using var comando = new SqlCommand(sql, conexion);
            comando.Parameters.Add("@Estado", SqlDbType.NVarChar, 20).Value = estado;
            comando.Parameters.AddWithValue("@Id", id);
            await conexion.OpenAsync();
            return await comando.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> EliminarAsync(int id)
        {
            const string sql = "DELETE FROM dbo.Mantenimientos WHERE Id = @Id";

            using var conexion = CrearConexion();
            using var comando = new SqlCommand(sql, conexion);
            comando.Parameters.AddWithValue("@Id", id);
            await conexion.OpenAsync();
            return await comando.ExecuteNonQueryAsync() > 0;
        }

        private static async Task<int> InsertarMantenimientoAsync(
            SqlConnection conexion,
            SqlTransaction? transaction,
            Mantenimiento m)
        {
            const string sql = @"
                INSERT INTO dbo.Mantenimientos
                    (IdVehiculo, IdTipoMantenimiento, Fecha, Hora, Kilometraje, Estado, Observaciones)
                OUTPUT INSERTED.Id
                VALUES
                    (@IdVehiculo, @IdTipo, @Fecha, @Hora, @Kilometraje, @Estado, @Observaciones)";

            using var comando = new SqlCommand(sql, conexion, transaction);
            AgregarParametros(comando, m);
            return Convert.ToInt32(await comando.ExecuteScalarAsync());
        }

        // Parámetros con tipo explícito (Date, Time, NVarChar) para evitar conversiones raras.
        private static void AgregarParametros(SqlCommand comando, Mantenimiento m)
        {
            comando.Parameters.Add("@IdVehiculo", SqlDbType.Int).Value = m.IdVehiculo;
            comando.Parameters.Add("@IdTipo", SqlDbType.Int).Value = m.IdTipoMantenimiento;
            comando.Parameters.Add("@Fecha", SqlDbType.Date).Value = m.Fecha.Date;
            comando.Parameters.Add("@Hora", SqlDbType.Time).Value = m.Hora;
            comando.Parameters.Add("@Kilometraje", SqlDbType.Int).Value = m.Kilometraje;
            comando.Parameters.Add("@Estado", SqlDbType.NVarChar, 20).Value = m.Estado;
            comando.Parameters.Add("@Observaciones", SqlDbType.NVarChar, 300).Value =
                string.IsNullOrWhiteSpace(m.Observaciones) ? DBNull.Value : m.Observaciones.Trim();
        }

        private static Mantenimiento Mapear(SqlDataReader r)
        {
            var posObs = r.GetOrdinal("Observaciones");
            return new Mantenimiento
            {
                Id = r.GetInt32(r.GetOrdinal("Id")),
                IdVehiculo = r.GetInt32(r.GetOrdinal("IdVehiculo")),
                IdTipoMantenimiento = r.GetInt32(r.GetOrdinal("IdTipoMantenimiento")),
                Fecha = r.GetDateTime(r.GetOrdinal("Fecha")),
                Hora = r.GetTimeSpan(r.GetOrdinal("Hora")),
                Kilometraje = r.GetInt32(r.GetOrdinal("Kilometraje")),
                Estado = r.GetString(r.GetOrdinal("Estado")),
                Observaciones = r.IsDBNull(posObs) ? null : r.GetString(posObs),
                Placa = r.GetString(r.GetOrdinal("Placa")),
                Marca = r.GetString(r.GetOrdinal("Marca")),
                Modelo = r.GetString(r.GetOrdinal("Modelo")),
                TipoNombre = r.GetString(r.GetOrdinal("TipoNombre"))
            };
        }
    }
}
