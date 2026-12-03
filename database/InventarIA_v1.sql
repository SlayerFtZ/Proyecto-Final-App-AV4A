-- ============================================================
-- InventarIA — Script de creación de base de datos
-- Base de datos: SQL Server 2019+
-- Idempotente: elimina y recrea objetos en orden seguro.
-- Ejecutar completo cada vez que se necesite reiniciar la base.
--
-- Modelo multiusuario: cada registro pertenece a un usuario
-- (Usuarios.IdUsuario). DetalleVenta hereda el dueño de Ventas.
-- Los usuarios se registran solos al hacer login con Google.
-- ============================================================

CREATE DATABASE InventarIA;
GO

USE InventarIA;
GO

-- ------------------------------------------------------------
-- Usuarios: se crean/actualizan desde POST /api/auth/google
-- ------------------------------------------------------------
CREATE TABLE Usuarios (
    IdUsuario      INT IDENTITY(1,1) PRIMARY KEY,
    GoogleSub      VARCHAR(255)  NOT NULL,     
    Email          NVARCHAR(255) NOT NULL,
    Nombre         NVARCHAR(150) NULL,
    FotoUrl        NVARCHAR(500) NULL,
    FechaRegistro  DATETIME2     NOT NULL DEFAULT SYSDATETIME(),
    UltimoAcceso   DATETIME2     NOT NULL DEFAULT SYSDATETIME(),
    CONSTRAINT UQ_Usuarios_GoogleSub UNIQUE (GoogleSub)
);
GO

-- ------------------------------------------------------------
-- Categorias (por usuario)
-- ------------------------------------------------------------
CREATE TABLE Categorias (
    IdCategoria  INT           IDENTITY(1,1) PRIMARY KEY,
    IdUsuario    INT           NOT NULL,
    Nombre       NVARCHAR(100) NOT NULL,
    Descripcion  NVARCHAR(255) NULL,
    CONSTRAINT FK_Categorias_Usuarios
        FOREIGN KEY (IdUsuario) REFERENCES Usuarios(IdUsuario),
    CONSTRAINT UQ_Categorias_Usuario_Nombre UNIQUE (IdUsuario, Nombre)
);
GO

-- ------------------------------------------------------------
-- Proveedores (por usuario)
-- ------------------------------------------------------------
CREATE TABLE Proveedores (
    IdProveedor  INT           IDENTITY(1,1) PRIMARY KEY,
    IdUsuario    INT           NOT NULL,
    Nombre       NVARCHAR(150) NOT NULL,
    Telefono     NVARCHAR(20)  NULL,
    Correo       NVARCHAR(150) NULL,
    CONSTRAINT FK_Proveedores_Usuarios
        FOREIGN KEY (IdUsuario) REFERENCES Usuarios(IdUsuario)
);
GO

CREATE INDEX IX_Proveedores_IdUsuario ON Proveedores (IdUsuario);
GO

-- ------------------------------------------------------------
-- Productos (por usuario)
-- La categoría y el proveedor deben ser del mismo usuario:
-- eso se valida en el backend (ProductService).
-- ------------------------------------------------------------
CREATE TABLE Productos (
    IdProducto     INT            IDENTITY(1,1) PRIMARY KEY,
    IdUsuario      INT            NOT NULL,
    CodigoBarras   NVARCHAR(20)   NOT NULL,
    Nombre         NVARCHAR(150)  NOT NULL,
    Descripcion    NVARCHAR(500)  NULL,
    Precio         DECIMAL(10,2)  NOT NULL,
    Stock          INT            NOT NULL,
    StockMinimo    INT            NOT NULL DEFAULT 5,
    Tipo           NVARCHAR(20)   NOT NULL,
    FechaCaducidad DATE           NULL,       
    MesesGarantia  INT            NULL,       
    Talla          NVARCHAR(10)   NULL,       
    IdCategoria    INT            NOT NULL,
    IdProveedor    INT            NOT NULL,
    CONSTRAINT FK_Productos_Usuarios
        FOREIGN KEY (IdUsuario)   REFERENCES Usuarios(IdUsuario),
    CONSTRAINT FK_Productos_Categorias
        FOREIGN KEY (IdCategoria) REFERENCES Categorias(IdCategoria),
    CONSTRAINT FK_Productos_Proveedores
        FOREIGN KEY (IdProveedor) REFERENCES Proveedores(IdProveedor),
    -- Código de barras único por usuario (antes era único global)
    CONSTRAINT UQ_Productos_Usuario_CodigoBarras UNIQUE (IdUsuario, CodigoBarras),
    CONSTRAINT CK_Productos_Precio        CHECK (Precio > 0),
    CONSTRAINT CK_Productos_Stock         CHECK (Stock >= 0),
    CONSTRAINT CK_Productos_StockMinimo   CHECK (StockMinimo >= 0),
    CONSTRAINT CK_Productos_Tipo          CHECK (Tipo IN ('Perecedero', 'Electronico', 'Ropa'))
);
GO

CREATE INDEX IX_Productos_IdCategoria ON Productos (IdCategoria);
CREATE INDEX IX_Productos_IdProveedor ON Productos (IdProveedor);
GO

-- ------------------------------------------------------------
-- Ventas (por usuario)
-- ------------------------------------------------------------
CREATE TABLE Ventas (
    IdVenta    INT            IDENTITY(1,1) PRIMARY KEY,
    IdUsuario  INT            NOT NULL,
    Fecha      DATETIME2      NOT NULL DEFAULT SYSDATETIME(),
    Total      DECIMAL(12,2)  NOT NULL,
    CONSTRAINT FK_Ventas_Usuarios
        FOREIGN KEY (IdUsuario) REFERENCES Usuarios(IdUsuario),
    CONSTRAINT CK_Ventas_Total CHECK (Total >= 0)
);
GO

-- Reportes y resumen del día filtran por usuario + fecha
CREATE INDEX IX_Ventas_IdUsuario_Fecha ON Ventas (IdUsuario, Fecha);
GO

-- ------------------------------------------------------------
-- DetalleVenta (hereda el usuario de Ventas)
-- ------------------------------------------------------------
CREATE TABLE DetalleVenta (
    IdDetalle      INT           IDENTITY(1,1) PRIMARY KEY,
    IdVenta        INT           NOT NULL,
    IdProducto     INT           NOT NULL,
    Cantidad       INT           NOT NULL,
    PrecioUnitario DECIMAL(10,2) NOT NULL,
    CONSTRAINT FK_DetalleVenta_Ventas
        FOREIGN KEY (IdVenta)    REFERENCES Ventas(IdVenta) ON DELETE CASCADE,
    CONSTRAINT FK_DetalleVenta_Productos
        FOREIGN KEY (IdProducto) REFERENCES Productos(IdProducto),
    CONSTRAINT CK_DetalleVenta_Cantidad       CHECK (Cantidad > 0),
    CONSTRAINT CK_DetalleVenta_PrecioUnitario CHECK (PrecioUnitario > 0)
);
GO

CREATE INDEX IX_DetalleVenta_IdVenta    ON DetalleVenta (IdVenta);
CREATE INDEX IX_DetalleVenta_IdProducto ON DetalleVenta (IdProducto);
GO

-- ------------------------------------------------------------
-- ResumenesIA: historial de resúmenes generados por IA (por usuario)
-- ------------------------------------------------------------
CREATE TABLE ResumenesIA (
    IdResumen  INT           IDENTITY(1,1) PRIMARY KEY,
    IdUsuario  INT           NOT NULL,
    Fecha      DATETIME2     NOT NULL DEFAULT SYSDATETIME(),
    Texto      NVARCHAR(MAX) NOT NULL,
    CONSTRAINT FK_ResumenesIA_Usuarios
        FOREIGN KEY (IdUsuario) REFERENCES Usuarios(IdUsuario)
);
GO

CREATE INDEX IX_ResumenesIA_IdUsuario_Fecha ON ResumenesIA (IdUsuario, Fecha);
GO

-- ============================================================
-- VERIFICACIÓN: tablas, llaves foráneas y restricciones únicas
-- ============================================================
SELECT t.name AS Tabla
FROM sys.tables t
ORDER BY t.name;

SELECT
    fk.name                              AS LlaveForanea,
    OBJECT_NAME(fk.parent_object_id)     AS Tabla,
    OBJECT_NAME(fk.referenced_object_id) AS Referencia
FROM sys.foreign_keys fk
ORDER BY Tabla, LlaveForanea;
GO

-- ============================================================
-- LOGIN DE LA APLICACIÓN (idempotente)
-- Reemplaza <CAMBIAR_PASSWORD> antes de ejecutar y NO subas
-- la contraseña real a GitHub.
-- ============================================================
USE master;
GO

IF NOT EXISTS (SELECT 1 FROM sys.server_principals WHERE name = N'inventaria_user')
BEGIN
    CREATE LOGIN inventaria_user
        WITH PASSWORD = '10122001',
        CHECK_POLICY = OFF,
        CHECK_EXPIRATION = OFF;
END
GO

USE InventarIA;
GO

IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = N'inventaria_user')
BEGIN
    CREATE USER inventaria_user FOR LOGIN inventaria_user;
END
GO

ALTER ROLE db_datareader ADD MEMBER inventaria_user;
ALTER ROLE db_datawriter ADD MEMBER inventaria_user;
GO

SELECT
    @@SERVERNAME                       AS Servidor,
    SERVERPROPERTY('InstanceName')     AS Instancia,
    SERVERPROPERTY('ProductVersion')   AS Version,
    DB_NAME()                          AS BaseActual,
    (SELECT local_tcp_port
       FROM sys.dm_exec_connections
      WHERE session_id = @@SPID)       AS PuertoTCP;

      select * from Categorias;
      select * from Usuarios;
      select * from Proveedores;
      select * from Productos;


USE InventarIA;
GO

SET NOCOUNT ON;


DECLARE @Email     NVARCHAR(255) = NULL;
DECLARE @IdUsuario INT;

IF @Email IS NOT NULL
    SELECT @IdUsuario = IdUsuario FROM Usuarios WHERE Email = @Email;
ELSE
    SELECT TOP 1 @IdUsuario = IdUsuario FROM Usuarios ORDER BY UltimoAcceso DESC;

IF @IdUsuario IS NULL
BEGIN
    RAISERROR(N'No se encontró el usuario. Inicia sesión una vez con Google en la app (o revisa @Email) y vuelve a ejecutar.', 16, 1);
    RETURN;
END

PRINT N'Usuario: IdUsuario = ' + CAST(@IdUsuario AS NVARCHAR(10));

-- ------------------------------------------------------------
-- 2. Categorías (8)
--    Los nombres deben coincidir con la columna "categoria" del CSV.
-- ------------------------------------------------------------
DECLARE @Categorias TABLE (Nombre NVARCHAR(100) NOT NULL, Descripcion NVARCHAR(255) NULL);

INSERT INTO @Categorias (Nombre, Descripcion) VALUES
    (N'Lácteos',               N'Leche, quesos, yogurt y derivados'),
    (N'Bebidas',               N'Refrescos, aguas, jugos y bebidas embotelladas'),
    (N'Panadería',             N'Pan, tortillas, cereales, galletas y harinas'),
    (N'Botanas y Dulces',      N'Botanas, chocolates, dulces y golosinas'),
    (N'Frutas y Verduras',     N'Frutas y verduras frescas'),
    (N'Electrónica',           N'Electrónicos, accesorios y consumibles eléctricos'),
    (N'Accesorios de Cómputo', N'Periféricos, almacenamiento, redes y consumibles de cómputo'),
    (N'Ropa y Calzado',        N'Ropa, calzado y accesorios de vestir');

INSERT INTO Categorias (IdUsuario, Nombre, Descripcion)
SELECT @IdUsuario, c.Nombre, c.Descripcion
  FROM @Categorias c
 WHERE NOT EXISTS (SELECT 1
                     FROM Categorias x
                    WHERE x.IdUsuario = @IdUsuario
                      AND x.Nombre = c.Nombre);

PRINT N'Categorías nuevas: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

-- ------------------------------------------------------------
-- 3. Proveedores (6)
--    Los nombres deben coincidir con la columna "proveedor" del CSV.
-- ------------------------------------------------------------
DECLARE @Proveedores TABLE (Nombre NVARCHAR(150) NOT NULL, Telefono NVARCHAR(20) NULL, Correo NVARCHAR(150) NULL);

INSERT INTO @Proveedores (Nombre, Telefono, Correo) VALUES
    (N'Distribuidora Norte S.A.',    N'2311001000', N'contacto@disnorte.mx'),
    (N'Electro Importaciones MX',    N'2312002000', N'ventas@electroimport.mx'),
    (N'Moda Express',                N'2313003000', N'pedidos@modaexpress.mx'),
    (N'Alimentos del Valle',         N'2314004000', N'ventas@alimentosvalle.mx'),
    (N'Bebidas del Centro',          N'2315005000', N'pedidos@bebidascentro.mx'),
    (N'Tecno Accesorios del Golfo',  N'2316006000', N'ventas@tecnogolfo.mx');

INSERT INTO Proveedores (IdUsuario, Nombre, Telefono, Correo)
SELECT @IdUsuario, p.Nombre, p.Telefono, p.Correo
  FROM @Proveedores p
 WHERE NOT EXISTS (SELECT 1
                     FROM Proveedores x
                    WHERE x.IdUsuario = @IdUsuario
                      AND x.Nombre = p.Nombre);

PRINT N'Proveedores nuevos: ' + CAST(@@ROWCOUNT AS NVARCHAR(10));

-- ------------------------------------------------------------
-- 4. Verificación: ids que quedaron para este usuario
--    (útiles si pruebas el endpoint con JSON, donde se usan ids)
-- ------------------------------------------------------------
SELECT IdCategoria AS Id, Nombre AS Categoria
  FROM Categorias
 WHERE IdUsuario = @IdUsuario
 ORDER BY IdCategoria;

SELECT IdProveedor AS Id, Nombre AS Proveedor
  FROM Proveedores
 WHERE IdUsuario = @IdUsuario
 ORDER BY IdProveedor;
GO
