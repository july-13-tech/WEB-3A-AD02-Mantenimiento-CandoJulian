namespace MundoMotrizJC.Models
{
    /// <summary>
    /// Tabla Mantenimientos. Las propiedades "de lectura" (Placa, Marca, Modelo,
    /// TipoNombre) se llenan con un JOIN en el listado, para mostrar nombres
    /// y no solamente identificadores.
    /// </summary>
    public class Mantenimiento
    {
        public int Id { get; set; }
        public int IdVehiculo { get; set; }
        public int IdTipoMantenimiento { get; set; }
        public DateTime Fecha { get; set; }
        public TimeSpan Hora { get; set; }
        public int Kilometraje { get; set; }
        public string Estado { get; set; } = "Pendiente";
        public string? Observaciones { get; set; }

        // Datos relacionados (solo lectura, vienen del JOIN)
        public string Placa { get; set; } = string.Empty;
        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public string TipoNombre { get; set; } = string.Empty;
    }

    /// <summary>Estados permitidos (deben coincidir con el CHECK de la BD).</summary>
    public static class EstadosMantenimiento
    {
        public const string Pendiente = "Pendiente";
        public const string EnRevision = "En revisión";
        public const string EnProceso = "En proceso";
        public const string Finalizado = "Finalizado";
        public const string Cancelado = "Cancelado";

        public static readonly string[] Todos =
            { Pendiente, EnRevision, EnProceso, Finalizado, Cancelado };

        /// <summary>Color de Bootstrap para el badge de cada estado (igual que el AD01).</summary>
        public static string Color(string estado) => estado switch
        {
            Pendiente => "warning",
            EnRevision => "info",
            EnProceso => "primary",
            Finalizado => "success",
            Cancelado => "danger",
            _ => "secondary"
        };
    }
}
