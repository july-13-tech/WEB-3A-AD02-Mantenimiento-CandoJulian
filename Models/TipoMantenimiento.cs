namespace MundoMotrizJC.Models
{
    /// <summary>Tabla TiposMantenimiento (catálogo).</summary>
    public class TipoMantenimiento
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public string Categoria { get; set; } = string.Empty;
        public decimal PrecioDesde { get; set; }
        public string Icono { get; set; } = string.Empty;
    }
}
