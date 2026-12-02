using Microsoft.Data.SqlClient;

namespace MundoMotrizJC.Repositories
{
    /// <summary>
    /// Clase base de la capa de datos: lee la cadena de conexión de appsettings.json
    /// y entrega conexiones nuevas. Cada método abre y cierra la suya con "using".
    /// </summary>
    public abstract class BaseRepository
    {
        private readonly string _cadenaConexion;

        protected BaseRepository(IConfiguration configuracion)
        {
            _cadenaConexion = configuracion.GetConnectionString("MundoMotrizJC")
                ?? throw new InvalidOperationException(
                    "Falta la cadena de conexión 'MundoMotrizJC' en appsettings.json.");
        }

        protected SqlConnection CrearConexion() => new SqlConnection(_cadenaConexion);
    }
}
