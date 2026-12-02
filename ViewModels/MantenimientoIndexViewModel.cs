using MundoMotrizJC.Models;

namespace MundoMotrizJC.ViewModels
{
    public class MantenimientoIndexViewModel
    {
        public List<Mantenimiento> Mantenimientos { get; set; } = new();
        public Dictionary<string, int> ConteoPorEstado { get; set; } = new();
        public string? Buscar { get; set; }
        public string? EstadoFiltro { get; set; }
        public string[] Estados => EstadosMantenimiento.Todos;
    }
}