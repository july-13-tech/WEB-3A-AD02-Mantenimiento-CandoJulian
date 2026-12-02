IF DB_ID(N'MundoMotrizJC') IS NULL
    CREATE DATABASE MundoMotrizJC;
GO

USE MundoMotrizJC;
GO


-- Vehículos: la placa es única
IF OBJECT_ID(N'dbo.Vehiculos', N'U') IS NULL
CREATE TABLE dbo.Vehiculos (
    Id          INT IDENTITY(1,1)  NOT NULL,
    Placa       NVARCHAR(8)        NOT NULL,
    Marca       NVARCHAR(30)       NOT NULL,
    Modelo      NVARCHAR(30)       NOT NULL,
    Anio        INT                NOT NULL,
    Kilometraje INT                NOT NULL CONSTRAINT DF_Vehiculos_Km DEFAULT (0),
    CONSTRAINT PK_Vehiculos        PRIMARY KEY (Id),
    CONSTRAINT UQ_Vehiculos_Placa  UNIQUE (Placa),
    CONSTRAINT CK_Vehiculos_Anio   CHECK (Anio BETWEEN 1980 AND 2100),
    CONSTRAINT CK_Vehiculos_Km     CHECK (Kilometraje >= 0)
);
GO

-- Catálogo de tipos de mantenimiento (los 8 servicios del AD01)
IF OBJECT_ID(N'dbo.TiposMantenimiento', N'U') IS NULL
CREATE TABLE dbo.TiposMantenimiento (
    Id          INT IDENTITY(1,1)  NOT NULL,
    Nombre      NVARCHAR(60)       NOT NULL,
    Descripcion NVARCHAR(200)      NULL,
    Categoria   NVARCHAR(30)       NOT NULL CONSTRAINT DF_Tipos_Categoria DEFAULT (N'General'),
    PrecioDesde DECIMAL(8,2)       NOT NULL CONSTRAINT DF_Tipos_Precio DEFAULT (0),
    Icono       NVARCHAR(40)       NOT NULL CONSTRAINT DF_Tipos_Icono DEFAULT (N'bi-wrench'),
    CONSTRAINT PK_TiposMantenimiento        PRIMARY KEY (Id),
    CONSTRAINT UQ_TiposMantenimiento_Nombre UNIQUE (Nombre),
    CONSTRAINT CK_Tipos_Precio              CHECK (PrecioDesde >= 0)
);
GO

-- Mantenimientos: relación 1:N con Vehiculos y con TiposMantenimiento
IF OBJECT_ID(N'dbo.Mantenimientos', N'U') IS NULL
CREATE TABLE dbo.Mantenimientos (
    Id                  INT IDENTITY(1,1)  NOT NULL,
    IdVehiculo          INT                NOT NULL,
    IdTipoMantenimiento INT                NOT NULL,
    Fecha               DATE               NOT NULL,
    Hora                TIME(0)            NOT NULL,
    Kilometraje         INT                NOT NULL,
    Estado              NVARCHAR(20)       NOT NULL CONSTRAINT DF_Mant_Estado DEFAULT (N'Pendiente'),
    Observaciones       NVARCHAR(300)      NULL,
    CONSTRAINT PK_Mantenimientos PRIMARY KEY (Id),
    CONSTRAINT FK_Mant_Vehiculo  FOREIGN KEY (IdVehiculo)
        REFERENCES dbo.Vehiculos (Id),
    CONSTRAINT FK_Mant_Tipo      FOREIGN KEY (IdTipoMantenimiento)
        REFERENCES dbo.TiposMantenimiento (Id),
    CONSTRAINT CK_Mant_Km        CHECK (Kilometraje >= 0),
    CONSTRAINT CK_Mant_Estado    CHECK (Estado IN (N'Pendiente', N'En revisión', N'En proceso', N'Finalizado', N'Cancelado'))
);
GO

-- Índices para acelerar los JOIN del listado
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Mant_Vehiculo')
    CREATE INDEX IX_Mant_Vehiculo ON dbo.Mantenimientos (IdVehiculo);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Mant_Tipo')
    CREATE INDEX IX_Mant_Tipo ON dbo.Mantenimientos (IdTipoMantenimiento);
GO


IF NOT EXISTS (SELECT 1 FROM dbo.Vehiculos)
INSERT INTO dbo.Vehiculos (Placa, Marca, Modelo, Anio, Kilometraje) VALUES
    (N'PBA-1234', N'Chevrolet', N'Sail',     2018, 45000),
    (N'PCD-5678', N'Kia',       N'Rio',      2020, 32000),
    (N'PEF-9012', N'Toyota',    N'Hilux',    2019, 78000),
    (N'PGH-3456', N'Hyundai',   N'Tucson',   2021, 21000),
    (N'PIJ-7890', N'Mazda',     N'CX-5',     2017, 96000),
    (N'PKL-2468', N'Nissan',    N'Sentra',   2016, 120500);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.TiposMantenimiento)
INSERT INTO dbo.TiposMantenimiento (Nombre, Descripcion, Categoria, PrecioDesde, Icono) VALUES
    (N'Cambio de aceite',        N'Aceite sintético y cambio de filtro.',            N'Motor',      35, N'bi-droplet-half'),
    (N'Alineación y balanceo',   N'Mejora la estabilidad y el desgaste de llantas.', N'Suspensión', 25, N'bi-record-circle'),
    (N'Revisión de frenos',      N'Inspección y cambio de pastillas y discos.',      N'Seguridad',  40, N'bi-disc'),
    (N'Cambio de batería',       N'Diagnóstico y reemplazo de batería.',             N'Eléctrico',  30, N'bi-battery-charging'),
    (N'Diagnóstico con scanner', N'Lectura de códigos de falla del vehículo.',       N'Eléctrico',  20, N'bi-cpu'),
    (N'Afinamiento de motor',    N'Bujías, filtros y calibración general.',          N'Motor',      80, N'bi-gear-wide-connected'),
    (N'Revisión de suspensión',  N'Amortiguadores, rótulas y terminales.',           N'Suspensión', 45, N'bi-arrows-vertical'),
    (N'Aire acondicionado',      N'Carga de gas y limpieza del sistema.',            N'Confort',    50, N'bi-snow');
GO

-- Mantenimientos de ejemplo para ver el listado desde el primer arranque
IF NOT EXISTS (SELECT 1 FROM dbo.Mantenimientos)
INSERT INTO dbo.Mantenimientos (IdVehiculo, IdTipoMantenimiento, Fecha, Hora, Kilometraje, Estado, Observaciones)
SELECT v.Id, t.Id, x.Fecha, x.Hora, x.Km, x.Estado, x.Obs
FROM (VALUES
    (N'PBA-1234', N'Cambio de aceite',      CAST('2026-12-10' AS DATE), CAST('09:00' AS TIME(0)), 45200, N'Pendiente',   N'Cambio de aceite sintético 5W-30.'),
    (N'PCD-5678', N'Revisión de frenos',    CAST('2026-12-11' AS DATE), CAST('10:30' AS TIME(0)), 32100, N'En revisión', N'Ruido al frenar.'),
    (N'PEF-9012', N'Alineación y balanceo', CAST('2026-12-12' AS DATE), CAST('14:00' AS TIME(0)), 78050, N'En proceso',  NULL),
    (N'PGH-3456', N'Aire acondicionado',    CAST('2026-11-20' AS DATE), CAST('11:00' AS TIME(0)), 20900, N'Finalizado',  N'Recarga de gas realizada.')
) AS x (Placa, Tipo, Fecha, Hora, Km, Estado, Obs)
JOIN dbo.Vehiculos          v ON v.Placa  = x.Placa
JOIN dbo.TiposMantenimiento t ON t.Nombre = x.Tipo;
GO

/* 3. VERIFICACIÓN RÁPIDA */
SELECT m.Id, v.Placa, t.Nombre AS Tipo, m.Fecha, m.Hora, m.Kilometraje, m.Estado, m.Observaciones
FROM dbo.Mantenimientos m
JOIN dbo.Vehiculos          v ON v.Id = m.IdVehiculo
JOIN dbo.TiposMantenimiento t ON t.Id = m.IdTipoMantenimiento
ORDER BY m.Fecha, m.Hora;
GO
