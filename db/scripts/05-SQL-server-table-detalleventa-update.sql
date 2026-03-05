/*
================================================================================
Arquitecto de Base de Datos Senior: SQL Server 2022 Express
Proyecto: UTM Market - Actualización de Estructura
Base de Datos: develope-utm-NMSM
Descripción: Agregado de columnas de control de fechas a DetalleVenta.
Fecha: 5 de marzo de 2026
================================================================================
*/

USE [develope-utm-NMSM];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

-- =============================================================================
-- Actualización de la Tabla: DetalleVenta
-- Objetivo: Implementar columnas para el seguimiento temporal del registro.
-- Formato solicitado: YYYY-MM-DD (Tipo de dato DATE).
-- =============================================================================

IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DetalleVenta]') AND type in (N'U'))
BEGIN
    -- 1. Agregar FechaInicioRegistro si no existe
    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[DetalleVenta]') AND name = 'FechaInicioRegistro')
    BEGIN
        ALTER TABLE [dbo].[DetalleVenta]
        ADD [FechaInicioRegistro] DATE NULL;
        
        PRINT 'Columna [FechaInicioRegistro] agregada exitosamente a [DetalleVenta].';
    END
    ELSE
    BEGIN
        PRINT 'La columna [FechaInicioRegistro] ya existe en [DetalleVenta].';
    END

    -- 2. Agregar FechaFinalRegistro si no existe
    IF NOT EXISTS (SELECT * FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[DetalleVenta]') AND name = 'FechaFinalRegistro')
    BEGIN
        ALTER TABLE [dbo].[DetalleVenta]
        ADD [FechaFinalRegistro] DATE NULL;
        
        PRINT 'Columna [FechaFinalRegistro] agregada exitosamente a [DetalleVenta].';
    END
    ELSE
    BEGIN
        PRINT 'La columna [FechaFinalRegistro] ya existe en [DetalleVenta].';
    END
END
ELSE
BEGIN
    PRINT 'ERROR: La tabla [DetalleVenta] no existe. Ejecute primero el script de estructura inicial.';
END
GO
