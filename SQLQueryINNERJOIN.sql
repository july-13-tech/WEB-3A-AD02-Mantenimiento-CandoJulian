use MundoMotrizJC
select * from Mantenimientos
select * from TiposMantenimiento
select * from Vehiculos


select 
vehiculo.Placa,
vehiculo.Marca,
vehiculo.Modelo,
tiposmantenimiento.Nombre,
tiposmantenimiento.Descripcion,
tiposmantenimiento.Categoria,
mantenimientos.*

from 
Mantenimientos mantenimientos
inner join Vehiculos vehiculo on mantenimientos.IdVehiculo = vehiculo.Id
inner join TiposMantenimiento tiposmantenimiento on mantenimientos.IdTipoMantenimiento = tiposmantenimiento.Id 