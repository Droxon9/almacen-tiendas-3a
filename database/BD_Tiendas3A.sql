-- ============================================================
--  BD_Tiendas3A - Script completo
--  Proyecto DS II: Gestion de Almacenamiento - Tiendas 3A
--  (Ajiles Peru S.A.C., Grupo AJE)
--  Universidad de Ciencias y Humanidades | Ciclo 7 | 2026-II
-- ============================================================
--  Los datos de prueba son de ejemplo (no son datos reales de la
--  empresa). Son los mismos seis productos, minimos y maximos
--  que se usaron en el informe del curso Sistemas de Informacion
--  Empresarial, para que ambos proyectos cuenten la misma historia.
-- ============================================================


-- ============================================================
-- 1. CREAR BASE DE DATOS
-- ============================================================

USE master;
GO

IF EXISTS (SELECT name FROM sys.databases WHERE name = 'BD_Tiendas3A')
BEGIN
    ALTER DATABASE BD_Tiendas3A SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE BD_Tiendas3A;
END
GO

CREATE DATABASE BD_Tiendas3A;
GO

USE BD_Tiendas3A;
GO


-- ============================================================
-- 2. TABLAS
-- ============================================================

CREATE TABLE Categoria (
    idCategoria  INT          IDENTITY(1,1) NOT NULL,
    nomCategoria VARCHAR(50)  NOT NULL,
    CONSTRAINT PK_Categoria    PRIMARY KEY (idCategoria),
    CONSTRAINT UQ_nomCategoria UNIQUE (nomCategoria)
);
GO

CREATE TABLE Articulo (
    idArticulo   INT            IDENTITY(1,1) NOT NULL,
    nomArticulo  VARCHAR(100)   NOT NULL,
    idCategoria  INT            NOT NULL,
    precioCompra DECIMAL(10,2)  NOT NULL,
    stockActual  INT            NOT NULL DEFAULT 0,
    stockMinimo  INT            NOT NULL DEFAULT 0,
    stockMaximo  INT            NOT NULL DEFAULT 0,
    CONSTRAINT PK_Articulo     PRIMARY KEY (idArticulo),
    CONSTRAINT UQ_nomArticulo  UNIQUE (nomArticulo),
    CONSTRAINT FK_Art_Cat      FOREIGN KEY (idCategoria)
        REFERENCES Categoria(idCategoria),
    CONSTRAINT CK_precioCompra CHECK (precioCompra >= 0),
    CONSTRAINT CK_stockActual  CHECK (stockActual  >= 0),
    CONSTRAINT CK_stockMinimo  CHECK (stockMinimo  >= 0),
    CONSTRAINT CK_stockMaximo  CHECK (stockMaximo  >= stockMinimo)
);
GO

CREATE TABLE Proveedor (
    idProveedor  INT          IDENTITY(1,1) NOT NULL,
    nomProveedor VARCHAR(100) NOT NULL,
    rucProveedor CHAR(11)     NOT NULL,
    telProveedor VARCHAR(15)  NULL,
    dirProveedor VARCHAR(150) NULL,
    CONSTRAINT PK_Proveedor    PRIMARY KEY (idProveedor),
    CONSTRAINT UQ_rucProveedor UNIQUE (rucProveedor),
    CONSTRAINT CK_rucProveedor CHECK (rucProveedor NOT LIKE '%[^0-9]%')
);
GO

CREATE TABLE EntradaAlmacen (
    idEntrada    INT           IDENTITY(1,1) NOT NULL,
    fechaEntrada DATETIME      NOT NULL DEFAULT GETDATE(),
    idProveedor  INT           NOT NULL,
    observacion  VARCHAR(200)  NULL,
    CONSTRAINT PK_EntradaAlmacen PRIMARY KEY (idEntrada),
    CONSTRAINT FK_Ent_Prov       FOREIGN KEY (idProveedor)
        REFERENCES Proveedor(idProveedor)
);
GO

CREATE TABLE DetalleEntrada (
    idDetalleEntrada INT           IDENTITY(1,1) NOT NULL,
    idEntrada        INT           NOT NULL,
    idArticulo       INT           NOT NULL,
    cantidad         INT           NOT NULL,
    precioUnitario   DECIMAL(10,2) NOT NULL,
    CONSTRAINT PK_DetalleEntrada PRIMARY KEY (idDetalleEntrada),
    CONSTRAINT FK_DetEnt_Ent     FOREIGN KEY (idEntrada)
        REFERENCES EntradaAlmacen(idEntrada),
    CONSTRAINT FK_DetEnt_Art     FOREIGN KEY (idArticulo)
        REFERENCES Articulo(idArticulo),
    CONSTRAINT CK_DetEnt_cant    CHECK (cantidad > 0),
    CONSTRAINT CK_DetEnt_precio  CHECK (precioUnitario >= 0)
);
GO

CREATE TABLE SalidaAlmacen (
    idSalida    INT           IDENTITY(1,1) NOT NULL,
    fechaSalida DATETIME      NOT NULL DEFAULT GETDATE(),
    motivo      VARCHAR(100)  NOT NULL,
    observacion VARCHAR(200)  NULL,
    CONSTRAINT PK_SalidaAlmacen PRIMARY KEY (idSalida)
);
GO

CREATE TABLE DetalleSalida (
    idDetalleSalida INT  IDENTITY(1,1) NOT NULL,
    idSalida        INT  NOT NULL,
    idArticulo      INT  NOT NULL,
    cantidad        INT  NOT NULL,
    CONSTRAINT PK_DetalleSalida PRIMARY KEY (idDetalleSalida),
    CONSTRAINT FK_DetSal_Sal    FOREIGN KEY (idSalida)
        REFERENCES SalidaAlmacen(idSalida),
    CONSTRAINT FK_DetSal_Art    FOREIGN KEY (idArticulo)
        REFERENCES Articulo(idArticulo),
    CONSTRAINT CK_DetSal_cant   CHECK (cantidad > 0)
);
GO

CREATE TABLE Usuario (
    idUsuario  INT          IDENTITY(1,1) NOT NULL,
    nomUsuario VARCHAR(50)  NOT NULL,
    password   VARCHAR(50)  NOT NULL,
    rol        VARCHAR(30)  NOT NULL,
    CONSTRAINT PK_Usuario    PRIMARY KEY (idUsuario),
    CONSTRAINT UQ_nomUsuario UNIQUE (nomUsuario),
    CONSTRAINT CK_rol        CHECK (rol IN ('Administrador', 'Encargado'))
);
GO


-- ============================================================
-- 3. STORED PROCEDURES
-- ============================================================

-- ------------------------------------------------------------
-- 3.1 Acceso
-- ------------------------------------------------------------

-- sp_Login: valida credenciales. Devuelve la fila del usuario si existe.
CREATE PROCEDURE sp_Login
    @nomUsuario VARCHAR(50),
    @password   VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT idUsuario, nomUsuario, rol
    FROM   Usuario
    WHERE  nomUsuario = @nomUsuario
      AND  password   = @password;
END;
GO

-- sp_CambiarClave: cambia la contrasena del usuario si la actual coincide.
CREATE PROCEDURE sp_CambiarClave
    @idUsuario   INT,
    @claveActual VARCHAR(50),
    @claveNueva  VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM Usuario
                   WHERE idUsuario = @idUsuario AND password = @claveActual)
    BEGIN
        RAISERROR ('La contrasena actual es incorrecta.', 16, 1);
        RETURN;
    END;

    UPDATE Usuario
    SET    password  = @claveNueva
    WHERE  idUsuario = @idUsuario;
END;
GO

-- ------------------------------------------------------------
-- 3.2 Mantenimiento de Categoria
-- ------------------------------------------------------------

CREATE PROCEDURE sp_ListarCategorias
AS
BEGIN
    SET NOCOUNT ON;
    SELECT idCategoria, nomCategoria
    FROM   Categoria
    ORDER  BY nomCategoria;
END;
GO

CREATE PROCEDURE sp_ObtenerCategoria
    @idCategoria INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT idCategoria, nomCategoria
    FROM   Categoria
    WHERE  idCategoria = @idCategoria;
END;
GO

CREATE PROCEDURE sp_InsertarCategoria
    @nomCategoria VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Categoria (nomCategoria) VALUES (@nomCategoria);
END;
GO

CREATE PROCEDURE sp_ActualizarCategoria
    @idCategoria  INT,
    @nomCategoria VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Categoria
    SET    nomCategoria = @nomCategoria
    WHERE  idCategoria  = @idCategoria;
END;
GO

CREATE PROCEDURE sp_EliminarCategoria
    @idCategoria INT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM Articulo WHERE idCategoria = @idCategoria)
    BEGIN
        RAISERROR ('No se puede eliminar: la categoria tiene articulos asociados.', 16, 1);
        RETURN;
    END;

    DELETE FROM Categoria WHERE idCategoria = @idCategoria;
END;
GO

-- ------------------------------------------------------------
-- 3.3 Mantenimiento de Articulo
--     El stock actual no se edita a mano: nace en 0 y cambia
--     solo con las entradas y las salidas.
-- ------------------------------------------------------------

CREATE PROCEDURE sp_ObtenerArticulo
    @idArticulo INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT idArticulo, nomArticulo, idCategoria, precioCompra,
           stockActual, stockMinimo, stockMaximo
    FROM   Articulo
    WHERE  idArticulo = @idArticulo;
END;
GO

CREATE PROCEDURE sp_InsertarArticulo
    @nomArticulo  VARCHAR(100),
    @idCategoria  INT,
    @precioCompra DECIMAL(10,2),
    @stockMinimo  INT,
    @stockMaximo  INT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO Articulo (nomArticulo, idCategoria, precioCompra, stockActual, stockMinimo, stockMaximo)
    VALUES (@nomArticulo, @idCategoria, @precioCompra, 0, @stockMinimo, @stockMaximo);
END;
GO

CREATE PROCEDURE sp_ActualizarArticulo
    @idArticulo   INT,
    @nomArticulo  VARCHAR(100),
    @idCategoria  INT,
    @precioCompra DECIMAL(10,2),
    @stockMinimo  INT,
    @stockMaximo  INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE Articulo
    SET    nomArticulo  = @nomArticulo,
           idCategoria  = @idCategoria,
           precioCompra = @precioCompra,
           stockMinimo  = @stockMinimo,
           stockMaximo  = @stockMaximo
    WHERE  idArticulo   = @idArticulo;
END;
GO

CREATE PROCEDURE sp_EliminarArticulo
    @idArticulo INT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM DetalleEntrada WHERE idArticulo = @idArticulo)
       OR EXISTS (SELECT 1 FROM DetalleSalida WHERE idArticulo = @idArticulo)
    BEGIN
        RAISERROR ('No se puede eliminar: el articulo tiene movimientos registrados.', 16, 1);
        RETURN;
    END;

    DELETE FROM Articulo WHERE idArticulo = @idArticulo;
END;
GO

-- ------------------------------------------------------------
-- 3.4 Mantenimiento de Proveedor
-- ------------------------------------------------------------

CREATE PROCEDURE sp_ListarProveedores
AS
BEGIN
    SET NOCOUNT ON;
    SELECT idProveedor, nomProveedor, rucProveedor, telProveedor, dirProveedor
    FROM   Proveedor
    ORDER  BY nomProveedor;
END;
GO

CREATE PROCEDURE sp_ObtenerProveedor
    @idProveedor INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT idProveedor, nomProveedor, rucProveedor, telProveedor, dirProveedor
    FROM   Proveedor
    WHERE  idProveedor = @idProveedor;
END;
GO

CREATE PROCEDURE sp_InsertarProveedor
    @nomProveedor VARCHAR(100),
    @rucProveedor CHAR(11),
    @telProveedor VARCHAR(15)  = NULL,
    @dirProveedor VARCHAR(150) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Proveedor (nomProveedor, rucProveedor, telProveedor, dirProveedor)
    VALUES (@nomProveedor, @rucProveedor, @telProveedor, @dirProveedor);
END;
GO

CREATE PROCEDURE sp_ActualizarProveedor
    @idProveedor  INT,
    @nomProveedor VARCHAR(100),
    @rucProveedor CHAR(11),
    @telProveedor VARCHAR(15)  = NULL,
    @dirProveedor VARCHAR(150) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Proveedor
    SET    nomProveedor = @nomProveedor,
           rucProveedor = @rucProveedor,
           telProveedor = @telProveedor,
           dirProveedor = @dirProveedor
    WHERE  idProveedor  = @idProveedor;
END;
GO

CREATE PROCEDURE sp_EliminarProveedor
    @idProveedor INT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM EntradaAlmacen WHERE idProveedor = @idProveedor)
    BEGIN
        RAISERROR ('No se puede eliminar: el proveedor tiene entradas registradas.', 16, 1);
        RETURN;
    END;

    DELETE FROM Proveedor WHERE idProveedor = @idProveedor;
END;
GO

-- ------------------------------------------------------------
-- 3.5 Entradas de mercaderia (Proceso 1)
-- ------------------------------------------------------------

-- sp_CrearEncabezadoEntrada: crea la cabecera y devuelve el nuevo id.
CREATE PROCEDURE sp_CrearEncabezadoEntrada
    @idProveedor INT,
    @observacion VARCHAR(200) = NULL,
    @idEntrada   INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO EntradaAlmacen (idProveedor, observacion)
    VALUES (@idProveedor, @observacion);

    SET @idEntrada = SCOPE_IDENTITY();
END;
GO

-- sp_AgregarItemEntrada: inserta un articulo en el detalle de la
-- entrada y suma la cantidad recibida al stock actual.
CREATE PROCEDURE sp_AgregarItemEntrada
    @idEntrada      INT,
    @idArticulo     INT,
    @cantidad       INT,
    @precioUnitario DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO DetalleEntrada (idEntrada, idArticulo, cantidad, precioUnitario)
    VALUES (@idEntrada, @idArticulo, @cantidad, @precioUnitario);

    UPDATE Articulo
    SET    stockActual = stockActual + @cantidad
    WHERE  idArticulo  = @idArticulo;
END;
GO

-- ------------------------------------------------------------
-- 3.6 Salidas de mercaderia
-- ------------------------------------------------------------

-- sp_CrearEncabezadoSalida: crea la cabecera y devuelve el nuevo id.
CREATE PROCEDURE sp_CrearEncabezadoSalida
    @motivo      VARCHAR(100),
    @observacion VARCHAR(200) = NULL,
    @idSalida    INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO SalidaAlmacen (motivo, observacion)
    VALUES (@motivo, @observacion);

    SET @idSalida = SCOPE_IDENTITY();
END;
GO

-- sp_AgregarItemSalida: inserta un articulo en el detalle de la salida
-- y descuenta el stock actual. Valida que haya stock suficiente.
CREATE PROCEDURE sp_AgregarItemSalida
    @idSalida   INT,
    @idArticulo INT,
    @cantidad   INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @stockDisponible INT;

    SELECT @stockDisponible = stockActual
    FROM   Articulo
    WHERE  idArticulo = @idArticulo;

    IF @stockDisponible IS NULL OR @stockDisponible < @cantidad
    BEGIN
        RAISERROR ('Stock insuficiente para el articulo indicado.', 16, 1);
        RETURN;
    END;

    INSERT INTO DetalleSalida (idSalida, idArticulo, cantidad)
    VALUES (@idSalida, @idArticulo, @cantidad);

    UPDATE Articulo
    SET    stockActual = stockActual - @cantidad
    WHERE  idArticulo  = @idArticulo;
END;
GO

-- ------------------------------------------------------------
-- 3.7 Kardex y reportes (Proceso 2)
-- ------------------------------------------------------------

-- sp_KardexArticulo: historial de movimientos de un articulo en un
-- rango de fechas. El saldo acumulado parte del saldo que el articulo
-- tenia antes de la fecha de inicio.
CREATE PROCEDURE sp_KardexArticulo
    @idArticulo  INT,
    @fechaInicio DATE,
    @fechaFin    DATE
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @saldoInicial INT = 0;

    SELECT @saldoInicial = ISNULL(SUM(delta), 0)
    FROM (
        SELECT de.cantidad AS delta
        FROM   DetalleEntrada de
        JOIN   EntradaAlmacen ea ON de.idEntrada = ea.idEntrada
        WHERE  de.idArticulo = @idArticulo
          AND  CAST(ea.fechaEntrada AS DATE) < @fechaInicio

        UNION ALL

        SELECT -ds.cantidad AS delta
        FROM   DetalleSalida ds
        JOIN   SalidaAlmacen sa ON ds.idSalida = sa.idSalida
        WHERE  ds.idArticulo = @idArticulo
          AND  CAST(sa.fechaSalida AS DATE) < @fechaInicio
    ) previo;

    WITH Movimientos AS (
        SELECT
            ea.fechaEntrada   AS fecha,
            'Entrada'         AS tipo,
            de.cantidad       AS cantidad,
            de.precioUnitario AS precioUnitario,
            de.cantidad       AS delta,
            de.idDetalleEntrada AS orden
        FROM  DetalleEntrada de
        JOIN  EntradaAlmacen ea ON de.idEntrada = ea.idEntrada
        WHERE de.idArticulo = @idArticulo
          AND CAST(ea.fechaEntrada AS DATE) BETWEEN @fechaInicio AND @fechaFin

        UNION ALL

        SELECT
            sa.fechaSalida    AS fecha,
            'Salida'          AS tipo,
            ds.cantidad       AS cantidad,
            NULL              AS precioUnitario,
            -ds.cantidad      AS delta,
            ds.idDetalleSalida AS orden
        FROM  DetalleSalida ds
        JOIN  SalidaAlmacen sa ON ds.idSalida = sa.idSalida
        WHERE ds.idArticulo = @idArticulo
          AND CAST(sa.fechaSalida AS DATE) BETWEEN @fechaInicio AND @fechaFin
    )
    SELECT
        fecha,
        tipo,
        cantidad,
        precioUnitario,
        @saldoInicial + SUM(delta)
            OVER (ORDER BY fecha, tipo, orden
                  ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS saldoAcumulado
    FROM  Movimientos
    ORDER BY fecha, tipo, orden;
END;
GO

-- sp_StockBajo: articulos con stock actual igual o menor al minimo.
-- cantidadSugerida es lo que falta para llegar al maximo.
CREATE PROCEDURE sp_StockBajo
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        a.idArticulo,
        a.nomArticulo,
        c.nomCategoria,
        a.stockActual,
        a.stockMinimo,
        a.stockMaximo,
        (a.stockMinimo - a.stockActual) AS diferencia,
        (a.stockMaximo - a.stockActual) AS cantidadSugerida
    FROM  Articulo  a
    JOIN  Categoria c ON a.idCategoria = c.idCategoria
    WHERE a.stockActual <= a.stockMinimo
    ORDER BY diferencia DESC, a.nomArticulo;
END;
GO

-- sp_ConsultarArticulos: busqueda con filtros opcionales por categoria
-- y nombre. NULL significa sin filtro para ese campo.
CREATE PROCEDURE sp_ConsultarArticulos
    @idCategoria INT          = NULL,
    @nomArticulo VARCHAR(100) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        a.idArticulo,
        a.nomArticulo,
        c.nomCategoria,
        a.precioCompra,
        a.stockActual,
        a.stockMinimo,
        a.stockMaximo,
        CASE
            WHEN a.stockActual <= a.stockMinimo THEN 'Bajo'
            ELSE 'Normal'
        END AS estadoStock
    FROM  Articulo  a
    JOIN  Categoria c ON a.idCategoria = c.idCategoria
    WHERE (@idCategoria IS NULL OR a.idCategoria = @idCategoria)
      AND (@nomArticulo IS NULL OR a.nomArticulo LIKE '%' + @nomArticulo + '%')
    ORDER BY a.nomArticulo;
END;
GO

-- sp_ResumenInicio: indicadores de la pantalla principal.
CREATE PROCEDURE sp_ResumenInicio
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @inicioMes DATE = DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1);

    SELECT
        (SELECT COUNT(*) FROM Articulo) AS totalArticulos,
        (SELECT COUNT(*) FROM EntradaAlmacen
          WHERE fechaEntrada >= @inicioMes
            AND fechaEntrada <  DATEADD(MONTH, 1, @inicioMes)) AS entradasMes,
        (SELECT COUNT(*) FROM SalidaAlmacen
          WHERE fechaSalida >= @inicioMes
            AND fechaSalida <  DATEADD(MONTH, 1, @inicioMes)) AS salidasMes,
        (SELECT COUNT(*) FROM Articulo
          WHERE stockActual <= stockMinimo) AS alertasActivas;
END;
GO


-- ============================================================
-- 4. VISTAS
-- ============================================================

-- v_StockActual: estado de stock de todos los articulos, con su valor.
CREATE VIEW v_StockActual AS
    SELECT
        a.idArticulo,
        a.nomArticulo,
        c.nomCategoria,
        a.precioCompra,
        a.stockActual,
        a.stockMinimo,
        a.stockMaximo,
        CASE
            WHEN a.stockActual <= a.stockMinimo THEN 'Bajo'
            ELSE 'Normal'
        END AS estadoStock,
        (a.stockActual * a.precioCompra) AS valorStock
    FROM  Articulo  a
    JOIN  Categoria c ON a.idCategoria = c.idCategoria;
GO

-- v_ResumenMovimientos: total de entradas y salidas por articulo.
CREATE VIEW v_ResumenMovimientos AS
    SELECT
        a.idArticulo,
        a.nomArticulo,
        ISNULL(e.totalEntradas, 0)      AS totalEntradas,
        ISNULL(s.totalSalidas,  0)      AS totalSalidas,
        ISNULL(e.totalEntradas, 0)
            - ISNULL(s.totalSalidas, 0) AS saldoNeto
    FROM Articulo a
    LEFT JOIN (
        SELECT idArticulo, SUM(cantidad) AS totalEntradas
        FROM   DetalleEntrada
        GROUP  BY idArticulo
    ) e ON a.idArticulo = e.idArticulo
    LEFT JOIN (
        SELECT idArticulo, SUM(cantidad) AS totalSalidas
        FROM   DetalleSalida
        GROUP  BY idArticulo
    ) s ON a.idArticulo = s.idArticulo;
GO


-- ============================================================
-- 5. DATOS DE PRUEBA (datos de ejemplo)
-- ============================================================

-- Usuarios
INSERT INTO Usuario (nomUsuario, password, rol) VALUES
    ('admin',     'admin123', 'Administrador'),
    ('encargado', 'enc456',   'Encargado');

-- Categorias
INSERT INTO Categoria (nomCategoria) VALUES
    ('Abarrotes'),    -- 1
    ('Snacks'),       -- 2
    ('Limpieza'),     -- 3
    ('Lacteos');      -- 4

-- Articulos: marcas propias dadas a conocer en prensa; costos, minimos
-- y maximos son datos de ejemplo. El stock nace en 0 y se carga con
-- las entradas de mas abajo.
INSERT INTO Articulo (nomArticulo, idCategoria, precioCompra, stockActual, stockMinimo, stockMaximo) VALUES
    ('Fideos Don Chef 500 g',         1, 2.20, 0, 40, 120),   -- 1
    ('Snack Boca a Boca 150 g',       2, 1.80, 0, 30,  90),   -- 2
    ('Detergente Magico Ultra 800 g', 3, 6.50, 0, 20,  60),   -- 3
    ('Lavavajilla Lavalu 500 ml',     3, 3.40, 0, 20,  60),   -- 4
    ('Leche Bianca 400 g',            4, 3.90, 0, 30, 100),   -- 5
    ('Yogurt Nona 1 L',               4, 5.20, 0, 20,  50);   -- 6

-- Proveedor de ejemplo (dato ficticio)
INSERT INTO Proveedor (nomProveedor, rucProveedor, telProveedor, dirProveedor) VALUES
    ('Proveedor Ejemplo S.A.C.', '20123456789', '014000000', 'Lima');

-- Las fechas de los movimientos son del mes en curso, para que los
-- indicadores de la pantalla principal tengan datos al ejecutar el script.
DECLARE @mes DATETIME = DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1);

-- Entrada 1: 100 fideos y 60 snacks
INSERT INTO EntradaAlmacen (fechaEntrada, idProveedor, observacion)
VALUES (DATEADD(HOUR, 9, @mes), 1, 'Recepcion de fideos y snacks');
INSERT INTO DetalleEntrada (idEntrada, idArticulo, cantidad, precioUnitario) VALUES
    (1, 1, 100, 2.20),
    (1, 2,  60, 1.80);

-- Entrada 2: 40 detergentes y 40 lavavajillas
INSERT INTO EntradaAlmacen (fechaEntrada, idProveedor, observacion)
VALUES (DATEADD(HOUR, 11, @mes), 1, 'Recepcion de articulos de limpieza');
INSERT INTO DetalleEntrada (idEntrada, idArticulo, cantidad, precioUnitario) VALUES
    (2, 3, 40, 6.50),
    (2, 4, 40, 3.40);

-- Entrada 3: 70 leches y 30 yogures
INSERT INTO EntradaAlmacen (fechaEntrada, idProveedor, observacion)
VALUES (DATEADD(HOUR, 33, @mes), 1, 'Recepcion de lacteos');
INSERT INTO DetalleEntrada (idEntrada, idArticulo, cantidad, precioUnitario) VALUES
    (3, 5, 70, 3.90),
    (3, 6, 30, 5.20);

-- Salida 1: ajuste que baja tres articulos por debajo de su minimo
-- (fideos a 25, snacks a 20 y detergente a 15) para probar la alerta
-- de stock bajo y la cantidad sugerida de reposicion.
INSERT INTO SalidaAlmacen (fechaSalida, motivo, observacion)
VALUES (DATEADD(HOUR, 57, @mes), 'Ajuste de inventario', 'Reduccion de stock para probar la reposicion');
INSERT INTO DetalleSalida (idSalida, idArticulo, cantidad) VALUES
    (1, 1, 75),
    (1, 2, 40),
    (1, 3, 25);

-- El stock actual sale de los movimientos: entradas menos salidas.
UPDATE a
SET    a.stockActual =
       ISNULL((SELECT SUM(de.cantidad) FROM DetalleEntrada de WHERE de.idArticulo = a.idArticulo), 0)
     - ISNULL((SELECT SUM(ds.cantidad) FROM DetalleSalida  ds WHERE ds.idArticulo = a.idArticulo), 0)
FROM   Articulo a;
GO


-- ============================================================
-- 6. VERIFICACION FINAL
-- ============================================================

SELECT 'Categorias'   AS tabla, COUNT(*) AS registros FROM Categoria
UNION ALL SELECT 'Articulos',   COUNT(*) FROM Articulo
UNION ALL SELECT 'Proveedores', COUNT(*) FROM Proveedor
UNION ALL SELECT 'Entradas',    COUNT(*) FROM EntradaAlmacen
UNION ALL SELECT 'DetEntradas', COUNT(*) FROM DetalleEntrada
UNION ALL SELECT 'Salidas',     COUNT(*) FROM SalidaAlmacen
UNION ALL SELECT 'DetSalidas',  COUNT(*) FROM DetalleSalida
UNION ALL SELECT 'Usuarios',    COUNT(*) FROM Usuario;
GO

-- Stock actual de todos los articulos
SELECT * FROM v_StockActual ORDER BY nomArticulo;
GO

-- Valor total del stock y unidades (esperado: S/ 753.50 y 200 unidades)
SELECT SUM(valorStock) AS valorTotal, SUM(stockActual) AS unidades FROM v_StockActual;
GO

-- Articulos con stock bajo (esperado: sugerencias de 95, 70 y 45)
EXEC sp_StockBajo;
GO

-- Indicadores de la pantalla principal
EXEC sp_ResumenInicio;
GO

-- Kardex de los fideos (articulo 1) en el mes en curso
DECLARE @ini DATE = DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1);
DECLARE @fin DATE = EOMONTH(GETDATE());
EXEC sp_KardexArticulo @idArticulo = 1, @fechaInicio = @ini, @fechaFin = @fin;
GO
