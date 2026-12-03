# Mundo Motriz JC — AD02 CRUD de mantenimientos

Aplicación ASP.NET Core MVC para registrar y administrar mantenimientos automotrices. Usa arquitectura de presentación, negocio y datos, con ADO.NET (`Microsoft.Data.SqlClient`) y SQL Server.

## Requisitos

- .NET 10 SDK.
- SQL Server (local o SQL Server Express) y SQL Server Management Studio, o una herramienta equivalente.

## Instalación y ejecución

1. Clona o descarga este repositorio.
2. Abre `BaseDeDatos/01_MundoMotriz_AD02.sql` en SQL Server Management Studio y ejecuta el script. Crea `MundoMotrizJC`, las tablas relacionadas y datos de ejemplo (6 vehículos, 8 tipos de mantenimiento y mantenimientos iniciales).
3. Revisa `ConnectionStrings:MundoMotrizJC` en `appsettings.json`. La configuración incluida usa autenticación integrada y `localhost`. Para SQL Server Express, cambia `Server=localhost` por `Server=.\SQLEXPRESS` si esa es la instancia instalada. No agregues credenciales personales al repositorio.
4. Desde la carpeta del proyecto, ejecuta:

   ```powershell
   dotnet restore
   dotnet run
   ```

5. Abre en el navegador la URL que indique la consola. Usa la sección **Mantenimientos** para registrar, consultar, editar, eliminar y cambiar el estado.

## Alcance implementado

- Listado con búsqueda y filtro por estado, y operaciones CRUD de mantenimientos.
- Combobox de vehículo y tipo cargados desde SQL Server: muestran placa/descripción y nombre respectivamente, y envían sus claves foráneas. Al editar se seleccionan los valores guardados; ante errores del formulario se vuelven a cargar los catálogos.
- En **Nuevo mantenimiento** se puede seleccionar un vehículo existente o registrar uno nuevo ingresando marca, modelo, placa, kilometraje y año. El vehículo y el mantenimiento se guardan juntos en una transacción.
- Validación de campos, reglas de fecha/hora y kilometraje, y comprobación de las claves foráneas en el servidor.
- Confirmación antes de eliminar y mensajes de resultado.
- No se requiere CRUD adicional para los catálogos ni inicio de sesión para esta actividad.

## Verificación manual sugerida

1. Cambia o agrega un registro de vehículo o tipo en SQL Server, recarga **Nuevo mantenimiento** y confirma que aparece en el combobox.
2. Elige **Registrar un vehículo nuevo**, completa sus datos y el mantenimiento, y comprueba que ambos aparecen guardados.
3. Intenta registrar una placa ya existente; debe mostrar un mensaje y no guardar el mantenimiento.
4. Registra un mantenimiento válido con un vehículo existente y comprueba que aparece en el listado.
5. Envía el formulario sin campos obligatorios o con una clave foránea inexistente; debe rechazarlo y mostrar el mensaje correspondiente.
6. Edita un registro y confirma que los combobox conservan los valores actuales y que los cambios se guardan.
7. Cancela y luego confirma la eliminación para comprobar ambos resultados.
8. Reinicia la aplicación y verifica que los datos persisten en SQL Server.

## Registro de asistencia de IA y recursos

- Asistencia: GitHub Copilot en Visual Studio. Solicitud: contrastar el proyecto con `AD02_CRUD_Mantenimientos.pdf`, reparar la vista de creación, comprobar los combobox y añadir el registro conjunto de vehículo y mantenimiento.
- Ajustes y verificación: los catálogos se obtienen desde SQL Server; se añadió el alta transaccional de vehículo y mantenimiento, validación de datos y de placas duplicadas. `dotnet build` compiló con 0 advertencias y 0 errores; se probó el alta en la aplicación y se retiró el registro temporal de prueba.
- Recurso de la actividad: `AD02_CRUD_Mantenimientos.pdf`, proporcionado para este deber. No se consultaron recursos externos adicionales para esta revisión.
