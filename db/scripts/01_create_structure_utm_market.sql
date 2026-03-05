/*
================================================================================
Arquitecto de Base de Datos Senior: SQL Server 2022 Express
Proyecto: UTM Market - Estructura Inicial
Base de Datos: develope-utm-NMSM
Fecha: 19 de febrero de 2026
================================================================================
*/

USE [develope-utm-NMSM];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

-- =============================================
-- 1. Tabla: Producto
-- Descripción: Almacena el catálogo de productos disponibles en el sistema.
-- Relaciones: 1 Producto -> N Detalles de Venta.
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Producto]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Producto] (
        [ProductoID] INT IDENTITY(1,1) NOT NULL,
        [Nombre]     NVARCHAR(100)      NOT NULL,
        [SKU]        VARCHAR(20)        NOT NULL,
        [Marca]      NVARCHAR(50)       NULL,
        [Precio]     DECIMAL(19,4)      NOT NULL,
        [Stock]      INT                NOT NULL,
        
        CONSTRAINT [PK_Producto] PRIMARY KEY CLUSTERED ([ProductoID] ASC),
        CONSTRAINT [UQ_Producto_SKU] UNIQUE NONCLUSTERED ([SKU] ASC),
        CONSTRAINT [CK_Producto_Precio] CHECK ([Precio] >= 0),
        CONSTRAINT [CK_Producto_Stock]  CHECK ([Stock] >= 0)
    );
    PRINT 'Tabla [Producto] creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La tabla [Producto] ya existe.';
END
GO

-- =============================================
-- 2. Tabla: Venta
-- Descripción: Registro de cabeceras de transacciones de venta.
-- Enumeración Estatus: 
-- 1: Pendiente (Venta iniciada pero no pagada)
-- 2: Completada (Pago procesado y artículos entregados)
-- 3: Cancelada (Venta anulada por usuario o sistema)
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Venta]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Venta] (
        [VentaID]       INT IDENTITY(1,1) NOT NULL,
        [Folio]         VARCHAR(20)        NOT NULL,
        [FechaVenta]    DATETIME           NOT NULL DEFAULT GETDATE(),
        [TotalArticulos] INT                NOT NULL,
        [TotalVenta]    DECIMAL(19,4)      NOT NULL,
        [Estatus]       TINYINT            NOT NULL,

        CONSTRAINT [PK_Venta] PRIMARY KEY CLUSTERED ([VentaID] ASC),
        CONSTRAINT [UQ_Venta_Folio] UNIQUE NONCLUSTERED ([Folio] ASC),
        CONSTRAINT [CK_Venta_Estatus] CHECK ([Estatus] IN (1, 2, 3)), -- 1:Pendiente, 2:Completada, 3:Cancelada
        CONSTRAINT [CK_Venta_TotalVenta] CHECK ([TotalVenta] >= 0),
        CONSTRAINT [CK_Venta_TotalArticulos] CHECK ([TotalArticulos] >= 0)
    );
    PRINT 'Tabla [Venta] creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La tabla [Venta] ya existe.';
END
GO

-- =============================================
-- 3. Tabla: DetalleVenta
-- Descripción: Desglose de productos por cada venta (Líneas de venta).
-- Relaciones: 
-- 1 Venta -> N DetalleVenta
-- 1 Producto -> N DetalleVenta
-- =============================================
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DetalleVenta]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[DetalleVenta] (
        [DetalleID]      INT IDENTITY(1,1) NOT NULL,
        [VentaID]        INT                NOT NULL,
        [ProductoID]     INT                NOT NULL,
        [PrecioUnitario] DECIMAL(19,4)      NOT NULL,
        [Cantidad]       INT                NOT NULL,
        [TotalDetalle]   DECIMAL(19,4)      NOT NULL,

        CONSTRAINT [PK_DetalleVenta] PRIMARY KEY CLUSTERED ([DetalleID] ASC),
        
        CONSTRAINT [FK_DetalleVenta_Venta] FOREIGN KEY ([VentaID]) 
            REFERENCES [dbo].[Venta] ([VentaID])
            ON DELETE CASCADE,
            
        CONSTRAINT [FK_DetalleVenta_Producto] FOREIGN KEY ([ProductoID]) 
            REFERENCES [dbo].[Producto] ([ProductoID]),

        CONSTRAINT [CK_DetalleVenta_PrecioUnitario] CHECK ([PrecioUnitario] >= 0),
        CONSTRAINT [CK_DetalleVenta_Cantidad] CHECK ([Cantidad] > 0),
        CONSTRAINT [CK_DetalleVenta_TotalDetalle] CHECK ([TotalDetalle] >= 0)
    );
    PRINT 'Tabla [DetalleVenta] creada exitosamente.';
END
ELSE
BEGIN
    PRINT 'La tabla [DetalleVenta] ya existe.';
END
GO
