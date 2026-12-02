namespace MundoMotrizJC.Models
{
    /// <summary>Tabla Vehiculos.</summary>
    public class Vehiculo
    {
        public int Id { get; set; }
        public string Placa { get; set; } = string.Empty;
        public string Marca { get; set; } = string.Empty;
        public string Modelo { get; set; } = string.Empty;
        public int Anio { get; set; }
        public int Kilometraje { get; set; }

        /// <summary>Texto para el combobox: "PBA-1234 - Chevrolet Sail".</summary>
        public string Descripcion => $"{Placa} - {Marca} {Modelo}";
    }
}
