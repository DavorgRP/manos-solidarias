USE ManosSolidariasDB_V19;
GO

SELECT s.NombreSucursal AS 'Sucursal', m.NombreMunicipio AS 'Municipio', d.NombreDepartamento AS 'Departamento'
FROM Sucursales s
INNER JOIN Municipios m ON m.IdMunicipio = s.IdMunicipio
INNER JOIN Departamentos d ON d.IdDepartamento = m.IdDepartamento;

SELECT d.NombreDepartamento AS 'Departamento', COUNT(s.IdSucursal) AS 'Sucursales Abiertas'
FROM Sucursales s
INNER JOIN Municipios m ON m.IdMunicipio = s.IdMunicipio
RIGHT JOIN Departamentos d ON d.IdDepartamento = m.IdDepartamento
GROUP BY d.NombreDepartamento;

SELECT f.IdFamilia AS 'Número de Familia', dbo.fn_DireccionFamilia(f.IdFamilia) AS 'Dirección', c.NombreComunidad AS 'Comunidad',
       m.NombreMunicipio AS 'Municipio'
FROM Familias f
INNER JOIN Comunidades c ON c.IdComunidad = f.IdComunidad
INNER JOIN Municipios m ON m.IdMunicipio = c.IdMunicipio
INNER JOIN Departamentos d ON d.IdDepartamento = m.IdDepartamento
WHERE d.NombreDepartamento = 'La Paz';

SELECT i.Nombres + ' ' + i.Apellidos AS 'Integrante', dbo.fn_Edad(i.FechaNacimiento) AS 'Edad',
       YEAR(i.FechaNacimiento) AS 'Año de Nacimiento', MONTH(i.FechaNacimiento) AS 'Mes de Nacimiento',
       DAY(i.FechaNacimiento) AS 'Día de Nacimiento'
FROM Integrantes i
WHERE i.Nombres LIKE 'A%';

SELECT Nombres + ' ' + Apellidos AS 'Integrante', Documento AS 'Carnet de Identidad'
FROM Integrantes
WHERE Documento LIKE '_______ LP';

SELECT f.IdFamilia AS 'Número de Familia', j.Nombres + ' ' + j.Apellidos AS 'Jefe de Hogar',
       p.Puntaje AS 'Puntaje',
       dbo.fn_NivelPrioridad(p.Puntaje) AS 'Prioridad Calculada',
       np.NombreNivel AS 'Prioridad Final', ISNULL(f.MotivoAjuste, 'Sin ajuste') AS 'Motivo del Ajuste'
FROM Familias f
INNER JOIN dbo.fn_PrioridadFamilias() p ON p.IdFamilia = f.IdFamilia
INNER JOIN Integrantes j ON j.IdFamilia = f.IdFamilia
INNER JOIN NivelesPrioridad np ON np.IdNivel = p.[Id Nivel]
WHERE j.EsJefeHogar = 1
ORDER BY np.PuntajeMinimo DESC, p.Puntaje DESC;

SELECT f.IdFamilia AS 'Número de Familia', c.NombreComunidad AS 'Comunidad', dbo.fn_DireccionFamilia(f.IdFamilia) AS 'Dirección'
FROM Familias f
INNER JOIN Comunidades c ON c.IdComunidad = f.IdComunidad
LEFT JOIN Entregas e ON e.IdFamilia = f.IdFamilia
WHERE e.IdEntrega IS NULL;

SELECT i.NombreInstitucion AS 'Institución', i.TipoInstitucion AS 'Tipo de Institución',
       COUNT(e.IdEntrega) AS 'Entregas Recibidas', MAX(e.FechaEntrega) AS 'Última Entrega'
FROM Entregas e
RIGHT JOIN Instituciones i ON i.IdInstitucion = e.IdInstitucion
GROUP BY i.NombreInstitucion, i.TipoInstitucion;

SELECT l.IdLote AS 'Número de Lote', a.NombreArticulo AS 'Artículo', l.Cantidad AS 'Cantidad Donada',
       l.FechaVencimiento AS 'Fecha de Vencimiento', DATEDIFF(DAY, SYSDATETIME(), l.FechaVencimiento) AS 'Días para Vencer'
FROM Lotes l
INNER JOIN Articulos a ON a.IdArticulo = l.IdArticulo
WHERE l.FechaVencimiento IS NOT NULL
ORDER BY l.FechaVencimiento;

SELECT s.NombreSucursal AS 'Sucursal', a.NombreArticulo AS 'Artículo',
       ISNULL(sa.Vigente, 0) AS 'Stock Disponible',
       ISNULL(sa.Vencido, 0) AS 'Stock Vencido', a.Unidad AS 'Unidad'
FROM Sucursales s
INNER JOIN Articulos a ON a.IdCategoria = 1
LEFT JOIN dbo.fn_StockArticulos() sa ON sa.IdSucursal = s.IdSucursal AND sa.IdArticulo = a.IdArticulo
ORDER BY s.NombreSucursal, a.NombreArticulo;

SELECT b.Motivo AS 'Motivo de Baja', COUNT(b.IdBaja) AS 'Cantidad de Bajas', SUM(b.Cantidad) AS 'Total Retirado'
FROM Bajas b
GROUP BY b.Motivo;

SELECT a.NombreArticulo AS 'Artículo', SUM(l.Cantidad) AS 'Total Donado', AVG(l.Cantidad) AS 'Promedio por Lote',
       MAX(l.Cantidad) AS 'Lote Más Grande', MIN(l.Cantidad) AS 'Lote Más Pequeño'
FROM Lotes l
INNER JOIN Articulos a ON a.IdArticulo = l.IdArticulo
GROUP BY a.NombreArticulo;

SELECT YEAR(d.FechaDonacion) AS 'Año de Donación', MONTH(d.FechaDonacion) AS 'Mes de Donación',
       COUNT(d.IdDonacion) AS 'Donaciones', SUM(d.MontoDinero) AS 'Dinero Recibido (Bs)'
FROM Donaciones d
GROUP BY YEAR(d.FechaDonacion), MONTH(d.FechaDonacion);

SELECT YEAR(e.FechaEntrega) AS 'Año de Entrega', MONTH(e.FechaEntrega) AS 'Mes de Entrega',
       COUNT(e.IdEntrega) AS 'Cantidad de Entregas'
FROM Entregas e
GROUP BY YEAR(e.FechaEntrega), MONTH(e.FechaEntrega);

SELECT em.NombreEmergencia AS 'Emergencia', em.TipoEmergencia AS 'Tipo de Emergencia', m.NombreMunicipio AS 'Municipio',
       DAY(em.FechaInicio) AS 'Día de Inicio', MONTH(em.FechaInicio) AS 'Mes de Inicio', COUNT(e.IdEntrega) AS 'Entregas Realizadas'
FROM Emergencias em
INNER JOIN Municipios m ON m.IdMunicipio = em.IdMunicipio
LEFT JOIN Entregas e ON e.IdEmergencia = em.IdEmergencia
GROUP BY em.NombreEmergencia, em.TipoEmergencia, m.NombreMunicipio, em.FechaInicio;

SELECT t.IdTransferencia AS 'Número de Transferencia', so.NombreSucursal AS 'Envía', sd.NombreSucursal AS 'Recibe',
       a.NombreArticulo AS 'Artículo', dt.Cantidad AS 'Cantidad', t.Estado AS 'Estado'
FROM Transferencias t
INNER JOIN Sucursales so ON so.IdSucursal = t.IdSucursalOrigen
INNER JOIN Sucursales sd ON sd.IdSucursal = t.IdSucursalDestino
INNER JOIN DetalleTransferencia dt ON dt.IdTransferencia = t.IdTransferencia
INNER JOIN Lotes l ON l.IdLote = dt.IdLote
INNER JOIN Articulos a ON a.IdArticulo = l.IdArticulo;

SELECT NombreDonante AS 'Donante', Correo AS 'Correo Electrónico'
FROM Donantes
WHERE Correo LIKE '%@gmail.com';

SELECT u.NombreUsuario AS 'Usuario', u.Nombres + ' ' + u.Apellidos AS 'Nombre Completo', r.NombreRol AS 'Rol',
       r.NivelJerarquico AS 'Nivel Jerárquico', s.NombreSucursal AS 'Sucursal'
FROM Usuarios u
INNER JOIN Roles r ON r.IdRol = u.IdRol
INNER JOIN Sucursales s ON s.IdSucursal = u.IdSucursal
ORDER BY r.NivelJerarquico, u.NombreUsuario;

SELECT np.NombreNivel AS 'Nivel de Prioridad', COUNT(f.IdFamilia) AS 'Familias con Ajuste Manual'
FROM NivelesPrioridad np
LEFT JOIN Familias f ON f.IdNivelAjustado = np.IdNivel
GROUP BY np.NombreNivel, np.PuntajeMinimo
ORDER BY np.PuntajeMinimo;

SELECT h.FechaHora AS 'Fecha y Hora', u.NombreUsuario AS 'Usuario', r.NombreRol AS 'Rol', h.Modulo AS 'Módulo',
       h.Accion AS 'Acción', h.Descripcion AS 'Descripción'
FROM Historial h
INNER JOIN Usuarios u ON u.IdUsuario = h.IdUsuario
INNER JOIN Roles r ON r.IdRol = u.IdRol
ORDER BY h.FechaHora DESC;

SELECT u.NombreUsuario AS 'Usuario', COUNT(h.IdHistorial) AS 'Acciones Registradas', MAX(h.FechaHora) AS 'Última Acción'
FROM Usuarios u
LEFT JOIN Historial h ON h.IdUsuario = u.IdUsuario
GROUP BY u.NombreUsuario;

SELECT h.Modulo AS 'Módulo', YEAR(h.FechaHora) AS 'Año', MONTH(h.FechaHora) AS 'Mes', COUNT(h.IdHistorial) AS 'Acciones'
FROM Historial h
GROUP BY h.Modulo, YEAR(h.FechaHora), MONTH(h.FechaHora);

EXEC sp_ObtenerSal 'Hector';
EXEC sp_IniciarSesion 'Hector', 0x51CF25D18FDDDDFC71BA1223AA3E892FB209DBA56560198D0FA97D0C2A3C9142;
EXEC sp_ListarSucursales;
EXEC sp_ListarComunidades 1;
EXEC sp_ListarInstituciones 1;
EXEC sp_EmergenciasActivas 1;
EXEC sp_BuscarFamilias 'Antelo', 1;
EXEC sp_FamiliasPorAtender 1;
EXEC sp_StockSucursal 1;
EXEC sp_LotesDisponibles 1, 1;
EXEC sp_ProductosPorVencer 1, 30;
EXEC sp_ProductosVencidos 2;
EXEC sp_HistorialBajas 2;
EXEC sp_ArticulosStockBajo 5;
EXEC sp_ExcedentesDisponibles 6;
EXEC sp_TransferenciasSucursal 5;
EXEC sp_DetalleTransferencia 2;
EXEC sp_HistorialFamilia 1;
EXEC sp_EntregasPorEmergencia 1;
EXEC sp_ReporteDonantes 2026, 1;
EXEC sp_ResumenNacional;
EXEC sp_ListarRoles;
EXEC sp_ListarNivelesPrioridad;
EXEC sp_NotificacionesUsuario 1;
EXEC sp_NotificacionesUsuario 2;
EXEC sp_NotificacionesUsuario 3;
EXEC sp_ListarHistorial 1, '2026-11-01', '2026-11-30', NULL;
EXEC sp_ListarHistorial 2, '2026-11-01', '2026-11-30', NULL;
EXEC sp_ListarHistorial 3, '2026-11-01', '2026-11-30', 'Entregas';

EXEC sp_AjustarPrioridad 3, 4, 'La madre está sola con dos niños y la vivienda se dañó con la granizada.', 2;
EXEC sp_AjustarPrioridad 7, NULL, NULL, 1;
GO

EXEC sp_DarDeBaja 19, 3, 5, 'Vencido', 'Prueba: un Empleado no puede dar de baja';
GO

EXEC sp_DarDeBaja 19, 2, 15, 'Vencido', 'Se retira el resto del lote vencido';
EXEC sp_EnviarTransferencia 2, 1;
EXEC sp_RecibirTransferencia 2, 5;
EXEC sp_StockSucursal 5;
GO

SELECT f.IdFamilia AS 'Número de Familia', f.Zona AS 'Zona', f.Calle AS 'Calle', f.NumeroPuerta AS 'Número de Puerta',
       f.TipoInmueble AS 'Tipo de Inmueble', ISNULL(f.NombreEdificio, '-') AS 'Edificio', ISNULL(f.Piso, '-') AS 'Piso',
       ISNULL(f.NumeroDepartamento, '-') AS 'Número de Departamento', ISNULL(f.ReferenciaDireccion, 'Sin referencia') AS 'Referencia'
FROM Familias f;

SELECT TipoInmueble AS 'Vive en', COUNT(IdFamilia) AS 'Familias'
FROM Familias
GROUP BY TipoInmueble;

EXEC sp_ListarTodasSucursales;
EXEC sp_LotesSucursal 1;
EXEC sp_ListarFamilias 1;
EXEC sp_ObtenerFamilia 5;
GO

EXEC sp_ModificarFamilia 5, 4, 'Pampahasi', 'Calle Illampu', '310', 'Departamento', NULL, NULL, NULL, NULL, '76111222', 4;
GO

EXEC sp_ModificarFamilia 5, 4, 'Pampahasi', 'Calle Illampu', '310', 'Departamento', 'Edificio Illampu', '3', '3A', 'Puerta de reja negra', '76111222', 4;
EXEC sp_ObtenerFamilia 5;

EXEC sp_ModificarFamilia 1, 1, 'Villa Adela', 'Calle 5', '1420', 'Casa', 'Edificio Sol', '1', '1A', NULL, '75111222', 3;
GO

EXEC sp_RegistrarCategoria 'Útiles escolares', 2;
EXEC sp_ModificarCategoria 7, 'Material escolar', 2;
EXEC sp_ListarCategorias;
GO

EXEC sp_EliminarCategoria 7, 2, 'Prueba: categoría creada por error', 0x00;
GO

EXEC sp_EliminarCategoria 7, 2, NULL, 0x51CF25D18FDDDDFC71BA1223AA3E892FB209DBA56560198D0FA97D0C2A3C9142;
GO

EXEC sp_EliminarCategoria 1, 2, 'Prueba: no se puede eliminar porque tiene artículos', 0x51CF25D18FDDDDFC71BA1223AA3E892FB209DBA56560198D0FA97D0C2A3C9142;
GO

EXEC sp_EliminarFamilia 8, 3, 'Prueba: un Empleado no tiene permiso', 0xADDF160187195B070C0A7D5A9D7DD10AD7D1FBAF21B8E93B240E8A1ABB20C220;
GO

EXEC sp_EliminarCategoria 7, 2, 'Prueba: categoría creada por error', 0x51CF25D18FDDDDFC71BA1223AA3E892FB209DBA56560198D0FA97D0C2A3C9142;
EXEC sp_ListarCategorias;

EXEC sp_EliminarUsuario 3, 1, 'Prueba: el empleado dejó de trabajar en la sucursal', 0xA3BF99C4CC7252875CDBD1B5DF0B662D79F78B5CD5DE14343C0EC8DE53F79322;
EXEC sp_ListarUsuarios;

EXEC sp_ListarHistorial 1, '2020-01-01', '2100-01-01', NULL;
GO

EXEC sp_ObtenerSal 'Samuel';
EXEC sp_ObtenerSal 'UsuarioQueNoExiste';
GO

EXEC sp_RegistrarUsuario 1, 3, 1, 'admin', 'Prueba', 'Prueba', 0x11111111111111111111111111111111, 0x2222222222222222222222222222222222222222222222222222222222222222, 600000;
GO

INSERT INTO Usuarios (IdRol, IdSucursal, NombreUsuario, Nombres, Apellidos, ContrasenaHash, ContrasenaSal)
VALUES (1, 1, 'Administrador', 'Prueba', 'Prueba', 0x2222222222222222222222222222222222222222222222222222222222222222, 0x11111111111111111111111111111111);
GO

EXEC sp_RegistrarUsuario 1, 3, 1, 'Oliver', 'Oliver', 'Thompson Suárez', 0x01, 0x2222222222222222222222222222222222222222222222222222222222222222, 1000;
GO

EXEC sp_CambiarContrasena 1, 0x11111111111111111111111111111111, 0x2222222222222222222222222222222222222222222222222222222222222222, 600000, 1, 0x00;
GO

EXEC sp_IniciarSesion 'Samuel', 0x00;
EXEC sp_IniciarSesion 'Samuel', 0x00;
EXEC sp_IniciarSesion 'Samuel', 0x00;
EXEC sp_IniciarSesion 'Samuel', 0x00;
EXEC sp_IniciarSesion 'Samuel', 0x00;
EXEC sp_IniciarSesion 'Samuel', 0xBCD7F09F903F6B00155EDF49846CCDB97F2B799E40F30204ED12674BBB9FB1D7;

SELECT NombreUsuario AS 'Usuario', IntentosFallidos AS 'Intentos Fallidos', BloqueadoHasta AS 'Bloqueado Hasta'
FROM Usuarios
WHERE NombreUsuario = 'Samuel';

SELECT TOP 7 FechaHora AS 'Fecha y Hora', Accion AS 'Acción', Descripcion AS 'Descripción'
FROM Historial
WHERE IdUsuario = 4
ORDER BY IdHistorial DESC;

EXEC sp_DesbloquearUsuario 4, 1;
EXEC sp_IniciarSesion 'Samuel', 0xBCD7F09F903F6B00155EDF49846CCDB97F2B799E40F30204ED12674BBB9FB1D7;
GO

DELETE FROM Historial WHERE IdHistorial = 1;
GO
UPDATE Historial SET Descripcion = 'Texto cambiado' WHERE IdHistorial = 1;
GO

CREATE USER prueba_programa WITHOUT LOGIN;
ALTER ROLE rol_aplicacion ADD MEMBER prueba_programa;
GO
EXECUTE AS USER = 'prueba_programa';
EXEC sp_ObtenerSal 'Hector';

SELECT NombreUsuario, ContrasenaHash FROM Usuarios;
REVERT;
GO
DROP USER prueba_programa;
GO

SELECT pr.name AS 'Rol', pe.permission_name AS 'Permiso', pe.state_desc AS 'Estado'
FROM sys.database_permissions pe
INNER JOIN sys.database_principals pr ON pr.principal_id = pe.grantee_principal_id
WHERE pr.name = 'rol_aplicacion'
ORDER BY pe.state_desc, pe.permission_name;
GO

SELECT name AS 'Cuenta', type_desc AS 'Tipo de Cuenta', is_disabled AS 'Desactivada'
FROM sys.server_principals
WHERE IS_SRVROLEMEMBER('sysadmin', name) = 1
ORDER BY name;
GO

SELECT t.name AS 'Tabla', i.name AS 'Índice', i.type_desc AS 'Tipo de Índice'
FROM sys.indexes i
INNER JOIN sys.tables t ON t.object_id = i.object_id
WHERE i.name LIKE 'IX[_]%'
ORDER BY t.name, i.name;
GO

SELECT p.IdFamilia AS 'Id Familia', p.Puntaje AS 'Puntaje Calculado de una Vez', e.Puntaje AS 'Puntaje Calculado con la Edad'
FROM dbo.fn_PrioridadFamilias() p
INNER JOIN (SELECT f.IdFamilia,
                   (SELECT COUNT(*) FROM Integrantes i WHERE i.IdFamilia = f.IdFamilia AND dbo.fn_Edad(i.FechaNacimiento) < 6) * 2
                 + (SELECT COUNT(*) FROM Integrantes i WHERE i.IdFamilia = f.IdFamilia AND dbo.fn_Edad(i.FechaNacimiento) >= 6 AND dbo.fn_Edad(i.FechaNacimiento) < 18)
                 + (SELECT COUNT(*) FROM Integrantes i WHERE i.IdFamilia = f.IdFamilia AND dbo.fn_Edad(i.FechaNacimiento) >= 60) * 2
                 + (SELECT COUNT(*) FROM Integrantes i WHERE i.IdFamilia = f.IdFamilia AND i.TieneEnfermedad = 1) * 2
                 + (SELECT COUNT(*) FROM Integrantes i WHERE i.IdFamilia = f.IdFamilia AND i.TieneDiscapacidad = 1) * 2
                 + (SELECT COUNT(*) FROM Comunidades c WHERE c.IdComunidad = f.IdComunidad AND c.EsRural = 1) AS 'Puntaje'
            FROM Familias f) e ON e.IdFamilia = p.IdFamilia
WHERE p.Puntaje <> e.Puntaje;
GO

SELECT s.IdSucursal AS 'Id Sucursal', s.IdLote AS 'Id Lote', s.Stock AS 'Stock Calculado de una Vez', m.Stock AS 'Stock por Movimientos'
FROM dbo.fn_StockLotes() s
INNER JOIN (SELECT su.IdSucursal, l.IdLote,
                   ISNULL((SELECT l.Cantidad FROM Donaciones d WHERE d.IdDonacion = l.IdDonacion AND d.IdSucursal = su.IdSucursal), 0)
                 + ISNULL((SELECT SUM(dt.Cantidad) FROM DetalleTransferencia dt INNER JOIN Transferencias t ON t.IdTransferencia = dt.IdTransferencia
                           WHERE dt.IdLote = l.IdLote AND t.IdSucursalDestino = su.IdSucursal AND t.Estado = 'Recibida'), 0)
                 - ISNULL((SELECT SUM(dt.Cantidad) FROM DetalleTransferencia dt INNER JOIN Transferencias t ON t.IdTransferencia = dt.IdTransferencia
                           WHERE dt.IdLote = l.IdLote AND t.IdSucursalOrigen = su.IdSucursal AND t.Estado IN ('Enviada', 'Recibida')), 0)
                 - ISNULL((SELECT SUM(de.Cantidad) FROM DetalleEntrega de INNER JOIN Entregas e ON e.IdEntrega = de.IdEntrega
                           WHERE de.IdLote = l.IdLote AND e.IdSucursal = su.IdSucursal), 0)
                 - ISNULL((SELECT SUM(b.Cantidad) FROM Bajas b WHERE b.IdLote = l.IdLote AND b.IdSucursal = su.IdSucursal), 0) AS 'Stock'
            FROM Lotes l
            CROSS JOIN Sucursales su) m ON m.IdSucursal = s.IdSucursal AND m.IdLote = s.IdLote
WHERE s.Stock <> m.Stock;
GO

SET STATISTICS IO ON;
SET STATISTICS TIME ON;
EXEC sp_StockSucursal 1;
EXEC sp_FamiliasPorAtender NULL;
EXEC sp_NotificacionesUsuario 1;
SET STATISTICS IO OFF;
SET STATISTICS TIME OFF;
GO

EXEC sp_RegistrarArticulo 1, 'Lentejas', 'kg', 0, 20, 4;
GO

EXEC sp_RegistrarArticulo 1, 'Lentejas', 'kg', 0, 20, 4;
GO

SELECT a.IdArticulo AS 'Id Artículo', a.NombreArticulo AS 'Artículo', c.NombreCategoria AS 'Categoría', a.Unidad AS 'Unidad'
FROM Articulos a
INNER JOIN Categorias c ON c.IdCategoria = a.IdCategoria
WHERE a.NombreArticulo = 'Lentejas';
GO

EXEC sp_ModificarConfiguracionSeguridad 1, 5, 15, 10, 4;
GO

EXEC sp_ModificarConfiguracionSeguridad 1, 2, 15, 10, 1;
GO

EXEC sp_ModificarConfiguracionSeguridad 1, 5, 15, 10, 1;
EXEC sp_ListarConfiguracionSeguridad;
GO

SELECT c.MaximoIntentos AS 'Máximo de Intentos', c.MinutosBloqueo AS 'Minutos de Bloqueo',
       c.MinutosInactividad AS 'Minutos de Inactividad', u.NombreUsuario AS 'Usuario que la Modificó',
       c.FechaModificacion AS 'Fecha de Modificación'
FROM ConfiguracionSeguridad c
INNER JOIN Usuarios u ON u.IdUsuario = c.IdUsuarioModifica;
GO

SELECT t.name AS 'Tabla', COUNT(f.object_id) AS 'Claves Foráneas que Salen',
       (SELECT COUNT(*) FROM sys.foreign_keys r WHERE r.referenced_object_id = t.object_id) AS 'Claves Foráneas que Llegan'
FROM sys.tables t
LEFT JOIN sys.foreign_keys f ON f.parent_object_id = t.object_id
GROUP BY t.name, t.object_id
ORDER BY t.name;
GO

UPDATE Usuarios
SET ContrasenaHash = 0xD524F80B8538CF5BED504F1168A69A4000FAB8D7FF51F4AF3CA6AAF2355129E2,
    ContrasenaSal = 0x0E5FB24D03C4D728109C49D66F86FC92,
    Iteraciones = 600000, IntentosFallidos = 0, BloqueadoHasta = NULL, DebeCambiarContrasena = 1, Activo = 1
WHERE NombreUsuario = 'Davorg';

UPDATE Usuarios
SET ContrasenaHash = 0x68D821F1FD596C38DF20788F8ADA690B3E8365B4053806E2C521CB7AF2361A8C,
    ContrasenaSal = 0xE86B920EBCB4A955C09E116F7733497D,
    Iteraciones = 600000, IntentosFallidos = 0, BloqueadoHasta = NULL, DebeCambiarContrasena = 1, Activo = 1
WHERE NombreUsuario = 'Hector';

UPDATE Usuarios
SET ContrasenaHash = 0xE0149B74195CEF5724EBDF07A6CB3A9D7DCAE36170DD7909A3835F2D48EB73D0,
    ContrasenaSal = 0x59D0904DA3F977DB789D038CB6938A7C,
    Iteraciones = 600000, IntentosFallidos = 0, BloqueadoHasta = NULL, DebeCambiarContrasena = 1, Activo = 1
WHERE NombreUsuario = 'Cristhian';

UPDATE Usuarios
SET ContrasenaHash = 0xC8A4470C23343592FD670EEB311019640687921FE07175DAD5DAA0DE1881EF81,
    ContrasenaSal = 0x7799FD92182612F0EF26A680971684CF,
    Iteraciones = 600000, IntentosFallidos = 0, BloqueadoHasta = NULL, DebeCambiarContrasena = 1, Activo = 1
WHERE NombreUsuario = 'Samuel';

UPDATE Usuarios
SET ContrasenaHash = 0xCF27E7995AE4DED916C01E2F3AC84091FA1899368A9BA3A488E6A40C1B7537F9,
    ContrasenaSal = 0x078DE9CB8B9740D1A35AB5D71E1FB258,
    Iteraciones = 600000, IntentosFallidos = 0, BloqueadoHasta = NULL, DebeCambiarContrasena = 1, Activo = 1
WHERE NombreUsuario = 'Javier';

SELECT NombreUsuario AS 'Usuario', Activo AS 'Activo', IntentosFallidos AS 'Intentos Fallidos',
       BloqueadoHasta AS 'Bloqueado Hasta', DebeCambiarContrasena AS 'Debe Cambiar Contraseña'
FROM Usuarios
WHERE NombreUsuario IN ('Davorg', 'Hector', 'Javier', 'Cristhian', 'Samuel');
GO
