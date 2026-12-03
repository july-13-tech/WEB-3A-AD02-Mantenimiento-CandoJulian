using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using MundoMotrizJC.Models;

namespace MundoMotrizJC.ViewModels
{
    public class MantenimientoFormViewModel
    {
        public int Id { get; set; }

        public bool RegistrarVehiculoNuevo { get; set; }

        [Required(ErrorMessage = "Selecciona un vehículo.")]
        [Display(Name = "Vehículo")]
        public int? IdVehiculo { get; set; }

        [Required(ErrorMessage = "Ingresa la marca del vehículo.")]
        [StringLength(30, ErrorMessage = "La marca admite máximo 30 caracteres.")]
        public string? Marca { get; set; }

        [Required(ErrorMessage = "Ingresa el modelo del vehículo.")]
        [StringLength(30, ErrorMessage = "El modelo admite máximo 30 caracteres.")]
        public string? Modelo { get; set; }

        [Required(ErrorMessage = "Ingresa la placa del vehículo.")]
        [StringLength(8, ErrorMessage = "La placa admite máximo 8 caracteres.")]
        public string? Placa { get; set; }

        [Required(ErrorMessage = "Ingresa el kilometraje actual del vehículo.")]
        [Range(0, int.MaxValue, ErrorMessage = "El kilometraje del vehículo no puede ser negativo.")]
        public int? KilometrajeVehiculo { get; set; }

        [Required(ErrorMessage = "Ingresa el año del vehículo.")]
        [Range(1980, 2100, ErrorMessage = "El año debe estar entre 1980 y 2100.")]
        public int? Anio { get; set; }

        [Required(ErrorMessage = "Selecciona un tipo de mantenimiento.")]
        [Display(Name = "Tipo de mantenimiento")]
        public int? IdTipoMantenimiento { get; set; }

        [Required(ErrorMessage = "Selecciona una fecha.")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime? Fecha { get; set; }

        [Required(ErrorMessage = "Selecciona una hora.")]
        [DataType(DataType.Time)]
        [DisplayFormat(DataFormatString = "{0:hh\\:mm}", ApplyFormatInEditMode = true)]
        public TimeSpan? Hora { get; set; }

        [Required(ErrorMessage = "El kilometraje es obligatorio.")]
        public int? Kilometraje { get; set; }

        [Required(ErrorMessage = "Selecciona un estado.")]
        public string Estado { get; set; } = EstadosMantenimiento.Pendiente;

        [StringLength(300, ErrorMessage = "Máximo 300 caracteres.")]
        public string? Observaciones { get; set; }

        // Catálogos para los combobox (se llenan desde la BD, nunca desde HTML fijo)
        public SelectList? Vehiculos { get; set; }
        public SelectList? Tipos { get; set; }
        public string[] Estados => EstadosMantenimiento.Todos;

        public bool EsEdicion => Id > 0;

        public Vehiculo CrearVehiculo() => new()
        {
            Marca = Marca?.Trim() ?? string.Empty,
            Modelo = Modelo?.Trim() ?? string.Empty,
            Placa = Placa?.Trim().ToUpperInvariant() ?? string.Empty,
            Kilometraje = KilometrajeVehiculo ?? 0,
            Anio = Anio ?? 0
        };

        public Mantenimiento ToModel() => new()
        {
            Id = Id,
            IdVehiculo = IdVehiculo ?? 0,
            IdTipoMantenimiento = IdTipoMantenimiento ?? 0,
            Fecha = Fecha ?? default,
            Hora = Hora ?? TimeSpan.Zero,
            Kilometraje = Kilometraje ?? 0,
            Estado = Estado,
            Observaciones = Observaciones
        };

        public static MantenimientoFormViewModel FromModel(Mantenimiento m) => new()
        {
            Id = m.Id,
            IdVehiculo = m.IdVehiculo,
            IdTipoMantenimiento = m.IdTipoMantenimiento,
            Fecha = m.Fecha,
            Hora = m.Hora,
            Kilometraje = m.Kilometraje,
            Estado = m.Estado,
            Observaciones = m.Observaciones
        };
    }
}