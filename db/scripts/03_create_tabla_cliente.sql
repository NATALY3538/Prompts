/*
 * ARCHIVO: 03_create_tabla_cliente.sql
 * OBJETIVO: Generar un script DDL completo para la tabla 'cliente'.
 * ARQUITECTURA: Tabla de maestros para la gestión de clientes en el sistema UTM Market.
 * AUTOR: Gemini CLI (DB Architect Senior)
 * FECHA: 2026-02-27
 */

SET NOCOUNT ON;
SET XACT_ABORT ON;

-- Verificación de existencia de la base de datos
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'develope-utm-NMSM')
BEGIN
    PRINT 'AVISO: La base de datos [develope-utm-NMSM] no existe. Por favor, asegúrese de que esté creada.';
END
GO

USE [develope-utm-NMSM];
GO

-- Inicio de la transacción para asegurar integridad en la operación
BEGIN TRANSACTION;

-- Implementación idempotente para la creación de la tabla 'cliente'
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[cliente]') AND type in (N'U'))
BEGIN
    PRINT 'Iniciando creación de la tabla [cliente]...';

    CREATE TABLE [dbo].[cliente] (
        -- Identificador Único con autoincremento para eficiencia en índices
        [clienteID] INT IDENTITY(1, 1) NOT NULL,
        
        -- Soporte Unicode para nombres completos (NVARCHAR)
        [FullName] NVARCHAR(100) NOT NULL,
        
        -- Restricción de unicidad para correos electrónicos
        [Email] NVARCHAR(100) NOT NULL,
        
        -- Estado del cliente (Activo/Inactivo)
        [IsActive] BIT NOT NULL DEFAULT 1,

        -- Definición de Clave Primaria Clustered
        CONSTRAINT [PK_cliente] PRIMARY KEY CLUSTERED ([clienteID] ASC),
        
        -- Restricción de Unicidad para el campo Email
        CONSTRAINT [UQ_cliente_Email] UNIQUE ([Email] ASC)
    );

    -- Índice adicional para búsquedas frecuentes por Email
    CREATE NONCLUSTERED INDEX [IX_cliente_Email] ON [dbo].[cliente] ([Email] ASC);

    PRINT 'Tabla [cliente] creada exitosamente con restricciones de integridad.';
END
ELSE
BEGIN
    PRINT 'AVISO: La tabla [cliente] ya existe en la base de datos.';
END

COMMIT TRANSACTION;
PRINT 'Script finalizado correctamente.';
