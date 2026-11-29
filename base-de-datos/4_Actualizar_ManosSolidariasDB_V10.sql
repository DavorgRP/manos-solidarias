/* =====================================================================
   4_Actualizar_ManosSolidariasDB_V10.sql
   Agrega a la base ManosSolidariasDB_V10 YA CREADA los dos procedimientos que usa la versión 11 del programa
   y que no estaban en la primera versión del script de creación.
   No borra ni cambia ningún dato ni ninguna tabla. Se puede ejecutar más de una vez sin problema.
   ===================================================================== */
USE ManosSolidariasDB_V10;
GO

IF OBJECT_ID('dbo.sp_LotesSucursal', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_LotesSucursal;
GO

CREATE PROCEDURE sp_LotesSucursal
    @IdSucursal INT
AS
BEGIN
    SELECT l.IdLote AS 'Id Lote', a.NombreArticulo AS 'Artículo', dbo.fn_StockLote(@IdSucursal, l.IdLote) AS 'Cantidad Disponible',
           a.Unidad AS 'Unidad', l.FechaVencimiento AS 'Fecha de Vencimiento', dbo.fn_DiasParaVencer(l.IdLote) AS 'Días para Vencer'
    FROM Lotes l
    INNER JOIN Articulos a ON a.IdArticulo = l.IdArticulo
    WHERE dbo.fn_StockLote(@IdSucursal, l.IdLote) > 0
    ORDER BY a.NombreArticulo, ISNULL(l.FechaVencimiento, '9999-12-31');
END;
GO

IF OBJECT_ID('dbo.sp_ListarInstitucionesCompleto', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_ListarInstitucionesCompleto;
GO

CREATE PROCEDURE sp_ListarInstitucionesCompleto
    @IdDepartamento INT
AS
BEGIN
    SELECT i.IdInstitucion AS 'Id Institución', i.NombreInstitucion AS 'Institución', i.TipoInstitucion AS 'Tipo de Institución',
           i.PersonasAtendidas AS 'Personas Atendidas', c.NombreComunidad AS 'Comunidad',
           dbo.fn_DireccionInstitucion(i.IdInstitucion) AS 'Dirección', i.ReferenciaDireccion AS 'Referencia', i.Telefono AS 'Teléfono'
    FROM Instituciones i
    INNER JOIN Comunidades c ON c.IdComunidad = i.IdComunidad
    WHERE @IdDepartamento IS NULL OR dbo.fn_DepartamentoComunidad(i.IdComunidad) = @IdDepartamento
    ORDER BY i.NombreInstitucion;
END;
GO

SELECT name AS 'Procedimiento agregado' FROM sys.procedures WHERE name IN ('sp_LotesSucursal', 'sp_ListarInstitucionesCompleto');
GO
