USE ManosSolidariasDB_V19;
GO

INSERT INTO Departamentos (NombreDepartamento) VALUES
('La Paz'),
('Santa Cruz'),
('Cochabamba'),
('Chuquisaca'),
('Oruro'),
('Potosí'),
('Tarija'),
('Beni'),
('Pando');

INSERT INTO Municipios (IdDepartamento, NombreMunicipio) VALUES
(1, 'La Paz'),
(1, 'El Alto'),
(1, 'Viacha'),
(1, 'Coroico'),
(1, 'Corocoro'),
(7, 'Tarija');

INSERT INTO Comunidades (IdMunicipio, NombreComunidad, EsRural) VALUES
(2, 'Villa Adela', 0),
(2, 'Senkata', 0),
(2, 'Ciudad Satélite', 0),
(1, 'Pampahasi', 0),
(1, 'Villa Fátima', 0),
(3, 'Irpa Chico', 1),
(4, 'Carmen Pampa', 1),
(5, 'Centro de Corocoro', 1);

INSERT INTO Sucursales (IdMunicipio, NombreSucursal, Zona, Calle, NumeroPuerta, TipoInmueble, NombreEdificio, Piso, NumeroDepartamento, ReferenciaDireccion, Telefono) VALUES
(1, 'Cáritas Arquidiocesana La Paz', 'Por confirmar', 'Por confirmar', 'S/N', 'Local', NULL, NULL, NULL, 'Dirección por confirmar', '22111222'),
(2, 'Cáritas Diócesis de El Alto', 'Por confirmar', 'Por confirmar', 'S/N', 'Local', NULL, NULL, NULL, 'Dirección por confirmar', '22333444'),
(4, 'Cáritas Coroico', 'Por confirmar', 'Por confirmar', 'S/N', 'Local', NULL, NULL, NULL, 'Dirección por confirmar', '22555666'),
(5, 'Cáritas Corocoro', 'Por confirmar', 'Por confirmar', 'S/N', 'Local', NULL, NULL, NULL, 'Dirección por confirmar', '22777888'),
(6, 'Cáritas Tarija', 'Por confirmar', 'Calle Oruro', 'S/N', 'Local', NULL, NULL, NULL, NULL, '46111222');

INSERT INTO Roles (NombreRol, NivelJerarquico, Descripcion) VALUES
('Administrador', 1, 'Nivel nacional: crea usuarios, sucursales, municipios y comunidades; ve el historial de todo el país y todo lo que puede hacer un Supervisor.'),
('Supervisor', 2, 'Nivel de sucursal: da de baja productos, envía o rechaza transferencias, ajusta prioridades, registra emergencias, campañas e instituciones y ve el historial de su sucursal.'),
('Empleado', 3, 'Nivel operativo: registra familias, integrantes, donaciones y entregas, solicita y recibe transferencias y ve solo su propio historial.');

INSERT INTO Usuarios (IdRol, IdSucursal, NombreUsuario, Nombres, Apellidos, ContrasenaHash, ContrasenaSal, Iteraciones, DebeCambiarContrasena) VALUES
(1, 1, 'Davorg', 'Davorg Alejandro', 'Rodriguez Paredes',
 0xD524F80B8538CF5BED504F1168A69A4000FAB8D7FF51F4AF3CA6AAF2355129E2,
 0x0E5FB24D03C4D728109C49D66F86FC92, 600000, 1),
(2, 2, 'Hector', 'Hector', 'Paredes',
 0x68D821F1FD596C38DF20788F8ADA690B3E8365B4053806E2C521CB7AF2361A8C,
 0xE86B920EBCB4A955C09E116F7733497D, 600000, 1),
(3, 2, 'Cristhian', 'Cristhian', 'Apellido por completar',
 0xE0149B74195CEF5724EBDF07A6CB3A9D7DCAE36170DD7909A3835F2D48EB73D0,
 0x59D0904DA3F977DB789D038CB6938A7C, 600000, 1),
(3, 1, 'Samuel', 'Samuel', 'Rojas',
 0xC8A4470C23343592FD670EEB311019640687921FE07175DAD5DAA0DE1881EF81,
 0x7799FD92182612F0EF26A680971684CF, 600000, 1),
(2, 5, 'Javier', 'Javier', 'Medrano',
 0xCF27E7995AE4DED916C01E2F3AC84091FA1899368A9BA3A488E6A40C1B7537F9,
 0x078DE9CB8B9740D1A35AB5D71E1FB258, 600000, 1);

INSERT INTO NivelesPrioridad (NombreNivel, PuntajeMinimo, PuntajeMaximo) VALUES
('Baja', 0, 1),
('Media', 2, 3),
('Alta', 4, 5),
('Crítica', 6, 100);

INSERT INTO Familias (IdComunidad, Zona, Calle, NumeroPuerta, TipoInmueble, NombreEdificio, Piso, NumeroDepartamento, ReferenciaDireccion, Telefono, IdUsuarioRegistro) VALUES
(1, 'Villa Adela', 'Calle 5', '1420', 'Casa', NULL, NULL, NULL, NULL, '75111222', 3),
(1, 'Villa Adela', 'Av. Bolivia', '233', 'Casa', NULL, NULL, NULL, NULL, '75222333', 3),
(2, 'Senkata', 'Calle Los Andes', '88', 'Casa', NULL, NULL, NULL, NULL, '75333444', 3),
(3, 'Ciudad Satélite', 'Plaza Juana Azurduy', '4', 'Casa', NULL, NULL, NULL, 'Casa 4 sobre la plaza', '75444555', 3),
(4, 'Pampahasi', 'Calle Illampu', '310', 'Departamento', 'Edificio Illampu', '2', '2B', 'Puerta de reja negra', '76111222', 4),
(6, 'Irpa Chico', 'Camino principal', 'S/N', 'Casa', NULL, NULL, NULL, 'Lote 17 de la comunidad', NULL, 4),
(5, 'Villa Fátima', 'Av. Tito Yupanqui', '552', 'Casa', NULL, NULL, NULL, NULL, '76222333', 4),
(7, 'Carmen Pampa', 'Camino a Carmen Pampa', 'S/N', 'Casa', NULL, NULL, NULL, 'Casa 9 de la comunidad', NULL, 1);

UPDATE Familias
SET IdNivelAjustado = 3, MotivoAjuste = 'El jefe de hogar perdió su empleo y la familia no tiene ingresos fijos.'
WHERE IdFamilia = 7;

INSERT INTO Integrantes (IdFamilia, Nombres, Apellidos, Documento, FechaNacimiento, Sexo, EsJefeHogar, TieneEnfermedad, TieneDiscapacidad) VALUES
(1, 'William', 'Justiniano Peña', '6012345 LP', '1980-03-14', 'M', 1, 0, 0),
(1, 'Sophie', 'Parada Cuéllar', '6123456 LP', '1984-07-22', 'F', 0, 0, 0),
(1, 'Alfie', 'Justiniano Parada', '13456781 LP', '2019-05-10', 'M', 0, 0, 0),
(1, 'Poppy', 'Justiniano Parada', '13567812 LP', '2023-09-03', 'F', 0, 0, 0),
(1, 'Margaret', 'Peña Saucedo', '2345678 LP', '1950-11-30', 'F', 0, 1, 0),
(2, 'Edward', 'Rivero Antelo', '3456789 LP', '1958-01-18', 'M', 1, 0, 0),
(2, 'Isla', 'Montero Suárez', '3567891 LP', '1962-06-05', 'F', 0, 0, 1),
(3, 'Charlotte', 'Vaca Roca', '8012345 LP', '1990-02-27', 'F', 1, 0, 0),
(3, 'Arthur', 'Añez Vaca', '14567892 LP', '2015-08-19', 'M', 0, 0, 0),
(3, 'Lily', 'Añez Vaca', '15678923 LP', '2021-04-11', 'F', 0, 0, 0),
(4, 'Albert', 'Saucedo Chávez', '1234567 LP', '1945-04-09', 'M', 1, 1, 0),
(5, 'Jessica', 'Ribera Montero', '7012345 LP', '1987-09-12', 'F', 1, 0, 0),
(5, 'Jacob', 'Paz Ribera', '16789234 LP', '2012-02-03', 'M', 0, 0, 0),
(5, 'Evie', 'Paz Ribera', '17892345 LP', '2018-06-29', 'F', 0, 0, 0),
(6, 'Harry', 'Antelo Suárez', '4012345 LP', '1970-05-17', 'M', 1, 0, 0),
(6, 'Emily', 'Chávez Rojas', '4123456 LP', '1972-08-08', 'F', 0, 0, 0),
(6, 'Noah', 'Antelo Chávez', '18923456 LP', '2012-11-20', 'M', 0, 0, 0),
(6, 'Ava', 'Antelo Chávez', '19234567 LP', '2017-03-14', 'F', 0, 0, 1),
(7, 'Daniel', 'Peña Roca', '8123456 LP', '1988-01-30', 'M', 1, 0, 0),
(7, 'Chloe', 'Justiniano Vaca', '8234567 LP', '1991-10-10', 'F', 0, 0, 0),
(7, 'Leo', 'Peña Justiniano', '20345678 LP', '2020-12-01', 'M', 0, 0, 0),
(8, 'Freddie', 'Cuéllar Paz', '9345678 LP', '1982-04-04', 'M', 1, 0, 0),
(8, 'Grace', 'Rivero Peña', '9456789 LP', '1985-09-15', 'F', 0, 1, 0),
(8, 'Oscar', 'Cuéllar Rivero', '21456789 LP', '2014-01-22', 'M', 0, 0, 0);

INSERT INTO Instituciones (IdComunidad, NombreInstitucion, TipoInstitucion, PersonasAtendidas, Zona, Calle, NumeroPuerta, TipoInmueble, NombreEdificio, Piso, NumeroDepartamento, ReferenciaDireccion, Telefono) VALUES
(5, 'Hogar de Adultos Mayores Villa Fátima', 'Hogar de adultos mayores', 45, 'Villa Fátima', 'Por confirmar', 'S/N', 'Casa', NULL, NULL, NULL, 'Dirección por confirmar', '22456123'),
(3, 'Hogar de Niños Ciudad Satélite', 'Hogar de niños', 30, 'Ciudad Satélite', 'Por confirmar', 'S/N', 'Casa', NULL, NULL, NULL, 'Dirección por confirmar', NULL),
(4, 'Comedor Popular Pampahasi', 'Comedor popular', 80, 'Pampahasi', 'Por confirmar', 'S/N', 'Local', NULL, NULL, NULL, 'Dirección por confirmar', NULL);

INSERT INTO Emergencias (IdMunicipio, NombreEmergencia, TipoEmergencia, NivelAlerta, FechaInicio, FechaFin) VALUES
(2, 'Granizada en El Alto 2026', 'Granizada', 'Naranja', '2026-11-02', NULL),
(5, 'Heladas en Corocoro 2026', 'Helada', 'Amarilla', '2026-06-10', '2026-08-31'),
(1, 'Mazamorra en Pampahasi 2026', 'Mazamorra', 'Roja', '2026-02-05', '2026-03-15'),
(6, 'Heladas en Tarija 2026', 'Helada', 'Naranja', '2026-11-05', NULL);

INSERT INTO Campanas (IdSucursal, IdEmergencia, NombreCampana, FechaInicio, FechaFin) VALUES
(1, NULL, 'Campaña Abriguemos La Paz 2026', '2026-05-01', '2026-08-31'),
(2, 1, 'Ayuda por la granizada en El Alto', '2026-11-03', NULL);

INSERT INTO Categorias (NombreCategoria) VALUES
('Alimentos'),
('Agua embotellada'),
('Medicamentos básicos'),
('Ropa y abrigo'),
('Colchones y frazadas'),
('Higiene y limpieza');

INSERT INTO Articulos (IdCategoria, NombreArticulo, Unidad, EsPerecedero, StockMinimo) VALUES
(1, 'Arroz', 'kg', 1, 100),
(1, 'Fideo', 'kg', 1, 80),
(1, 'Azúcar', 'kg', 1, 80),
(1, 'Aceite comestible', 'litro', 1, 50),
(1, 'Leche en polvo', 'kg', 1, 30),
(1, 'Atún en lata', 'unidad', 1, 100),
(2, 'Agua embotellada de 2 litros', 'unidad', 1, 200),
(3, 'Paracetamol 500 mg', 'caja', 1, 20),
(3, 'Sales de rehidratación oral', 'sobre', 1, 100),
(4, 'Chamarra de abrigo infantil', 'unidad', 0, 20),
(5, 'Frazada', 'unidad', 0, 30),
(5, 'Colchón de una plaza', 'unidad', 0, 10),
(6, 'Jabón de tocador', 'unidad', 0, 100),
(6, 'Detergente en polvo', 'kg', 0, 30);

INSERT INTO Donantes (NombreDonante, TipoDonante, Telefono, Correo) VALUES
('Misereor', 'Cooperación internacional', NULL, NULL),
('Parroquia San Roque', 'Parroquia', '22456789', NULL),
('Distribuidora Illimani S.R.L.', 'Empresa', '22567890', 'contacto@illimani.bo'),
('Harry Cuéllar Thompson', 'Persona', '71234567', 'harry.cuellar@gmail.com'),
('Emily Rivero Hughes', 'Persona', '72345678', NULL);

INSERT INTO Donaciones (IdDonante, IdSucursal, IdUsuario, IdCampana, FechaDonacion, MontoDinero, Observacion) VALUES
(1, 1, 4, NULL, '2026-10-20T09:30:00', 5000, 'Aporte para familias del departamento de La Paz'),
(2, 1, 4, 1, '2026-07-15T15:00:00', 0, 'Campaña de abrigo'),
(NULL, 2, 3, 2, '2026-11-05T11:15:00', 0, 'Donación anónima recibida en la parroquia'),
(3, 2, 3, 2, '2026-11-08T10:00:00', 0, NULL),
(4, 2, 3, NULL, '2026-11-12T16:45:00', 300, 'Donación de medicamentos');

INSERT INTO Lotes (IdDonacion, IdArticulo, Cantidad, FechaVencimiento) VALUES
(1, 1, 300, '2027-06-30'),
(1, 2, 200, '2027-03-31'),
(1, 3, 150, '2027-08-31'),
(1, 4, 100, '2027-02-28'),
(1, 5, 60, '2026-12-10'),
(1, 6, 300, '2028-01-31'),
(2, 10, 40, NULL),
(2, 11, 80, NULL),
(2, 12, 15, NULL),
(3, 7, 500, '2027-11-30'),
(3, 13, 200, NULL),
(3, 14, 50, NULL),
(4, 1, 200, '2027-05-31'),
(4, 2, 150, '2027-04-30'),
(4, 4, 80, '2027-03-31'),
(4, 6, 200, '2028-02-29'),
(5, 8, 50, '2027-09-30'),
(5, 9, 200, '2026-12-05'),
(4, 5, 20, '2026-11-15');

INSERT INTO Bajas (IdLote, IdSucursal, IdUsuario, Cantidad, Motivo, FechaBaja, Observacion) VALUES
(19, 2, 2, 5, 'Vencido', '2026-11-16T09:00:00', 'Bolsas de leche vencidas retiradas del depósito');

INSERT INTO Entregas (IdFamilia, IdInstitucion, IdSucursal, IdUsuario, IdEmergencia, FechaEntrega, Observacion) VALUES
(1, NULL, 2, 3, NULL, '2026-11-03T10:00:00', NULL),
(3, NULL, 2, 3, 1, '2026-11-10T11:30:00', 'Familia afectada por la granizada'),
(4, NULL, 1, 4, NULL, '2026-11-17T09:15:00', 'Adulto mayor que vive solo'),
(5, NULL, 1, 4, NULL, '2026-11-14T14:00:00', NULL),
(6, NULL, 1, 4, NULL, '2026-11-06T12:00:00', NULL),
(NULL, 1, 1, 4, NULL, '2026-11-18T10:00:00', 'Entrega mensual al hogar');

INSERT INTO DetalleEntrega (IdEntrega, IdLote, Cantidad) VALUES
(1, 13, 10),
(1, 14, 5),
(1, 15, 2),
(1, 16, 8),
(2, 13, 10),
(2, 14, 5),
(2, 15, 2),
(2, 16, 8),
(2, 10, 12),
(3, 1, 5),
(3, 5, 1),
(3, 8, 2),
(4, 1, 10),
(4, 2, 5),
(4, 3, 4),
(4, 4, 2),
(4, 6, 8),
(4, 7, 2),
(5, 1, 10),
(5, 2, 5),
(5, 4, 2),
(5, 8, 2),
(6, 1, 30),
(6, 5, 6),
(6, 3, 10);

INSERT INTO Transferencias (IdSucursalOrigen, IdSucursalDestino, Motivo, Estado, IdUsuarioSolicita, FechaSolicitud, IdUsuarioResponde, FechaRespuesta, IdUsuarioRecibe, FechaRecepcion) VALUES
(1, 5, 'Apoyo a familias afectadas por heladas en Tarija', 'Recibida', 5, '2026-11-11T09:00:00', 1, '2026-11-12T08:30:00', 5, '2026-11-14T17:00:00'),
(1, 5, 'Alimentos para comedores de Tarija', 'Solicitada', 5, '2026-11-19T10:00:00', NULL, NULL, NULL, NULL),
(2, 1, 'Agua para el Comedor Popular Pampahasi', 'Enviada', 4, '2026-11-15T09:00:00', 2, '2026-11-16T10:00:00', NULL, NULL),
(1, 2, 'Colchones para familias afectadas por la granizada', 'Rechazada', 3, '2026-11-13T09:00:00', 1, '2026-11-13T15:00:00', NULL, NULL);

INSERT INTO DetalleTransferencia (IdTransferencia, IdLote, Cantidad) VALUES
(1, 8, 20),
(1, 1, 50),
(1, 7, 10),
(2, 6, 40),
(2, 3, 30),
(3, 10, 50),
(4, 9, 10);

INSERT INTO Historial (IdUsuario, IdSucursal, FechaHora, Modulo, Accion, IdRegistro, Descripcion) VALUES
(4, 1, '2026-07-15T15:00:00', 'Donaciones', 'Registro', 2, 'Donación recibida'),
(4, 1, '2026-10-20T09:30:00', 'Donaciones', 'Registro', 1, 'Donación recibida'),
(3, 2, '2026-11-03T10:00:00', 'Entregas', 'Entrega', 1, 'Entrega de ayuda a una familia'),
(3, 2, '2026-11-05T11:15:00', 'Donaciones', 'Registro', 3, 'Donación recibida'),
(4, 1, '2026-11-06T12:00:00', 'Entregas', 'Entrega', 5, 'Entrega de ayuda a una familia'),
(3, 2, '2026-11-08T10:00:00', 'Donaciones', 'Registro', 4, 'Donación recibida'),
(3, 2, '2026-11-10T11:30:00', 'Entregas', 'Entrega', 2, 'Entrega de ayuda a una familia'),
(5, 5, '2026-11-11T09:00:00', 'Transferencias', 'Solicitud', 1, 'Solicitud de recursos a otra sucursal'),
(1, 1, '2026-11-12T08:30:00', 'Transferencias', 'Envío', 1, 'Se enviaron los recursos solicitados'),
(3, 2, '2026-11-12T16:45:00', 'Donaciones', 'Registro', 5, 'Donación recibida'),
(3, 2, '2026-11-13T09:00:00', 'Transferencias', 'Solicitud', 4, 'Solicitud de recursos a otra sucursal'),
(1, 1, '2026-11-13T15:00:00', 'Transferencias', 'Rechazo', 4, 'Se rechazó la solicitud de recursos'),
(4, 1, '2026-11-14T14:00:00', 'Entregas', 'Entrega', 4, 'Entrega de ayuda a una familia'),
(5, 5, '2026-11-14T17:00:00', 'Transferencias', 'Recepción', 1, 'Se confirmó la llegada de los recursos'),
(4, 1, '2026-11-15T09:00:00', 'Transferencias', 'Solicitud', 3, 'Solicitud de recursos a otra sucursal'),
(2, 2, '2026-11-16T09:00:00', 'Inventario', 'Baja', 19, 'Baja de un lote por motivo: Vencido'),
(2, 2, '2026-11-16T10:00:00', 'Transferencias', 'Envío', 3, 'Se enviaron los recursos solicitados'),
(4, 1, '2026-11-17T09:15:00', 'Entregas', 'Entrega', 3, 'Entrega de ayuda a una familia'),
(4, 1, '2026-11-18T10:00:00', 'Entregas', 'Entrega', 6, 'Entrega de ayuda a una institución'),
(5, 5, '2026-11-19T10:00:00', 'Transferencias', 'Solicitud', 2, 'Solicitud de recursos a otra sucursal'),
(1, 1, '2026-11-20T11:00:00', 'Familias', 'Ajuste de prioridad', 7, 'Prioridad ajustada a Alta. Motivo: El jefe de hogar perdió su empleo y la familia no tiene ingresos fijos.');
GO
