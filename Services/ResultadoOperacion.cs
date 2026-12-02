namespace MundoMotrizJC.Services
{
    public class ResultadoOperacion
    {
        public bool Exito { get; private set; }
        public string Mensaje { get; private set; } = string.Empty;
        public int? Id { get; private set; }

        // Clave = nombre de la propiedad del formulario (IdVehiculo, Fecha, Hora...)
        public Dictionary<string, string> Errores { get; private set; } = new();

        public static ResultadoOperacion Ok(string mensaje, int? id = null) =>
            new() { Exito = true, Mensaje = mensaje, Id = id };

        public static ResultadoOperacion Fallo(string mensaje) =>
            new() { Exito = false, Mensaje = mensaje };

        public static ResultadoOperacion FalloValidacion(Dictionary<string, string> errores) =>
            new() { Exito = false, Mensaje = "Revisa los datos ingresados.", Errores = errores };
    }
}