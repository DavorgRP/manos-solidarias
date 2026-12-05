USE master;
GO

IF DB_ID('ManosSolidariasDB_V19') IS NOT NULL
BEGIN
    ALTER DATABASE ManosSolidariasDB_V19 SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE ManosSolidariasDB_V19;
END
GO

CREATE DATABASE ManosSolidariasDB_V19;
GO
USE ManosSolidariasDB_V19;
GO

CREATE TABLE Departamentos (
    IdDepartamento INT IDENTITY(1,1) NOT NULL,
    NombreDepartamento VARCHAR(30) NOT NULL,
    CONSTRAINT PK_Departamentos PRIMARY KEY (IdDepartamento),
    CONSTRAINT UQ_Departamentos_NombreDepartamento UNIQUE (NombreDepartamento)
);

CREATE TABLE Municipios (
    IdMunicipio INT IDENTITY(1,1) NOT NULL,
    IdDepartamento INT NOT NULL,
    NombreMunicipio VARCHAR(60) NOT NULL,
    CONSTRAINT PK_Municipios PRIMARY KEY (IdMunicipio),
    CONSTRAINT UQ_Municipios_Departamento_Nombre UNIQUE (IdDepartamento, NombreMunicipio),
    CONSTRAINT FK_Municipios_Departamentos FOREIGN KEY (IdDepartamento) REFERENCES Departamentos (IdDepartamento)
);

CREATE TABLE Comunidades (
    IdComunidad INT IDENTITY(1,1) NOT NULL,
    IdMunicipio INT NOT NULL,
    NombreComunidad VARCHAR(80) NOT NULL,
    EsRural BIT NOT NULL CONSTRAINT DF_Comunidades_EsRural DEFAULT 0,
    CONSTRAINT PK_Comunidades PRIMARY KEY (IdComunidad),
    CONSTRAINT UQ_Comunidades_Municipio_Nombre UNIQUE (IdMunicipio, NombreComunidad),
    CONSTRAINT FK_Comunidades_Municipios FOREIGN KEY (IdMunicipio) REFERENCES Municipios (IdMunicipio)
);

CREATE TABLE Sucursales (
    IdSucursal INT IDENTITY(1,1) NOT NULL,
    IdMunicipio INT NOT NULL,
    NombreSucursal VARCHAR(80) NOT NULL,
    Zona VARCHAR(60) NOT NULL,
    Calle VARCHAR(80) NOT NULL,
    NumeroPuerta VARCHAR(10) NOT NULL,
    TipoInmueble VARCHAR(15) NOT NULL CONSTRAINT DF_Sucursales_TipoInmueble DEFAULT 'Casa',
    NombreEdificio VARCHAR(60) NULL,
    Piso VARCHAR(10) NULL,
    NumeroDepartamento VARCHAR(10) NULL,
    ReferenciaDireccion VARCHAR(150) NULL,
    Telefono VARCHAR(8) NULL,
    Activo BIT NOT NULL CONSTRAINT DF_Sucursales_Activo DEFAULT 1,
    FechaApertura DATETIME NOT NULL CONSTRAINT DF_Sucursales_FechaApertura DEFAULT SYSDATETIME(),
    CONSTRAINT PK_Sucursales PRIMARY KEY (IdSucursal),
    CONSTRAINT CK_Sucursales_Direccion CHECK (LEN(Zona) > 0 AND LEN(Calle) > 0 AND LEN(NumeroPuerta) > 0),
    CONSTRAINT CK_Sucursales_TipoInmueble CHECK (TipoInmueble IN ('Casa', 'Edificio', 'Condominio', 'Local', 'Lote')),
    CONSTRAINT CK_Sucursales_Edificio CHECK ((TipoInmueble IN ('Edificio', 'Condominio') AND NombreEdificio IS NOT NULL)
                                   OR (TipoInmueble NOT IN ('Edificio', 'Condominio') AND NombreEdificio IS NULL AND Piso IS NULL AND NumeroDepartamento IS NULL)),
    CONSTRAINT UQ_Sucursales_NombreSucursal UNIQUE (NombreSucursal),
    CONSTRAINT FK_Sucursales_Municipios FOREIGN KEY (IdMunicipio) REFERENCES Municipios (IdMunicipio),
    CONSTRAINT CK_Sucursales_Telefono CHECK (Telefono LIKE '________')
);

CREATE TABLE Roles (
    IdRol INT IDENTITY(1,1) NOT NULL,
    NombreRol VARCHAR(30) NOT NULL,
    NivelJerarquico INT NOT NULL,
    Descripcion VARCHAR(250) NOT NULL,
    CONSTRAINT PK_Roles PRIMARY KEY (IdRol),
    CONSTRAINT UQ_Roles_NombreRol UNIQUE (NombreRol),
    CONSTRAINT UQ_Roles_NivelJerarquico UNIQUE (NivelJerarquico),
    CONSTRAINT CK_Roles_NivelJerarquico CHECK (NivelJerarquico >= 1 AND NivelJerarquico <= 5)
);

CREATE TABLE Usuarios (
    IdUsuario INT IDENTITY(1,1) NOT NULL,
    IdRol INT NOT NULL,
    IdSucursal INT NOT NULL,
    NombreUsuario VARCHAR(30) NOT NULL,
    Nombres VARCHAR(60) NOT NULL,
    Apellidos VARCHAR(80) NOT NULL,
    ContrasenaHash VARBINARY(32) NOT NULL,
    ContrasenaSal VARBINARY(16) NOT NULL,
    Iteraciones INT NOT NULL CONSTRAINT DF_Usuarios_Iteraciones DEFAULT 600000,
    IntentosFallidos INT NOT NULL CONSTRAINT DF_Usuarios_IntentosFallidos DEFAULT 0,
    BloqueadoHasta DATETIME NULL,
    DebeCambiarContrasena BIT NOT NULL CONSTRAINT DF_Usuarios_DebeCambiarContrasena DEFAULT 1,
    FechaCambioContrasena DATETIME NOT NULL CONSTRAINT DF_Usuarios_FechaCambioContrasena DEFAULT SYSDATETIME(),
    UltimoIngreso DATETIME NULL,
    Activo BIT NOT NULL CONSTRAINT DF_Usuarios_Activo DEFAULT 1,
    FechaCreacion DATETIME NOT NULL CONSTRAINT DF_Usuarios_FechaCreacion DEFAULT SYSDATETIME(),
    CONSTRAINT PK_Usuarios PRIMARY KEY (IdUsuario),
    CONSTRAINT UQ_Usuarios_NombreUsuario UNIQUE (NombreUsuario),
    CONSTRAINT FK_Usuarios_Roles FOREIGN KEY (IdRol) REFERENCES Roles (IdRol),
    CONSTRAINT FK_Usuarios_Sucursales FOREIGN KEY (IdSucursal) REFERENCES Sucursales (IdSucursal),
    CONSTRAINT CK_Usuarios_NombreUsuario CHECK (NombreUsuario LIKE '____%' AND NombreUsuario NOT LIKE '% %'),
    CONSTRAINT CK_Usuarios_ContrasenaHash CHECK (DATALENGTH(ContrasenaHash) = 32),
    CONSTRAINT CK_Usuarios_ContrasenaSal CHECK (DATALENGTH(ContrasenaSal) = 16),
    CONSTRAINT CK_Usuarios_Iteraciones CHECK (Iteraciones >= 100000),
    CONSTRAINT CK_Usuarios_IntentosFallidos CHECK (IntentosFallidos >= 0)
);

CREATE TABLE ConfiguracionSeguridad (
    IdConfiguracion INT NOT NULL CONSTRAINT DF_ConfiguracionSeguridad_IdConfiguracion DEFAULT 1,
    MaximoIntentos INT NOT NULL CONSTRAINT DF_ConfiguracionSeguridad_MaximoIntentos DEFAULT 5,
    MinutosBloqueo INT NOT NULL CONSTRAINT DF_ConfiguracionSeguridad_MinutosBloqueo DEFAULT 15,
    MinutosInactividad INT NOT NULL CONSTRAINT DF_ConfiguracionSeguridad_MinutosInactividad DEFAULT 10,
    IteracionesPorDefecto INT NOT NULL CONSTRAINT DF_ConfiguracionSeguridad_IteracionesPorDefecto DEFAULT 600000,
    ClaveSalFalsa VARBINARY(32) NOT NULL CONSTRAINT DF_ConfiguracionSeguridad_ClaveSalFalsa DEFAULT CRYPT_GEN_RANDOM(32),
    IdUsuarioModifica INT NULL,
    FechaModificacion DATETIME NULL,
    CONSTRAINT PK_ConfiguracionSeguridad PRIMARY KEY (IdConfiguracion),
    CONSTRAINT FK_ConfiguracionSeguridad_Usuarios FOREIGN KEY (IdUsuarioModifica) REFERENCES Usuarios (IdUsuario),
    CONSTRAINT CK_ConfiguracionSeguridad_IdConfiguracion CHECK (IdConfiguracion = 1),
    CONSTRAINT CK_ConfiguracionSeguridad_MaximoIntentos CHECK (MaximoIntentos >= 3 AND MaximoIntentos <= 10),
    CONSTRAINT CK_ConfiguracionSeguridad_MinutosBloqueo CHECK (MinutosBloqueo >= 1 AND MinutosBloqueo <= 1440),
    CONSTRAINT CK_ConfiguracionSeguridad_MinutosInactividad CHECK (MinutosInactividad >= 1 AND MinutosInactividad <= 120),
    CONSTRAINT CK_ConfiguracionSeguridad_IteracionesPorDefecto CHECK (IteracionesPorDefecto >= 100000)
);

INSERT INTO ConfiguracionSeguridad DEFAULT VALUES;

CREATE TABLE NivelesPrioridad (
    IdNivel INT IDENTITY(1,1) NOT NULL,
    NombreNivel VARCHAR(20) NOT NULL,
    PuntajeMinimo INT NOT NULL,
    PuntajeMaximo INT NOT NULL,
    CONSTRAINT PK_NivelesPrioridad PRIMARY KEY (IdNivel),
    CONSTRAINT UQ_NivelesPrioridad_NombreNivel UNIQUE (NombreNivel),
    CONSTRAINT CK_NivelesPrioridad_Rango CHECK (PuntajeMinimo >= 0 AND PuntajeMaximo >= PuntajeMinimo)
);

CREATE TABLE Familias (
    IdFamilia INT IDENTITY(1,1) NOT NULL,
    IdComunidad INT NOT NULL,
    Zona VARCHAR(60) NOT NULL,
    Calle VARCHAR(80) NOT NULL,
    NumeroPuerta VARCHAR(10) NOT NULL,
    TipoInmueble VARCHAR(15) NOT NULL CONSTRAINT DF_Familias_TipoInmueble DEFAULT 'Casa',
    NombreEdificio VARCHAR(60) NULL,
    Piso VARCHAR(10) NULL,
    NumeroDepartamento VARCHAR(10) NULL,
    ReferenciaDireccion VARCHAR(150) NULL,
    Telefono VARCHAR(8) NULL,
    IdUsuarioRegistro INT NOT NULL,
    FechaRegistro DATETIME NOT NULL CONSTRAINT DF_Familias_FechaRegistro DEFAULT SYSDATETIME(),
    IdNivelAjustado INT NULL,
    MotivoAjuste VARCHAR(200) NULL,
    CONSTRAINT PK_Familias PRIMARY KEY (IdFamilia),
    CONSTRAINT CK_Familias_Direccion CHECK (LEN(Zona) > 0 AND LEN(Calle) > 0 AND LEN(NumeroPuerta) > 0),
    CONSTRAINT CK_Familias_TipoInmueble CHECK (TipoInmueble IN ('Casa', 'Departamento')),
    CONSTRAINT CK_Familias_Vivienda CHECK ((TipoInmueble = 'Departamento' AND NombreEdificio IS NOT NULL AND Piso IS NOT NULL AND NumeroDepartamento IS NOT NULL)
                                   OR (TipoInmueble = 'Casa' AND NombreEdificio IS NULL AND Piso IS NULL AND NumeroDepartamento IS NULL)),
    CONSTRAINT FK_Familias_Comunidades FOREIGN KEY (IdComunidad) REFERENCES Comunidades (IdComunidad),
    CONSTRAINT FK_Familias_Usuarios FOREIGN KEY (IdUsuarioRegistro) REFERENCES Usuarios (IdUsuario),
    CONSTRAINT FK_Familias_NivelesPrioridad FOREIGN KEY (IdNivelAjustado) REFERENCES NivelesPrioridad (IdNivel),
    CONSTRAINT CK_Familias_Telefono CHECK (Telefono LIKE '________'),
    CONSTRAINT CK_Familias_Ajuste CHECK ((IdNivelAjustado IS NULL AND MotivoAjuste IS NULL) OR (IdNivelAjustado IS NOT NULL AND MotivoAjuste IS NOT NULL))
);

CREATE TABLE Integrantes (
    IdIntegrante INT IDENTITY(1,1) NOT NULL,
    IdFamilia INT NOT NULL,
    Nombres VARCHAR(60) NOT NULL,
    Apellidos VARCHAR(80) NOT NULL,
    Documento VARCHAR(20) NOT NULL,
    FechaNacimiento DATE NOT NULL,
    Sexo CHAR(1) NOT NULL,
    EsJefeHogar BIT NOT NULL CONSTRAINT DF_Integrantes_EsJefeHogar DEFAULT 0,
    TieneEnfermedad BIT NOT NULL CONSTRAINT DF_Integrantes_TieneEnfermedad DEFAULT 0,
    TieneDiscapacidad BIT NOT NULL CONSTRAINT DF_Integrantes_TieneDiscapacidad DEFAULT 0,
    CONSTRAINT PK_Integrantes PRIMARY KEY (IdIntegrante),
    CONSTRAINT UQ_Integrantes_Documento UNIQUE (Documento),
    CONSTRAINT FK_Integrantes_Familias FOREIGN KEY (IdFamilia) REFERENCES Familias (IdFamilia),
    CONSTRAINT CK_Integrantes_Documento CHECK (Documento LIKE '_____%'),
    CONSTRAINT CK_Integrantes_FechaNacimiento CHECK (FechaNacimiento >= '1900-01-01' AND FechaNacimiento <= SYSDATETIME()),
    CONSTRAINT CK_Integrantes_Sexo CHECK (Sexo IN ('F', 'M'))
);

CREATE TABLE Instituciones (
    IdInstitucion INT IDENTITY(1,1) NOT NULL,
    IdComunidad INT NOT NULL,
    NombreInstitucion VARCHAR(100) NOT NULL,
    TipoInstitucion VARCHAR(40) NOT NULL,
    PersonasAtendidas INT NOT NULL,
    Zona VARCHAR(60) NOT NULL,
    Calle VARCHAR(80) NOT NULL,
    NumeroPuerta VARCHAR(10) NOT NULL,
    TipoInmueble VARCHAR(15) NOT NULL CONSTRAINT DF_Instituciones_TipoInmueble DEFAULT 'Casa',
    NombreEdificio VARCHAR(60) NULL,
    Piso VARCHAR(10) NULL,
    NumeroDepartamento VARCHAR(10) NULL,
    ReferenciaDireccion VARCHAR(150) NULL,
    Telefono VARCHAR(8) NULL,
    CONSTRAINT PK_Instituciones PRIMARY KEY (IdInstitucion),
    CONSTRAINT CK_Instituciones_Direccion CHECK (LEN(Zona) > 0 AND LEN(Calle) > 0 AND LEN(NumeroPuerta) > 0),
    CONSTRAINT CK_Instituciones_TipoInmueble CHECK (TipoInmueble IN ('Casa', 'Edificio', 'Condominio', 'Local', 'Lote')),
    CONSTRAINT CK_Instituciones_Edificio CHECK ((TipoInmueble IN ('Edificio', 'Condominio') AND NombreEdificio IS NOT NULL)
                                   OR (TipoInmueble NOT IN ('Edificio', 'Condominio') AND NombreEdificio IS NULL AND Piso IS NULL AND NumeroDepartamento IS NULL)),
    CONSTRAINT UQ_Instituciones_NombreInstitucion UNIQUE (NombreInstitucion),
    CONSTRAINT FK_Instituciones_Comunidades FOREIGN KEY (IdComunidad) REFERENCES Comunidades (IdComunidad),
    CONSTRAINT CK_Instituciones_TipoInstitucion CHECK (TipoInstitucion IN ('Hogar de adultos mayores', 'Hogar de niños', 'Centro penitenciario', 'Comedor popular', 'Centro para personas con discapacidad', 'Albergue de migrantes')),
    CONSTRAINT CK_Instituciones_PersonasAtendidas CHECK (PersonasAtendidas > 0),
    CONSTRAINT CK_Instituciones_Telefono CHECK (Telefono LIKE '________')
);

CREATE TABLE Emergencias (
    IdEmergencia INT IDENTITY(1,1) NOT NULL,
    IdMunicipio INT NOT NULL,
    NombreEmergencia VARCHAR(100) NOT NULL,
    TipoEmergencia VARCHAR(30) NOT NULL,
    NivelAlerta VARCHAR(10) NOT NULL,
    FechaInicio DATE NOT NULL,
    FechaFin DATE NULL,
    CONSTRAINT PK_Emergencias PRIMARY KEY (IdEmergencia),
    CONSTRAINT UQ_Emergencias_NombreEmergencia UNIQUE (NombreEmergencia),
    CONSTRAINT FK_Emergencias_Municipios FOREIGN KEY (IdMunicipio) REFERENCES Municipios (IdMunicipio),
    CONSTRAINT CK_Emergencias_TipoEmergencia CHECK (TipoEmergencia IN ('Inundación', 'Riada', 'Mazamorra', 'Granizada', 'Helada', 'Sequía', 'Incendio', 'Bloqueo de caminos')),
    CONSTRAINT CK_Emergencias_NivelAlerta CHECK (NivelAlerta IN ('Amarilla', 'Naranja', 'Roja')),
    CONSTRAINT CK_Emergencias_Fechas CHECK (FechaFin >= FechaInicio)
);

CREATE TABLE Campanas (
    IdCampana INT IDENTITY(1,1) NOT NULL,
    IdSucursal INT NOT NULL,
    IdEmergencia INT NULL,
    NombreCampana VARCHAR(100) NOT NULL,
    FechaInicio DATE NOT NULL,
    FechaFin DATE NULL,
    CONSTRAINT PK_Campanas PRIMARY KEY (IdCampana),
    CONSTRAINT UQ_Campanas_NombreCampana UNIQUE (NombreCampana),
    CONSTRAINT FK_Campanas_Sucursales FOREIGN KEY (IdSucursal) REFERENCES Sucursales (IdSucursal),
    CONSTRAINT FK_Campanas_Emergencias FOREIGN KEY (IdEmergencia) REFERENCES Emergencias (IdEmergencia),
    CONSTRAINT CK_Campanas_Fechas CHECK (FechaFin >= FechaInicio)
);

CREATE TABLE Categorias (
    IdCategoria INT IDENTITY(1,1) NOT NULL,
    NombreCategoria VARCHAR(50) NOT NULL,
    CONSTRAINT PK_Categorias PRIMARY KEY (IdCategoria),
    CONSTRAINT UQ_Categorias_NombreCategoria UNIQUE (NombreCategoria)
);

CREATE TABLE Articulos (
    IdArticulo INT IDENTITY(1,1) NOT NULL,
    IdCategoria INT NOT NULL,
    NombreArticulo VARCHAR(80) NOT NULL,
    Unidad VARCHAR(10) NOT NULL,
    EsPerecedero BIT NOT NULL CONSTRAINT DF_Articulos_EsPerecedero DEFAULT 0,
    StockMinimo DECIMAL(10,2) NOT NULL CONSTRAINT DF_Articulos_StockMinimo DEFAULT 0,
    CONSTRAINT PK_Articulos PRIMARY KEY (IdArticulo),
    CONSTRAINT UQ_Articulos_NombreArticulo UNIQUE (NombreArticulo),
    CONSTRAINT FK_Articulos_Categorias FOREIGN KEY (IdCategoria) REFERENCES Categorias (IdCategoria),
    CONSTRAINT CK_Articulos_Unidad CHECK (Unidad IN ('kg', 'litro', 'unidad', 'caja', 'sobre')),
    CONSTRAINT CK_Articulos_StockMinimo CHECK (StockMinimo >= 0)
);

CREATE TABLE Donantes (
    IdDonante INT IDENTITY(1,1) NOT NULL,
    NombreDonante VARCHAR(120) NOT NULL,
    TipoDonante VARCHAR(30) NOT NULL,
    Telefono VARCHAR(8) NULL,
    Correo VARCHAR(100) NULL,
    CONSTRAINT PK_Donantes PRIMARY KEY (IdDonante),
    CONSTRAINT UQ_Donantes_NombreDonante UNIQUE (NombreDonante),
    CONSTRAINT CK_Donantes_TipoDonante CHECK (TipoDonante IN ('Persona', 'Empresa', 'Parroquia', 'Fundación', 'Cooperación internacional', 'Entidad pública')),
    CONSTRAINT CK_Donantes_Telefono CHECK (Telefono LIKE '________'),
    CONSTRAINT CK_Donantes_Correo CHECK (Correo LIKE '_%@_%._%')
);

CREATE TABLE Donaciones (
    IdDonacion INT IDENTITY(1,1) NOT NULL,
    IdDonante INT NULL,
    IdSucursal INT NOT NULL,
    IdUsuario INT NOT NULL,
    IdCampana INT NULL,
    FechaDonacion DATETIME NOT NULL CONSTRAINT DF_Donaciones_FechaDonacion DEFAULT SYSDATETIME(),
    MontoDinero DECIMAL(10,2) NOT NULL CONSTRAINT DF_Donaciones_MontoDinero DEFAULT 0,
    Observacion VARCHAR(200) NULL,
    CONSTRAINT PK_Donaciones PRIMARY KEY (IdDonacion),
    CONSTRAINT FK_Donaciones_Donantes FOREIGN KEY (IdDonante) REFERENCES Donantes (IdDonante),
    CONSTRAINT FK_Donaciones_Sucursales FOREIGN KEY (IdSucursal) REFERENCES Sucursales (IdSucursal),
    CONSTRAINT FK_Donaciones_Usuarios FOREIGN KEY (IdUsuario) REFERENCES Usuarios (IdUsuario),
    CONSTRAINT FK_Donaciones_Campanas FOREIGN KEY (IdCampana) REFERENCES Campanas (IdCampana),
    CONSTRAINT CK_Donaciones_MontoDinero CHECK (MontoDinero >= 0)
);

CREATE TABLE Lotes (
    IdLote INT IDENTITY(1,1) NOT NULL,
    IdDonacion INT NOT NULL,
    IdArticulo INT NOT NULL,
    Cantidad DECIMAL(10,2) NOT NULL,
    FechaVencimiento DATE NULL,
    CONSTRAINT PK_Lotes PRIMARY KEY (IdLote),
    CONSTRAINT FK_Lotes_Donaciones FOREIGN KEY (IdDonacion) REFERENCES Donaciones (IdDonacion),
    CONSTRAINT FK_Lotes_Articulos FOREIGN KEY (IdArticulo) REFERENCES Articulos (IdArticulo),
    CONSTRAINT CK_Lotes_Cantidad CHECK (Cantidad > 0)
);

CREATE TABLE Bajas (
    IdBaja INT IDENTITY(1,1) NOT NULL,
    IdLote INT NOT NULL,
    IdSucursal INT NOT NULL,
    IdUsuario INT NOT NULL,
    Cantidad DECIMAL(10,2) NOT NULL,
    Motivo VARCHAR(20) NOT NULL,
    FechaBaja DATETIME NOT NULL CONSTRAINT DF_Bajas_FechaBaja DEFAULT SYSDATETIME(),
    Observacion VARCHAR(200) NULL,
    CONSTRAINT PK_Bajas PRIMARY KEY (IdBaja),
    CONSTRAINT FK_Bajas_Lotes FOREIGN KEY (IdLote) REFERENCES Lotes (IdLote),
    CONSTRAINT FK_Bajas_Sucursales FOREIGN KEY (IdSucursal) REFERENCES Sucursales (IdSucursal),
    CONSTRAINT FK_Bajas_Usuarios FOREIGN KEY (IdUsuario) REFERENCES Usuarios (IdUsuario),
    CONSTRAINT CK_Bajas_Cantidad CHECK (Cantidad > 0),
    CONSTRAINT CK_Bajas_Motivo CHECK (Motivo IN ('Vencido', 'Dañado', 'Perdido'))
);

CREATE TABLE Entregas (
    IdEntrega INT IDENTITY(1,1) NOT NULL,
    IdFamilia INT NULL,
    IdInstitucion INT NULL,
    IdSucursal INT NOT NULL,
    IdUsuario INT NOT NULL,
    IdEmergencia INT NULL,
    FechaEntrega DATETIME NOT NULL CONSTRAINT DF_Entregas_FechaEntrega DEFAULT SYSDATETIME(),
    Observacion VARCHAR(200) NULL,
    CONSTRAINT PK_Entregas PRIMARY KEY (IdEntrega),
    CONSTRAINT FK_Entregas_Familias FOREIGN KEY (IdFamilia) REFERENCES Familias (IdFamilia),
    CONSTRAINT FK_Entregas_Instituciones FOREIGN KEY (IdInstitucion) REFERENCES Instituciones (IdInstitucion),
    CONSTRAINT FK_Entregas_Sucursales FOREIGN KEY (IdSucursal) REFERENCES Sucursales (IdSucursal),
    CONSTRAINT FK_Entregas_Usuarios FOREIGN KEY (IdUsuario) REFERENCES Usuarios (IdUsuario),
    CONSTRAINT FK_Entregas_Emergencias FOREIGN KEY (IdEmergencia) REFERENCES Emergencias (IdEmergencia),
    CONSTRAINT CK_Entregas_Beneficiario CHECK ((IdFamilia IS NOT NULL AND IdInstitucion IS NULL) OR (IdFamilia IS NULL AND IdInstitucion IS NOT NULL))
);

CREATE TABLE DetalleEntrega (
    IdDetalleEntrega INT IDENTITY(1,1) NOT NULL,
    IdEntrega INT NOT NULL,
    IdLote INT NOT NULL,
    Cantidad DECIMAL(10,2) NOT NULL,
    CONSTRAINT PK_DetalleEntrega PRIMARY KEY (IdDetalleEntrega),
    CONSTRAINT UQ_DetalleEntrega_Entrega_Lote UNIQUE (IdEntrega, IdLote),
    CONSTRAINT FK_DetalleEntrega_Entregas FOREIGN KEY (IdEntrega) REFERENCES Entregas (IdEntrega),
    CONSTRAINT FK_DetalleEntrega_Lotes FOREIGN KEY (IdLote) REFERENCES Lotes (IdLote),
    CONSTRAINT CK_DetalleEntrega_Cantidad CHECK (Cantidad > 0)
);

CREATE TABLE Transferencias (
    IdTransferencia INT IDENTITY(1,1) NOT NULL,
    IdSucursalOrigen INT NOT NULL,
    IdSucursalDestino INT NOT NULL,
    Motivo VARCHAR(200) NOT NULL,
    Estado VARCHAR(15) NOT NULL CONSTRAINT DF_Transferencias_Estado DEFAULT 'Solicitada',
    IdUsuarioSolicita INT NOT NULL,
    FechaSolicitud DATETIME NOT NULL CONSTRAINT DF_Transferencias_FechaSolicitud DEFAULT SYSDATETIME(),
    IdUsuarioResponde INT NULL,
    FechaRespuesta DATETIME NULL,
    IdUsuarioRecibe INT NULL,
    FechaRecepcion DATETIME NULL,
    CONSTRAINT PK_Transferencias PRIMARY KEY (IdTransferencia),
    CONSTRAINT FK_Transferencias_SucursalOrigen FOREIGN KEY (IdSucursalOrigen) REFERENCES Sucursales (IdSucursal),
    CONSTRAINT FK_Transferencias_SucursalDestino FOREIGN KEY (IdSucursalDestino) REFERENCES Sucursales (IdSucursal),
    CONSTRAINT FK_Transferencias_UsuarioSolicita FOREIGN KEY (IdUsuarioSolicita) REFERENCES Usuarios (IdUsuario),
    CONSTRAINT FK_Transferencias_UsuarioResponde FOREIGN KEY (IdUsuarioResponde) REFERENCES Usuarios (IdUsuario),
    CONSTRAINT FK_Transferencias_UsuarioRecibe FOREIGN KEY (IdUsuarioRecibe) REFERENCES Usuarios (IdUsuario),
    CONSTRAINT CK_Transferencias_Sucursales CHECK (IdSucursalOrigen <> IdSucursalDestino),
    CONSTRAINT CK_Transferencias_Estado CHECK (Estado IN ('Solicitada', 'Enviada', 'Recibida', 'Rechazada'))
);

CREATE TABLE DetalleTransferencia (
    IdDetalleTransferencia INT IDENTITY(1,1) NOT NULL,
    IdTransferencia INT NOT NULL,
    IdLote INT NOT NULL,
    Cantidad DECIMAL(10,2) NOT NULL,
    CONSTRAINT PK_DetalleTransferencia PRIMARY KEY (IdDetalleTransferencia),
    CONSTRAINT UQ_DetalleTransferencia_Transferencia_Lote UNIQUE (IdTransferencia, IdLote),
    CONSTRAINT FK_DetalleTransferencia_Transferencias FOREIGN KEY (IdTransferencia) REFERENCES Transferencias (IdTransferencia),
    CONSTRAINT FK_DetalleTransferencia_Lotes FOREIGN KEY (IdLote) REFERENCES Lotes (IdLote),
    CONSTRAINT CK_DetalleTransferencia_Cantidad CHECK (Cantidad > 0)
);

CREATE TABLE Historial (
    IdHistorial INT IDENTITY(1,1) NOT NULL,
    IdUsuario INT NOT NULL,
    IdSucursal INT NOT NULL,
    FechaHora DATETIME NOT NULL CONSTRAINT DF_Historial_FechaHora DEFAULT SYSDATETIME(),
    Modulo VARCHAR(20) NOT NULL,
    Accion VARCHAR(30) NOT NULL,
    IdRegistro INT NULL,
    Descripcion VARCHAR(400) NOT NULL,
    CONSTRAINT PK_Historial PRIMARY KEY (IdHistorial),
    CONSTRAINT FK_Historial_Usuarios FOREIGN KEY (IdUsuario) REFERENCES Usuarios (IdUsuario),
    CONSTRAINT FK_Historial_Sucursales FOREIGN KEY (IdSucursal) REFERENCES Sucursales (IdSucursal),
    CONSTRAINT CK_Historial_Modulo CHECK (Modulo IN ('Seguridad', 'Territorio', 'Familias', 'Instituciones', 'Emergencias', 'Donaciones', 'Inventario', 'Entregas', 'Transferencias')),
    CONSTRAINT CK_Historial_Accion CHECK (Accion IN ('Inicio de sesión', 'Registro', 'Ajuste de prioridad', 'Cierre', 'Baja', 'Entrega', 'Solicitud', 'Envío', 'Rechazo', 'Recepción', 'Modificación', 'Eliminación', 'Intento fallido', 'Bloqueo', 'Desbloqueo', 'Cierre de sesión'))
);
GO

CREATE INDEX IX_Sucursales_IdMunicipio ON Sucursales (IdMunicipio);
CREATE INDEX IX_Usuarios_IdRol ON Usuarios (IdRol);
CREATE INDEX IX_Usuarios_IdSucursal ON Usuarios (IdSucursal);
CREATE INDEX IX_ConfiguracionSeguridad_IdUsuarioModifica ON ConfiguracionSeguridad (IdUsuarioModifica);
CREATE INDEX IX_Familias_IdComunidad ON Familias (IdComunidad);
CREATE INDEX IX_Familias_IdUsuarioRegistro ON Familias (IdUsuarioRegistro);
CREATE INDEX IX_Familias_IdNivelAjustado ON Familias (IdNivelAjustado);
CREATE INDEX IX_Integrantes_IdFamilia ON Integrantes (IdFamilia) INCLUDE (FechaNacimiento, EsJefeHogar, TieneEnfermedad, TieneDiscapacidad);
CREATE INDEX IX_Integrantes_FechaNacimiento ON Integrantes (FechaNacimiento) INCLUDE (IdFamilia);
CREATE INDEX IX_Instituciones_IdComunidad ON Instituciones (IdComunidad);
CREATE INDEX IX_Emergencias_IdMunicipio ON Emergencias (IdMunicipio);
CREATE INDEX IX_Campanas_IdSucursal ON Campanas (IdSucursal);
CREATE INDEX IX_Campanas_IdEmergencia ON Campanas (IdEmergencia);
CREATE INDEX IX_Articulos_IdCategoria ON Articulos (IdCategoria);
CREATE INDEX IX_Donaciones_IdDonante_FechaDonacion ON Donaciones (IdDonante, FechaDonacion) INCLUDE (IdSucursal, MontoDinero);
CREATE INDEX IX_Donaciones_IdSucursal ON Donaciones (IdSucursal);
CREATE INDEX IX_Donaciones_IdUsuario ON Donaciones (IdUsuario);
CREATE INDEX IX_Donaciones_IdCampana ON Donaciones (IdCampana);
CREATE INDEX IX_Lotes_IdDonacion ON Lotes (IdDonacion) INCLUDE (Cantidad);
CREATE INDEX IX_Lotes_IdArticulo_FechaVencimiento ON Lotes (IdArticulo, FechaVencimiento);
CREATE INDEX IX_Lotes_FechaVencimiento ON Lotes (FechaVencimiento) INCLUDE (IdArticulo);
CREATE INDEX IX_Bajas_IdLote_IdSucursal ON Bajas (IdLote, IdSucursal) INCLUDE (Cantidad);
CREATE INDEX IX_Bajas_IdSucursal ON Bajas (IdSucursal) INCLUDE (IdLote, Cantidad);
CREATE INDEX IX_Bajas_IdUsuario ON Bajas (IdUsuario);
CREATE INDEX IX_Entregas_IdFamilia_FechaEntrega ON Entregas (IdFamilia, FechaEntrega);
CREATE INDEX IX_Entregas_IdInstitucion ON Entregas (IdInstitucion);
CREATE INDEX IX_Entregas_IdSucursal_FechaEntrega ON Entregas (IdSucursal, FechaEntrega);
CREATE INDEX IX_Entregas_IdUsuario_FechaEntrega ON Entregas (IdUsuario, FechaEntrega);
CREATE INDEX IX_Entregas_IdEmergencia ON Entregas (IdEmergencia);
CREATE INDEX IX_DetalleEntrega_IdLote ON DetalleEntrega (IdLote) INCLUDE (IdEntrega, Cantidad);
CREATE INDEX IX_Transferencias_IdSucursalOrigen_Estado ON Transferencias (IdSucursalOrigen, Estado);
CREATE INDEX IX_Transferencias_IdSucursalDestino_Estado ON Transferencias (IdSucursalDestino, Estado);
CREATE INDEX IX_Transferencias_IdUsuarioSolicita ON Transferencias (IdUsuarioSolicita);
CREATE INDEX IX_Transferencias_IdUsuarioResponde ON Transferencias (IdUsuarioResponde);
CREATE INDEX IX_Transferencias_IdUsuarioRecibe ON Transferencias (IdUsuarioRecibe);
CREATE INDEX IX_DetalleTransferencia_IdLote ON DetalleTransferencia (IdLote) INCLUDE (IdTransferencia, Cantidad);
CREATE INDEX IX_Historial_FechaHora ON Historial (FechaHora);
CREATE INDEX IX_Historial_IdSucursal_FechaHora ON Historial (IdSucursal, FechaHora);
CREATE INDEX IX_Historial_IdUsuario_FechaHora ON Historial (IdUsuario, FechaHora);
GO

/* ================================================================================================
   TRIGGER: TR_Historial_SoloAgregar
   Módulo:     Seguridad
   Qué hace:   Impide modificar o borrar filas del Historial, incluso desde SSMS. El Historial es la
               prueba de lo que pasó, por eso solo se le pueden agregar filas.
   Errores:    50060
   ================================================================================================ */
CREATE TRIGGER TR_Historial_SoloAgregar
ON Historial
INSTEAD OF UPDATE, DELETE
AS
BEGIN
    THROW 50060, 'El historial no se puede modificar ni borrar.', 1;
END;
GO

/* ================================================================================================
   FUNCIÓN: fn_StockLotes
   Módulo:     Inventario
   Qué hace:   Calcula de una sola vez el stock de todos los lotes en todas las sucursales: suma lo
               donado y lo recibido por transferencia y resta lo enviado, lo entregado y lo dado de
               baja. Es la base de todos los cálculos de stock y evita recorrer los movimientos lote
               por lote.
   Parámetros: Ninguno
   Devuelve:   Tabla con IdSucursal, IdLote y Stock
   ================================================================================================ */
CREATE FUNCTION dbo.fn_StockLotes ()
RETURNS TABLE
AS
RETURN
    SELECT m.IdSucursal, m.IdLote, CAST(SUM(m.Cantidad) AS DECIMAL(10,2)) AS 'Stock'
    FROM (SELECT d.IdSucursal, l.IdLote, l.Cantidad
          FROM Lotes l
          INNER JOIN Donaciones d ON d.IdDonacion = l.IdDonacion
          UNION ALL
          SELECT t.IdSucursalDestino, dt.IdLote, dt.Cantidad
          FROM DetalleTransferencia dt
          INNER JOIN Transferencias t ON t.IdTransferencia = dt.IdTransferencia
          WHERE t.Estado = 'Recibida'
          UNION ALL
          SELECT t.IdSucursalOrigen, dt.IdLote, -dt.Cantidad
          FROM DetalleTransferencia dt
          INNER JOIN Transferencias t ON t.IdTransferencia = dt.IdTransferencia
          WHERE t.Estado IN ('Enviada', 'Recibida')
          UNION ALL
          SELECT e.IdSucursal, de.IdLote, -de.Cantidad
          FROM DetalleEntrega de
          INNER JOIN Entregas e ON e.IdEntrega = de.IdEntrega
          UNION ALL
          SELECT b.IdSucursal, b.IdLote, -b.Cantidad
          FROM Bajas b) m
    GROUP BY m.IdSucursal, m.IdLote;
GO

/* ================================================================================================
   FUNCIÓN: fn_StockArticulos
   Módulo:     Inventario
   Qué hace:   Calcula de una sola vez el stock de cada artículo en cada sucursal, separado en
               vigente (sin vencer o no perecedero) y vencido. Usa fn_StockLotes.
   Parámetros: Ninguno
   Devuelve:   Tabla con IdSucursal, IdArticulo, Vigente y Vencido
   ================================================================================================ */
CREATE FUNCTION dbo.fn_StockArticulos ()
RETURNS TABLE
AS
RETURN
    SELECT x.IdSucursal, x.IdArticulo,
           CAST(SUM(x.Vigente) AS DECIMAL(10,2)) AS 'Vigente', CAST(SUM(x.Vencido) AS DECIMAL(10,2)) AS 'Vencido'
    FROM (SELECT s.IdSucursal, l.IdArticulo, s.Stock AS 'Vigente', 0 AS 'Vencido'
          FROM dbo.fn_StockLotes() s
          INNER JOIN Lotes l ON l.IdLote = s.IdLote
          WHERE l.FechaVencimiento IS NULL OR l.FechaVencimiento >= CAST(SYSDATETIME() AS DATE)
          UNION ALL
          SELECT s.IdSucursal, l.IdArticulo, 0, s.Stock
          FROM dbo.fn_StockLotes() s
          INNER JOIN Lotes l ON l.IdLote = s.IdLote
          WHERE l.FechaVencimiento < CAST(SYSDATETIME() AS DATE)) x
    GROUP BY x.IdSucursal, x.IdArticulo;
GO

/* ================================================================================================
   FUNCIÓN: fn_PrioridadFamilias
   Módulo:     Familias
   Qué hace:   Calcula de una sola vez, para todas las familias, el puntaje de vulnerabilidad, el
               nivel de prioridad final (el ajustado por un Supervisor o el calculado) y los días
               sin ayuda. Reemplaza las llamadas fila por fila a fn_PuntajeFamilia y
               fn_NivelFamilia.
   Parámetros: Ninguno
   Devuelve:   Tabla con IdFamilia, IdDepartamento, Puntaje, Id Nivel y Días sin Ayuda
   ================================================================================================ */
CREATE FUNCTION dbo.fn_PrioridadFamilias ()
RETURNS TABLE
AS
RETURN
    SELECT f.IdFamilia, m.IdDepartamento, ISNULL(p.Puntos, 0) AS 'Puntaje',
           ISNULL(f.IdNivelAjustado, np.IdNivel) AS 'Id Nivel',
           DATEDIFF(DAY, u.[Última Entrega], SYSDATETIME()) AS 'Días sin Ayuda'
    FROM Familias f
    INNER JOIN Comunidades c ON c.IdComunidad = f.IdComunidad
    INNER JOIN Municipios m ON m.IdMunicipio = c.IdMunicipio
    LEFT JOIN (SELECT x.IdFamilia, SUM(x.Puntos) AS 'Puntos'
               FROM (SELECT IdFamilia, 2 AS 'Puntos'
                     FROM Integrantes
                     WHERE FechaNacimiento > DATEADD(DAY, -2190, CAST(SYSDATETIME() AS DATE))
                     UNION ALL
                     SELECT IdFamilia, 1
                     FROM Integrantes
                     WHERE FechaNacimiento <= DATEADD(DAY, -2190, CAST(SYSDATETIME() AS DATE))
                       AND FechaNacimiento > DATEADD(DAY, -6570, CAST(SYSDATETIME() AS DATE))
                     UNION ALL
                     SELECT IdFamilia, 2
                     FROM Integrantes
                     WHERE FechaNacimiento <= DATEADD(DAY, -21900, CAST(SYSDATETIME() AS DATE))
                     UNION ALL
                     SELECT IdFamilia, 2
                     FROM Integrantes
                     WHERE TieneEnfermedad = 1
                     UNION ALL
                     SELECT IdFamilia, 2
                     FROM Integrantes
                     WHERE TieneDiscapacidad = 1
                     UNION ALL
                     SELECT fr.IdFamilia, 1
                     FROM Familias fr
                     INNER JOIN Comunidades cr ON cr.IdComunidad = fr.IdComunidad
                     WHERE cr.EsRural = 1) x
               GROUP BY x.IdFamilia) p ON p.IdFamilia = f.IdFamilia
    LEFT JOIN NivelesPrioridad np ON ISNULL(p.Puntos, 0) >= np.PuntajeMinimo AND ISNULL(p.Puntos, 0) <= np.PuntajeMaximo
    LEFT JOIN (SELECT IdFamilia, MAX(FechaEntrega) AS 'Última Entrega'
               FROM Entregas
               WHERE IdFamilia IS NOT NULL
               GROUP BY IdFamilia) u ON u.IdFamilia = f.IdFamilia;
GO

/* ================================================================================================
   FUNCIÓN: fn_Edad
   Módulo:     Familias
   Qué hace:   Calcula la edad en años cumplidos a partir de la fecha de nacimiento.
   Parámetros: @FechaNacimiento DATE
   Devuelve:   INT
   ================================================================================================ */
CREATE FUNCTION dbo.fn_Edad (@FechaNacimiento DATE)
RETURNS INT
AS
BEGIN
    RETURN DATEDIFF(DAY, @FechaNacimiento, SYSDATETIME()) / 365;
END;
GO

/* ================================================================================================
   FUNCIÓN: fn_PuntajeFamilia
   Módulo:     Familias
   Qué hace:   Calcula el puntaje de vulnerabilidad P de una familia: 2 por cada niño de 0 a 5 años,
               1 por cada niño o adolescente de 6 a 17, 2 por cada adulto mayor de 60 o más, 2 por
               cada persona enferma, 2 por cada persona con discapacidad y 1 si vive en zona rural.
               Lo toma de fn_PrioridadFamilias.
   Parámetros: @IdFamilia INT
   Devuelve:   INT
   ================================================================================================ */
CREATE FUNCTION dbo.fn_PuntajeFamilia (@IdFamilia INT)
RETURNS INT
AS
BEGIN
    RETURN ISNULL((SELECT Puntaje FROM dbo.fn_PrioridadFamilias() WHERE IdFamilia = @IdFamilia), 0);
END;
GO

/* ================================================================================================
   FUNCIÓN: fn_NivelPrioridad
   Módulo:     Familias
   Qué hace:   Devuelve el nivel de prioridad (Baja, Media, Alta o Crítica) cuyo rango de puntaje
               contiene al puntaje recibido.
   Parámetros: @Puntaje INT
   Devuelve:   VARCHAR(20)
   ================================================================================================ */
CREATE FUNCTION dbo.fn_NivelPrioridad (@Puntaje INT)
RETURNS VARCHAR(20)
AS
BEGIN
    RETURN (SELECT NombreNivel FROM NivelesPrioridad WHERE @Puntaje >= PuntajeMinimo AND @Puntaje <= PuntajeMaximo);
END;
GO

/* ================================================================================================
   FUNCIÓN: fn_NivelFamilia
   Módulo:     Familias
   Qué hace:   Devuelve el nivel final de una familia: el ajustado por un Supervisor, si existe, o
               si no el calculado con su puntaje. Lo toma de fn_PrioridadFamilias.
   Parámetros: @IdFamilia INT
   Devuelve:   INT
   ================================================================================================ */
CREATE FUNCTION dbo.fn_NivelFamilia (@IdFamilia INT)
RETURNS INT
AS
BEGIN
    RETURN (SELECT [Id Nivel] FROM dbo.fn_PrioridadFamilias() WHERE IdFamilia = @IdFamilia);
END;
GO

/* ================================================================================================
   FUNCIÓN: fn_NombreUsuarioProhibido
   Módulo:     Seguridad
   Qué hace:   Devuelve 1 si el nombre de usuario es de los que prueba cualquier atacante (admin,
               administrador, root, sa, test, invitado, etc.) y 0 si está permitido. La usa la
               restricción CK_Usuarios_NombreUsuarioPermitido.
   Parámetros: @NombreUsuario VARCHAR(30)
   Devuelve:   BIT
   ================================================================================================ */
CREATE FUNCTION dbo.fn_NombreUsuarioProhibido (@NombreUsuario VARCHAR(30))
RETURNS BIT
AS
BEGIN
    IF LOWER(LTRIM(RTRIM(@NombreUsuario))) IN ('admin', 'administrador', 'administrator', 'root', 'sa', 'sysadmin',
        'superusuario', 'superuser', 'usuario', 'user', 'test', 'prueba', 'demo', 'invitado', 'guest', 'soporte', 'sistema')
        RETURN 1;
    RETURN 0;
END;
GO

ALTER TABLE Usuarios ADD CONSTRAINT CK_Usuarios_NombreUsuarioPermitido CHECK (dbo.fn_NombreUsuarioProhibido(NombreUsuario) = 0);
GO

/* ================================================================================================
   FUNCIÓN: fn_NivelUsuario
   Módulo:     Seguridad
   Qué hace:   Devuelve el nivel jerárquico del usuario activo (1 Administrador, 2 Supervisor, 3
               Empleado) o NULL si no existe o está dado de baja. Los procedimientos la usan para
               revisar permisos.
   Parámetros: @IdUsuario INT
   Devuelve:   INT
   ================================================================================================ */
CREATE FUNCTION dbo.fn_NivelUsuario (@IdUsuario INT)
RETURNS INT
AS
BEGIN
    RETURN (SELECT r.NivelJerarquico FROM Usuarios u INNER JOIN Roles r ON r.IdRol = u.IdRol
            WHERE u.IdUsuario = @IdUsuario AND u.Activo = 1);
END;
GO

/* ================================================================================================
   FUNCIÓN: fn_DepartamentoSucursal
   Módulo:     Territorio
   Qué hace:   Devuelve el departamento al que pertenece una sucursal, pasando por su municipio.
   Parámetros: @IdSucursal INT
   Devuelve:   INT
   ================================================================================================ */
CREATE FUNCTION dbo.fn_DepartamentoSucursal (@IdSucursal INT)
RETURNS INT
AS
BEGIN
    RETURN (SELECT m.IdDepartamento FROM Sucursales s INNER JOIN Municipios m ON m.IdMunicipio = s.IdMunicipio
            WHERE s.IdSucursal = @IdSucursal);
END;
GO

/* ================================================================================================
   FUNCIÓN: fn_DepartamentoComunidad
   Módulo:     Territorio
   Qué hace:   Devuelve el departamento al que pertenece una comunidad, pasando por su municipio.
   Parámetros: @IdComunidad INT
   Devuelve:   INT
   ================================================================================================ */
CREATE FUNCTION dbo.fn_DepartamentoComunidad (@IdComunidad INT)
RETURNS INT
AS
BEGIN
    RETURN (SELECT m.IdDepartamento FROM Comunidades c INNER JOIN Municipios m ON m.IdMunicipio = c.IdMunicipio
            WHERE c.IdComunidad = @IdComunidad);
END;
GO

/* ================================================================================================
   FUNCIÓN: fn_DiasParaVencer
   Módulo:     Inventario
   Qué hace:   Devuelve los días que faltan para que venza un lote (negativo si ya venció; NULL si
               no es perecedero).
   Parámetros: @IdLote INT
   Devuelve:   INT
   ================================================================================================ */
CREATE FUNCTION dbo.fn_DiasParaVencer (@IdLote INT)
RETURNS INT
AS
BEGIN
    RETURN DATEDIFF(DAY, SYSDATETIME(), (SELECT FechaVencimiento FROM Lotes WHERE IdLote = @IdLote));
END;
GO

/* ================================================================================================
   FUNCIÓN: fn_StockLote
   Módulo:     Inventario
   Qué hace:   Calcula el stock de un lote en una sucursal con sus movimientos: lo donado más lo
               recibido por transferencia, menos lo enviado, lo entregado y lo dado de baja. Lo toma
               de fn_StockLotes.
   Parámetros: @IdSucursal INT, @IdLote INT
   Devuelve:   DECIMAL(10,2)
   ================================================================================================ */
CREATE FUNCTION dbo.fn_StockLote (@IdSucursal INT, @IdLote INT)
RETURNS DECIMAL(10,2)
AS
BEGIN
    RETURN ISNULL((SELECT Stock FROM dbo.fn_StockLotes() WHERE IdSucursal = @IdSucursal AND IdLote = @IdLote), 0);
END;
GO

/* ================================================================================================
   FUNCIÓN: fn_StockVigente
   Módulo:     Inventario
   Qué hace:   Devuelve el stock no vencido de un artículo en una sucursal. Lo toma de
               fn_StockArticulos.
   Parámetros: @IdSucursal INT, @IdArticulo INT
   Devuelve:   DECIMAL(10,2)
   ================================================================================================ */
CREATE FUNCTION dbo.fn_StockVigente (@IdSucursal INT, @IdArticulo INT)
RETURNS DECIMAL(10,2)
AS
BEGIN
    RETURN ISNULL((SELECT Vigente FROM dbo.fn_StockArticulos() WHERE IdSucursal = @IdSucursal AND IdArticulo = @IdArticulo), 0);
END;
GO

/* ================================================================================================
   FUNCIÓN: fn_StockVencido
   Módulo:     Inventario
   Qué hace:   Devuelve el stock ya vencido de un artículo en una sucursal (lo que hay que dar de
               baja). Lo toma de fn_StockArticulos.
   Parámetros: @IdSucursal INT, @IdArticulo INT
   Devuelve:   DECIMAL(10,2)
   ================================================================================================ */
CREATE FUNCTION dbo.fn_StockVencido (@IdSucursal INT, @IdArticulo INT)
RETURNS DECIMAL(10,2)
AS
BEGIN
    RETURN ISNULL((SELECT Vencido FROM dbo.fn_StockArticulos() WHERE IdSucursal = @IdSucursal AND IdArticulo = @IdArticulo), 0);
END;
GO

/* ================================================================================================
   FUNCIÓN: fn_DiasDesdeUltimaEntrega
   Módulo:     Entregas
   Qué hace:   Devuelve los días transcurridos desde la última entrega que recibió una familia (NULL
               si nunca recibió). Sirve para la regla de 7 días.
   Parámetros: @IdFamilia INT
   Devuelve:   INT
   ================================================================================================ */
CREATE FUNCTION dbo.fn_DiasDesdeUltimaEntrega (@IdFamilia INT)
RETURNS INT
AS
BEGIN
    RETURN DATEDIFF(DAY, (SELECT MAX(FechaEntrega) FROM Entregas WHERE IdFamilia = @IdFamilia), SYSDATETIME());
END;
GO

/* ================================================================================================
   FUNCIÓN: fn_DireccionCompleta
   Módulo:     Territorio
   Qué hace:   Arma la dirección en una sola línea a partir de la zona, la calle, el número, el tipo
               de inmueble, el edificio, el piso y el departamento.
   Parámetros: @Zona VARCHAR(60), @Calle VARCHAR(80), @NumeroPuerta VARCHAR(10), @TipoInmueble
               VARCHAR(15), @NombreEdificio VARCHAR(60), @Piso VARCHAR(10), @NumeroDepartamento
               VARCHAR(10)
   Devuelve:   VARCHAR(300)
   ================================================================================================ */
CREATE FUNCTION dbo.fn_DireccionCompleta (
    @Zona VARCHAR(60), @Calle VARCHAR(80), @NumeroPuerta VARCHAR(10), @TipoInmueble VARCHAR(15),
    @NombreEdificio VARCHAR(60), @Piso VARCHAR(10), @NumeroDepartamento VARCHAR(10))
RETURNS VARCHAR(300)
AS
BEGIN
    RETURN 'Zona ' + @Zona + ', ' + @Calle + ' N.º ' + @NumeroPuerta
         + ' (' + @TipoInmueble + ISNULL(': ' + @NombreEdificio, '')
         + ISNULL(', piso ' + @Piso, '') + ISNULL(', dpto. ' + @NumeroDepartamento, '') + ')';
END;
GO

/* ================================================================================================
   FUNCIÓN: fn_DireccionFamilia
   Módulo:     Familias
   Qué hace:   Devuelve la dirección completa de una familia en una sola línea.
   Parámetros: @IdFamilia INT
   Devuelve:   VARCHAR(300)
   ================================================================================================ */
CREATE FUNCTION dbo.fn_DireccionFamilia (@IdFamilia INT)
RETURNS VARCHAR(300)
AS
BEGIN
    RETURN (SELECT dbo.fn_DireccionCompleta(Zona, Calle, NumeroPuerta, TipoInmueble, NombreEdificio, Piso, NumeroDepartamento)
            FROM Familias WHERE IdFamilia = @IdFamilia);
END;
GO

/* ================================================================================================
   FUNCIÓN: fn_DireccionSucursal
   Módulo:     Territorio
   Qué hace:   Devuelve la dirección completa de una sucursal en una sola línea.
   Parámetros: @IdSucursal INT
   Devuelve:   VARCHAR(300)
   ================================================================================================ */
CREATE FUNCTION dbo.fn_DireccionSucursal (@IdSucursal INT)
RETURNS VARCHAR(300)
AS
BEGIN
    RETURN (SELECT dbo.fn_DireccionCompleta(Zona, Calle, NumeroPuerta, TipoInmueble, NombreEdificio, Piso, NumeroDepartamento)
            FROM Sucursales WHERE IdSucursal = @IdSucursal);
END;
GO

/* ================================================================================================
   FUNCIÓN: fn_DireccionInstitucion
   Módulo:     Instituciones
   Qué hace:   Devuelve la dirección completa de una institución en una sola línea.
   Parámetros: @IdInstitucion INT
   Devuelve:   VARCHAR(300)
   ================================================================================================ */
CREATE FUNCTION dbo.fn_DireccionInstitucion (@IdInstitucion INT)
RETURNS VARCHAR(300)
AS
BEGIN
    RETURN (SELECT dbo.fn_DireccionCompleta(Zona, Calle, NumeroPuerta, TipoInmueble, NombreEdificio, Piso, NumeroDepartamento)
            FROM Instituciones WHERE IdInstitucion = @IdInstitucion);
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ValidarDireccion
   Módulo:     Territorio
   Qué hace:   Revisa la dirección de una sucursal o institución antes de guardarla (tipo de
               inmueble, edificio y piso) y detiene la operación con un mensaje claro si falta algo.
   Parámetros: @Zona VARCHAR(60), @Calle VARCHAR(80), @NumeroPuerta VARCHAR(10), @TipoInmueble
               VARCHAR(15), @NombreEdificio VARCHAR(60), @Piso VARCHAR(10), @NumeroDepartamento
               VARCHAR(10)
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Cualquier usuario con sesión
   Errores:    50043 a 50048
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ValidarDireccion
    @Zona VARCHAR(60),
    @Calle VARCHAR(80),
    @NumeroPuerta VARCHAR(10),
    @TipoInmueble VARCHAR(15),
    @NombreEdificio VARCHAR(60),
    @Piso VARCHAR(10),
    @NumeroDepartamento VARCHAR(10)
AS
BEGIN
    IF ISNULL(LEN(@Zona), 0) = 0 OR ISNULL(LEN(@Calle), 0) = 0
        THROW 50043, 'Debe indicar la zona y la calle de la dirección.', 1;

    IF ISNULL(LEN(@NumeroPuerta), 0) = 0
        THROW 50044, 'Debe indicar el número de puerta. Si no tiene, escriba S/N.', 1;

    IF @TipoInmueble IS NULL OR @TipoInmueble NOT IN ('Casa', 'Edificio', 'Condominio', 'Local', 'Lote')
        THROW 50045, 'El tipo de inmueble debe ser Casa, Edificio, Condominio, Local o Lote.', 1;

    IF @TipoInmueble IN ('Edificio', 'Condominio') AND ISNULL(LEN(@NombreEdificio), 0) = 0
        THROW 50046, 'Para un edificio o condominio debe indicar su nombre.', 1;

    IF @TipoInmueble = 'Edificio' AND ISNULL(LEN(@Piso), 0) = 0
        THROW 50047, 'Para un edificio debe indicar el piso.', 1;

    IF @TipoInmueble NOT IN ('Edificio', 'Condominio')
       AND (@NombreEdificio IS NOT NULL OR @Piso IS NOT NULL OR @NumeroDepartamento IS NOT NULL)
        THROW 50048, 'El nombre del edificio, el piso y el departamento solo se llenan si el inmueble es Edificio o Condominio.', 1;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ValidarDireccionFamilia
   Módulo:     Familias
   Qué hace:   Revisa la dirección de una familia: solo Casa o Departamento; una Casa pide número y
               no admite datos de edificio, y un Departamento pide edificio, piso y número de
               departamento.
   Parámetros: @Zona VARCHAR(60), @Calle VARCHAR(80), @NumeroPuerta VARCHAR(10), @TipoInmueble
               VARCHAR(15), @NombreEdificio VARCHAR(60), @Piso VARCHAR(10), @NumeroDepartamento
               VARCHAR(10)
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Cualquier usuario con sesión
   Errores:    50043, 50049 a 50055
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ValidarDireccionFamilia
    @Zona VARCHAR(60),
    @Calle VARCHAR(80),
    @NumeroPuerta VARCHAR(10),
    @TipoInmueble VARCHAR(15),
    @NombreEdificio VARCHAR(60),
    @Piso VARCHAR(10),
    @NumeroDepartamento VARCHAR(10)
AS
BEGIN
    IF ISNULL(LEN(@Zona), 0) = 0 OR ISNULL(LEN(@Calle), 0) = 0
        THROW 50043, 'Debe indicar la zona y la calle de la dirección.', 1;

    IF @TipoInmueble IS NULL OR @TipoInmueble NOT IN ('Casa', 'Departamento')
        THROW 50049, 'Indique si la familia vive en Casa o en Departamento.', 1;

    IF @TipoInmueble = 'Casa' AND ISNULL(LEN(@NumeroPuerta), 0) = 0
        THROW 50050, 'Debe indicar el número de la casa. Si no tiene, escriba S/N.', 1;

    IF @TipoInmueble = 'Casa'
       AND (@NombreEdificio IS NOT NULL OR @Piso IS NOT NULL OR @NumeroDepartamento IS NOT NULL)
        THROW 50051, 'Si la familia vive en Casa no se llenan el edificio, el piso ni el número de departamento.', 1;

    IF @TipoInmueble = 'Departamento' AND ISNULL(LEN(@NumeroPuerta), 0) = 0
        THROW 50052, 'Debe indicar el número de puerta del edificio sobre la calle. Si no tiene, escriba S/N.', 1;

    IF @TipoInmueble = 'Departamento' AND ISNULL(LEN(@NombreEdificio), 0) = 0
        THROW 50053, 'Si la familia vive en Departamento debe indicar el nombre del edificio.', 1;

    IF @TipoInmueble = 'Departamento' AND ISNULL(LEN(@Piso), 0) = 0
        THROW 50054, 'Si la familia vive en Departamento debe indicar el piso.', 1;

    IF @TipoInmueble = 'Departamento' AND ISNULL(LEN(@NumeroDepartamento), 0) = 0
        THROW 50055, 'Si la familia vive en Departamento debe indicar el número de departamento.', 1;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ObtenerSal
   Módulo:     Seguridad
   Qué hace:   Paso 1 del inicio de sesión: devuelve la sal y las repeticiones del usuario para que
               el programa calcule el hash PBKDF2 de la contraseña. Si el usuario no existe devuelve
               una sal inventada (siempre la misma para ese nombre), así no se puede saber qué
               usuarios existen.
   Parámetros: @NombreUsuario VARCHAR(30)
   Devuelve:   Sal, Iteraciones
   Permiso:    Cualquiera (es el inicio de sesión)
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ObtenerSal
    @NombreUsuario VARCHAR(30)
AS
BEGIN
    IF EXISTS (SELECT 1 FROM Usuarios WHERE NombreUsuario = @NombreUsuario)
        SELECT ContrasenaSal AS 'Sal', Iteraciones AS 'Iteraciones'
        FROM Usuarios
        WHERE NombreUsuario = @NombreUsuario;
    ELSE
        SELECT CAST(SUBSTRING(HASHBYTES('SHA2_256', ClaveSalFalsa + CAST(LOWER(ISNULL(@NombreUsuario, '')) AS VARBINARY(30))), 1, 16) AS VARBINARY(16)) AS 'Sal',
               IteracionesPorDefecto AS 'Iteraciones'
        FROM ConfiguracionSeguridad;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_IniciarSesion
   Módulo:     Seguridad
   Qué hace:   Paso 2 del inicio de sesión: recibe el hash calculado por el programa (nunca la
               contraseña). Si es correcto devuelve los datos de la sesión; si no, suma un intento
               fallido y al llegar al máximo bloquea la cuenta. Una cuenta bloqueada o inexistente
               no devuelve filas.
   Parámetros: @NombreUsuario VARCHAR(30), @ContrasenaHash VARBINARY(32)
   Devuelve:   Id Usuario, Usuario, Nombre Completo, Rol, Nivel, Id Sucursal, Sucursal y 4 columnas
               más
   Permiso:    Cualquiera (es el inicio de sesión)
   Errores:    Ninguno propio
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_IniciarSesion
    @NombreUsuario VARCHAR(30),
    @ContrasenaHash VARBINARY(32)
AS
BEGIN
    DECLARE @IdUsuario INT;
    DECLARE @IdSucursal INT;
    DECLARE @BloqueadoHasta DATETIME;
    DECLARE @HashGuardado VARBINARY(32);
    DECLARE @MaximoIntentos INT = (SELECT MaximoIntentos FROM ConfiguracionSeguridad);
    DECLARE @MinutosBloqueo INT = (SELECT MinutosBloqueo FROM ConfiguracionSeguridad);

    SELECT @IdUsuario = IdUsuario, @IdSucursal = IdSucursal, @BloqueadoHasta = BloqueadoHasta, @HashGuardado = ContrasenaHash
    FROM Usuarios
    WHERE NombreUsuario = @NombreUsuario AND Activo = 1;

    IF @IdUsuario IS NULL
        RETURN;

    IF @BloqueadoHasta IS NOT NULL AND @BloqueadoHasta > SYSDATETIME()
    BEGIN
        INSERT INTO Historial (IdUsuario, IdSucursal, Modulo, Accion, IdRegistro, Descripcion)
        VALUES (@IdUsuario, @IdSucursal, 'Seguridad', 'Intento fallido', @IdUsuario, 'Intento de ingreso mientras la cuenta estaba bloqueada');
        RETURN;
    END;

    IF @ContrasenaHash IS NULL OR DATALENGTH(@ContrasenaHash) <> 32 OR HASHBYTES('SHA2_256', @ContrasenaHash) <> @HashGuardado
    BEGIN
        UPDATE Usuarios SET IntentosFallidos = IntentosFallidos + 1 WHERE IdUsuario = @IdUsuario;

        INSERT INTO Historial (IdUsuario, IdSucursal, Modulo, Accion, IdRegistro, Descripcion)
        VALUES (@IdUsuario, @IdSucursal, 'Seguridad', 'Intento fallido', @IdUsuario, 'Contraseña incorrecta al iniciar sesión');

        IF (SELECT IntentosFallidos FROM Usuarios WHERE IdUsuario = @IdUsuario) >= @MaximoIntentos
        BEGIN
            UPDATE Usuarios
            SET BloqueadoHasta = DATEADD(MINUTE, @MinutosBloqueo, SYSDATETIME()), IntentosFallidos = 0
            WHERE IdUsuario = @IdUsuario;

            INSERT INTO Historial (IdUsuario, IdSucursal, Modulo, Accion, IdRegistro, Descripcion)
            VALUES (@IdUsuario, @IdSucursal, 'Seguridad', 'Bloqueo', @IdUsuario,
                    'Cuenta bloqueada ' + CAST(@MinutosBloqueo AS VARCHAR(5)) + ' minutos por ' + CAST(@MaximoIntentos AS VARCHAR(5)) + ' intentos fallidos');
        END;
        RETURN;
    END;

    UPDATE Usuarios
    SET IntentosFallidos = 0, BloqueadoHasta = NULL, UltimoIngreso = SYSDATETIME()
    WHERE IdUsuario = @IdUsuario;

    SELECT u.IdUsuario AS 'Id Usuario', u.NombreUsuario AS 'Usuario', u.Nombres + ' ' + u.Apellidos AS 'Nombre Completo',
           r.NombreRol AS 'Rol', r.NivelJerarquico AS 'Nivel', s.IdSucursal AS 'Id Sucursal', s.NombreSucursal AS 'Sucursal',
           d.IdDepartamento AS 'Id Departamento', d.NombreDepartamento AS 'Departamento',
           u.DebeCambiarContrasena AS 'Debe Cambiar Contraseña', c.MinutosInactividad AS 'Minutos de Inactividad'
    FROM Usuarios u
    INNER JOIN Roles r ON r.IdRol = u.IdRol
    INNER JOIN Sucursales s ON s.IdSucursal = u.IdSucursal
    INNER JOIN Municipios m ON m.IdMunicipio = s.IdMunicipio
    INNER JOIN Departamentos d ON d.IdDepartamento = m.IdDepartamento
    CROSS JOIN ConfiguracionSeguridad c
    WHERE u.IdUsuario = @IdUsuario
      AND s.Activo = 1;

    INSERT INTO Historial (IdUsuario, IdSucursal, Modulo, Accion, IdRegistro, Descripcion)
    SELECT u.IdUsuario, u.IdSucursal, 'Seguridad', 'Inicio de sesión', NULL, 'Ingresó al sistema'
    FROM Usuarios u
    INNER JOIN Sucursales s ON s.IdSucursal = u.IdSucursal
    WHERE u.IdUsuario = @IdUsuario
      AND s.Activo = 1;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_CerrarSesion
   Módulo:     Seguridad
   Qué hace:   Anota en el Historial que el usuario salió, a mano o porque la sesión se cerró por
               inactividad.
   Parámetros: @IdUsuario INT, @Motivo VARCHAR(100)
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_CerrarSesion
    @IdUsuario INT,
    @Motivo VARCHAR(100)
AS
BEGIN
    INSERT INTO Historial (IdUsuario, IdSucursal, Modulo, Accion, IdRegistro, Descripcion)
    SELECT IdUsuario, IdSucursal, 'Seguridad', 'Cierre de sesión', NULL, ISNULL(@Motivo, 'Salió del sistema')
    FROM Usuarios
    WHERE IdUsuario = @IdUsuario;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_RegistrarUsuario
   Módulo:     Seguridad
   Qué hace:   Crea un usuario con la sal y el hash que calculó el programa; la contraseña escrita
               nunca llega a la base. El usuario nuevo deberá cambiar su contraseña temporal al
               ingresar.
   Parámetros: @IdUsuarioAdmin INT, @IdRol INT, @IdSucursal INT, @NombreUsuario VARCHAR(30),
               @Nombres VARCHAR(60), @Apellidos VARCHAR(80), @ContrasenaSal VARBINARY(16),
               @ContrasenaHash VARBINARY(32), @Iteraciones INT
   Devuelve:   Id Usuario
   Permiso:    Solo el Administrador
   Errores:    50001, 50021, 50056
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_RegistrarUsuario
    @IdUsuarioAdmin INT,
    @IdRol INT,
    @IdSucursal INT,
    @NombreUsuario VARCHAR(30),
    @Nombres VARCHAR(60),
    @Apellidos VARCHAR(80),
    @ContrasenaSal VARBINARY(16),
    @ContrasenaHash VARBINARY(32),
    @Iteraciones INT
AS
BEGIN
    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuarioAdmin), 99) <> 1
        THROW 50021, 'Solo el Administrador puede realizar esta acción.', 1;

    IF dbo.fn_NombreUsuarioProhibido(@NombreUsuario) = 1
        THROW 50056, 'Ese nombre de usuario no está permitido porque es muy fácil de adivinar (por ejemplo admin o root).', 1;

    IF DATALENGTH(@ContrasenaSal) <> 16 OR DATALENGTH(@ContrasenaHash) <> 32 OR ISNULL(@Iteraciones, 0) < 100000
        THROW 50001, 'La contraseña no llegó en el formato seguro que exige el sistema.', 1;

    INSERT INTO Usuarios (IdRol, IdSucursal, NombreUsuario, Nombres, Apellidos, ContrasenaHash, ContrasenaSal, Iteraciones, DebeCambiarContrasena)
    VALUES (@IdRol, @IdSucursal, @NombreUsuario, @Nombres, @Apellidos, HASHBYTES('SHA2_256', @ContrasenaHash), @ContrasenaSal, @Iteraciones, 1);

    SELECT SCOPE_IDENTITY() AS 'Id Usuario';

    INSERT INTO Historial (IdUsuario, IdSucursal, Modulo, Accion, IdRegistro, Descripcion)
    SELECT IdUsuario, IdSucursal, 'Seguridad', 'Registro', SCOPE_IDENTITY(), 'Nuevo usuario: ' + @NombreUsuario
    FROM Usuarios
    WHERE IdUsuario = @IdUsuarioAdmin;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_RegistrarMunicipio
   Módulo:     Territorio
   Qué hace:   Agrega un municipio a la tabla Municipios y devuelve su Id.
   Parámetros: @IdDepartamento INT, @NombreMunicipio VARCHAR(60), @IdUsuario INT
   Devuelve:   Id Municipio
   Permiso:    Solo el Administrador
   Errores:    50021
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_RegistrarMunicipio
    @IdDepartamento INT,
    @NombreMunicipio VARCHAR(60),
    @IdUsuario INT
AS
BEGIN
    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) <> 1
        THROW 50021, 'Solo el Administrador puede realizar esta acción.', 1;

    INSERT INTO Municipios (IdDepartamento, NombreMunicipio)
    VALUES (@IdDepartamento, @NombreMunicipio);

    SELECT SCOPE_IDENTITY() AS 'Id Municipio';

    INSERT INTO Historial (IdUsuario, IdSucursal, Modulo, Accion, IdRegistro, Descripcion)
    SELECT IdUsuario, IdSucursal, 'Territorio', 'Registro', SCOPE_IDENTITY(), 'Nuevo municipio: ' + @NombreMunicipio
    FROM Usuarios
    WHERE IdUsuario = @IdUsuario;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_RegistrarComunidad
   Módulo:     Territorio
   Qué hace:   Agrega una comunidad a la tabla Comunidades y devuelve su Id.
   Parámetros: @IdMunicipio INT, @NombreComunidad VARCHAR(80), @EsRural BIT, @IdUsuario INT
   Devuelve:   Id Comunidad
   Permiso:    Solo el Administrador
   Errores:    50021
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_RegistrarComunidad
    @IdMunicipio INT,
    @NombreComunidad VARCHAR(80),
    @EsRural BIT,
    @IdUsuario INT
AS
BEGIN
    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) <> 1
        THROW 50021, 'Solo el Administrador puede realizar esta acción.', 1;

    INSERT INTO Comunidades (IdMunicipio, NombreComunidad, EsRural)
    VALUES (@IdMunicipio, @NombreComunidad, @EsRural);

    SELECT SCOPE_IDENTITY() AS 'Id Comunidad';

    INSERT INTO Historial (IdUsuario, IdSucursal, Modulo, Accion, IdRegistro, Descripcion)
    SELECT IdUsuario, IdSucursal, 'Territorio', 'Registro', SCOPE_IDENTITY(), 'Nueva comunidad: ' + @NombreComunidad
    FROM Usuarios
    WHERE IdUsuario = @IdUsuario;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_RegistrarSucursal
   Módulo:     Territorio
   Qué hace:   Agrega una sucursal a la tabla Sucursales y devuelve su Id. Antes revisa la dirección
               con sp_ValidarDireccion.
   Parámetros: @IdMunicipio INT, @NombreSucursal VARCHAR(80), @Zona VARCHAR(60), @Calle VARCHAR(80),
               @NumeroPuerta VARCHAR(10), @TipoInmueble VARCHAR(15), @NombreEdificio VARCHAR(60),
               @Piso VARCHAR(10), @NumeroDepartamento VARCHAR(10), @ReferenciaDireccion
               VARCHAR(150), @Telefono VARCHAR(8), @IdUsuario INT
   Devuelve:   Id Sucursal
   Permiso:    Solo el Administrador
   Errores:    50021
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_RegistrarSucursal
    @IdMunicipio INT,
    @NombreSucursal VARCHAR(80),
    @Zona VARCHAR(60),
    @Calle VARCHAR(80),
    @NumeroPuerta VARCHAR(10),
    @TipoInmueble VARCHAR(15),
    @NombreEdificio VARCHAR(60),
    @Piso VARCHAR(10),
    @NumeroDepartamento VARCHAR(10),
    @ReferenciaDireccion VARCHAR(150),
    @Telefono VARCHAR(8),
    @IdUsuario INT
AS
BEGIN
    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) <> 1
        THROW 50021, 'Solo el Administrador puede realizar esta acción.', 1;

    EXEC sp_ValidarDireccion @Zona, @Calle, @NumeroPuerta, @TipoInmueble, @NombreEdificio, @Piso, @NumeroDepartamento;

    INSERT INTO Sucursales (IdMunicipio, NombreSucursal, Zona, Calle, NumeroPuerta, TipoInmueble, NombreEdificio, Piso, NumeroDepartamento, ReferenciaDireccion, Telefono)
    VALUES (@IdMunicipio, @NombreSucursal, @Zona, @Calle, @NumeroPuerta, @TipoInmueble, @NombreEdificio, @Piso, @NumeroDepartamento, @ReferenciaDireccion, @Telefono);

    SELECT SCOPE_IDENTITY() AS 'Id Sucursal';

    INSERT INTO Historial (IdUsuario, IdSucursal, Modulo, Accion, IdRegistro, Descripcion)
    SELECT IdUsuario, IdSucursal, 'Territorio', 'Registro', SCOPE_IDENTITY(), 'Nueva sucursal: ' + @NombreSucursal
    FROM Usuarios
    WHERE IdUsuario = @IdUsuario;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_RegistrarFamilia
   Módulo:     Familias
   Qué hace:   Agrega una familia a la tabla Familias y devuelve su Id. Antes revisa la dirección
               con sp_ValidarDireccionFamilia.
   Parámetros: @IdComunidad INT, @Zona VARCHAR(60), @Calle VARCHAR(80), @NumeroPuerta VARCHAR(10),
               @TipoInmueble VARCHAR(15), @NombreEdificio VARCHAR(60), @Piso VARCHAR(10),
               @NumeroDepartamento VARCHAR(10), @ReferenciaDireccion VARCHAR(150), @Telefono
               VARCHAR(8), @IdUsuarioRegistro INT
   Devuelve:   Id Familia
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_RegistrarFamilia
    @IdComunidad INT,
    @Zona VARCHAR(60),
    @Calle VARCHAR(80),
    @NumeroPuerta VARCHAR(10),
    @TipoInmueble VARCHAR(15),
    @NombreEdificio VARCHAR(60),
    @Piso VARCHAR(10),
    @NumeroDepartamento VARCHAR(10),
    @ReferenciaDireccion VARCHAR(150),
    @Telefono VARCHAR(8),
    @IdUsuarioRegistro INT
AS
BEGIN
    EXEC sp_ValidarDireccionFamilia @Zona, @Calle, @NumeroPuerta, @TipoInmueble, @NombreEdificio, @Piso, @NumeroDepartamento;

    INSERT INTO Familias (IdComunidad, Zona, Calle, NumeroPuerta, TipoInmueble, NombreEdificio, Piso, NumeroDepartamento, ReferenciaDireccion, Telefono, IdUsuarioRegistro)
    VALUES (@IdComunidad, @Zona, @Calle, @NumeroPuerta, @TipoInmueble, @NombreEdificio, @Piso, @NumeroDepartamento, @ReferenciaDireccion, @Telefono, @IdUsuarioRegistro);

    SELECT SCOPE_IDENTITY() AS 'Id Familia';

    INSERT INTO Historial (IdUsuario, IdSucursal, Modulo, Accion, IdRegistro, Descripcion)
    SELECT IdUsuario, IdSucursal, 'Familias', 'Registro', SCOPE_IDENTITY(), 'Nueva familia registrada'
    FROM Usuarios
    WHERE IdUsuario = @IdUsuarioRegistro;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_RegistrarIntegrante
   Módulo:     Familias
   Qué hace:   Agrega un integrante de una familia a la tabla Integrantes y devuelve su Id.
   Parámetros: @IdFamilia INT, @Nombres VARCHAR(60), @Apellidos VARCHAR(80), @Documento VARCHAR(20),
               @FechaNacimiento DATE, @Sexo CHAR(1), @EsJefeHogar BIT, @TieneEnfermedad BIT,
               @TieneDiscapacidad BIT, @IdUsuario INT
   Devuelve:   Id Integrante
   Permiso:    Cualquier usuario con sesión
   Errores:    50002
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_RegistrarIntegrante
    @IdFamilia INT,
    @Nombres VARCHAR(60),
    @Apellidos VARCHAR(80),
    @Documento VARCHAR(20),
    @FechaNacimiento DATE,
    @Sexo CHAR(1),
    @EsJefeHogar BIT,
    @TieneEnfermedad BIT,
    @TieneDiscapacidad BIT,
    @IdUsuario INT
AS
BEGIN
    IF @EsJefeHogar = 1 AND (SELECT COUNT(*) FROM Integrantes WHERE IdFamilia = @IdFamilia AND EsJefeHogar = 1) > 0
        THROW 50002, 'Esta familia ya tiene un jefe de hogar registrado.', 1;

    INSERT INTO Integrantes (IdFamilia, Nombres, Apellidos, Documento, FechaNacimiento, Sexo, EsJefeHogar, TieneEnfermedad, TieneDiscapacidad)
    VALUES (@IdFamilia, @Nombres, @Apellidos, @Documento, @FechaNacimiento, @Sexo, @EsJefeHogar, @TieneEnfermedad, @TieneDiscapacidad);

    SELECT SCOPE_IDENTITY() AS 'Id Integrante';

    INSERT INTO Historial (IdUsuario, IdSucursal, Modulo, Accion, IdRegistro, Descripcion)
    SELECT IdUsuario, IdSucursal, 'Familias', 'Registro', @IdFamilia, 'Se agregó un integrante a la familia'
    FROM Usuarios
    WHERE IdUsuario = @IdUsuario;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_RegistrarInstitucion
   Módulo:     Instituciones
   Qué hace:   Agrega una institución a la tabla Instituciones y devuelve su Id. Antes revisa la
               dirección con sp_ValidarDireccion.
   Parámetros: @IdComunidad INT, @NombreInstitucion VARCHAR(100), @TipoInstitucion VARCHAR(40),
               @PersonasAtendidas INT, @Zona VARCHAR(60), @Calle VARCHAR(80), @NumeroPuerta
               VARCHAR(10), @TipoInmueble VARCHAR(15), @NombreEdificio VARCHAR(60), @Piso
               VARCHAR(10), @NumeroDepartamento VARCHAR(10), @ReferenciaDireccion VARCHAR(150),
               @Telefono VARCHAR(8), @IdUsuario INT
   Devuelve:   Id Institución
   Permiso:    Supervisor o Administrador
   Errores:    50022
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_RegistrarInstitucion
    @IdComunidad INT,
    @NombreInstitucion VARCHAR(100),
    @TipoInstitucion VARCHAR(40),
    @PersonasAtendidas INT,
    @Zona VARCHAR(60),
    @Calle VARCHAR(80),
    @NumeroPuerta VARCHAR(10),
    @TipoInmueble VARCHAR(15),
    @NombreEdificio VARCHAR(60),
    @Piso VARCHAR(10),
    @NumeroDepartamento VARCHAR(10),
    @ReferenciaDireccion VARCHAR(150),
    @Telefono VARCHAR(8),
    @IdUsuario INT
AS
BEGIN
    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) > 2
        THROW 50022, 'Esta acción solo la puede realizar un Supervisor o el Administrador.', 1;

    EXEC sp_ValidarDireccion @Zona, @Calle, @NumeroPuerta, @TipoInmueble, @NombreEdificio, @Piso, @NumeroDepartamento;

    INSERT INTO Instituciones (IdComunidad, NombreInstitucion, TipoInstitucion, PersonasAtendidas, Zona, Calle, NumeroPuerta, TipoInmueble, NombreEdificio, Piso, NumeroDepartamento, ReferenciaDireccion, Telefono)
    VALUES (@IdComunidad, @NombreInstitucion, @TipoInstitucion, @PersonasAtendidas, @Zona, @Calle, @NumeroPuerta, @TipoInmueble, @NombreEdificio, @Piso, @NumeroDepartamento, @ReferenciaDireccion, @Telefono);

    SELECT SCOPE_IDENTITY() AS 'Id Institución';

    INSERT INTO Historial (IdUsuario, IdSucursal, Modulo, Accion, IdRegistro, Descripcion)
    SELECT IdUsuario, IdSucursal, 'Instituciones', 'Registro', SCOPE_IDENTITY(), 'Nueva institución: ' + @NombreInstitucion
    FROM Usuarios
    WHERE IdUsuario = @IdUsuario;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_RegistrarEmergencia
   Módulo:     Emergencias
   Qué hace:   Agrega una emergencia a la tabla Emergencias y devuelve su Id.
   Parámetros: @IdMunicipio INT, @NombreEmergencia VARCHAR(100), @TipoEmergencia VARCHAR(30),
               @NivelAlerta VARCHAR(10), @FechaInicio DATE, @IdUsuario INT
   Devuelve:   Id Emergencia
   Permiso:    Supervisor o Administrador
   Errores:    50022
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_RegistrarEmergencia
    @IdMunicipio INT,
    @NombreEmergencia VARCHAR(100),
    @TipoEmergencia VARCHAR(30),
    @NivelAlerta VARCHAR(10),
    @FechaInicio DATE,
    @IdUsuario INT
AS
BEGIN
    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) > 2
        THROW 50022, 'Esta acción solo la puede realizar un Supervisor o el Administrador.', 1;

    INSERT INTO Emergencias (IdMunicipio, NombreEmergencia, TipoEmergencia, NivelAlerta, FechaInicio)
    VALUES (@IdMunicipio, @NombreEmergencia, @TipoEmergencia, @NivelAlerta, @FechaInicio);

    SELECT SCOPE_IDENTITY() AS 'Id Emergencia';

    INSERT INTO Historial (IdUsuario, IdSucursal, Modulo, Accion, IdRegistro, Descripcion)
    SELECT IdUsuario, IdSucursal, 'Emergencias', 'Registro', SCOPE_IDENTITY(), 'Nueva emergencia: ' + @NombreEmergencia
    FROM Usuarios
    WHERE IdUsuario = @IdUsuario;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_CerrarEmergencia
   Módulo:     Emergencias
   Qué hace:   Cierra una emergencia poniendo su fecha de fin; después ya no se le pueden registrar
               entregas.
   Parámetros: @IdEmergencia INT, @FechaFin DATE, @IdUsuario INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Supervisor o Administrador
   Errores:    50022
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_CerrarEmergencia
    @IdEmergencia INT,
    @FechaFin DATE,
    @IdUsuario INT
AS
BEGIN
    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) > 2
        THROW 50022, 'Esta acción solo la puede realizar un Supervisor o el Administrador.', 1;

    UPDATE Emergencias
    SET FechaFin = @FechaFin
    WHERE IdEmergencia = @IdEmergencia;

    INSERT INTO Historial (IdUsuario, IdSucursal, Modulo, Accion, IdRegistro, Descripcion)
    SELECT IdUsuario, IdSucursal, 'Emergencias', 'Cierre', @IdEmergencia, 'Se cerró la emergencia'
    FROM Usuarios
    WHERE IdUsuario = @IdUsuario;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_RegistrarCampana
   Módulo:     Donaciones
   Qué hace:   Agrega una campaña a la tabla Campanas y devuelve su Id.
   Parámetros: @IdSucursal INT, @IdEmergencia INT, @NombreCampana VARCHAR(100), @FechaInicio DATE,
               @FechaFin DATE, @IdUsuario INT
   Devuelve:   Id Campaña
   Permiso:    Supervisor o Administrador
   Errores:    50022
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_RegistrarCampana
    @IdSucursal INT,
    @IdEmergencia INT,
    @NombreCampana VARCHAR(100),
    @FechaInicio DATE,
    @FechaFin DATE,
    @IdUsuario INT
AS
BEGIN
    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) > 2
        THROW 50022, 'Esta acción solo la puede realizar un Supervisor o el Administrador.', 1;

    INSERT INTO Campanas (IdSucursal, IdEmergencia, NombreCampana, FechaInicio, FechaFin)
    VALUES (@IdSucursal, @IdEmergencia, @NombreCampana, @FechaInicio, @FechaFin);

    SELECT SCOPE_IDENTITY() AS 'Id Campaña';

    INSERT INTO Historial (IdUsuario, IdSucursal, Modulo, Accion, IdRegistro, Descripcion)
    SELECT IdUsuario, IdSucursal, 'Donaciones', 'Registro', SCOPE_IDENTITY(), 'Nueva campaña: ' + @NombreCampana
    FROM Usuarios
    WHERE IdUsuario = @IdUsuario;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_RegistrarDonante
   Módulo:     Donaciones
   Qué hace:   Agrega un donante a la tabla Donantes y devuelve su Id.
   Parámetros: @NombreDonante VARCHAR(120), @TipoDonante VARCHAR(30), @Telefono VARCHAR(8), @Correo
               VARCHAR(100), @IdUsuario INT
   Devuelve:   Id Donante
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_RegistrarDonante
    @NombreDonante VARCHAR(120),
    @TipoDonante VARCHAR(30),
    @Telefono VARCHAR(8),
    @Correo VARCHAR(100),
    @IdUsuario INT
AS
BEGIN
    INSERT INTO Donantes (NombreDonante, TipoDonante, Telefono, Correo)
    VALUES (@NombreDonante, @TipoDonante, @Telefono, @Correo);

    SELECT SCOPE_IDENTITY() AS 'Id Donante';

    INSERT INTO Historial (IdUsuario, IdSucursal, Modulo, Accion, IdRegistro, Descripcion)
    SELECT IdUsuario, IdSucursal, 'Donaciones', 'Registro', SCOPE_IDENTITY(), 'Nuevo donante: ' + @NombreDonante
    FROM Usuarios
    WHERE IdUsuario = @IdUsuario;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_RegistrarDonacion
   Módulo:     Donaciones
   Qué hace:   Agrega una donación a la tabla Donaciones y devuelve su Id.
   Parámetros: @IdDonante INT, @IdCampana INT, @IdUsuario INT, @MontoDinero DECIMAL(10,2),
               @Observacion VARCHAR(200)
   Devuelve:   Id Donación
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_RegistrarDonacion
    @IdDonante INT,
    @IdCampana INT,
    @IdUsuario INT,
    @MontoDinero DECIMAL(10,2),
    @Observacion VARCHAR(200)
AS
BEGIN
    INSERT INTO Donaciones (IdDonante, IdSucursal, IdUsuario, IdCampana, MontoDinero, Observacion)
    SELECT @IdDonante, IdSucursal, @IdUsuario, @IdCampana, @MontoDinero, @Observacion
    FROM Usuarios
    WHERE IdUsuario = @IdUsuario;

    SELECT SCOPE_IDENTITY() AS 'Id Donación';

    INSERT INTO Historial (IdUsuario, IdSucursal, Modulo, Accion, IdRegistro, Descripcion)
    SELECT IdUsuario, IdSucursal, 'Donaciones', 'Registro', SCOPE_IDENTITY(), 'Donación recibida'
    FROM Usuarios
    WHERE IdUsuario = @IdUsuario;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_AgregarLote
   Módulo:     Donaciones
   Qué hace:   Agrega un lote (artículo, cantidad y vencimiento) a una donación. Exige fecha de
               vencimiento a los perecederos y no acepta productos ya vencidos.
   Parámetros: @IdDonacion INT, @IdArticulo INT, @Cantidad DECIMAL(10,2), @FechaVencimiento DATE
   Devuelve:   Id Lote
   Permiso:    Cualquier usuario con sesión
   Errores:    50003, 50004
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_AgregarLote
    @IdDonacion INT,
    @IdArticulo INT,
    @Cantidad DECIMAL(10,2),
    @FechaVencimiento DATE
AS
BEGIN
    IF (SELECT EsPerecedero FROM Articulos WHERE IdArticulo = @IdArticulo) = 1 AND @FechaVencimiento IS NULL
        THROW 50003, 'Este artículo es perecedero: debe registrar su fecha de vencimiento.', 1;

    IF @FechaVencimiento < SYSDATETIME()
        THROW 50004, 'No se puede registrar un producto que ya está vencido.', 1;

    INSERT INTO Lotes (IdDonacion, IdArticulo, Cantidad, FechaVencimiento)
    VALUES (@IdDonacion, @IdArticulo, @Cantidad, @FechaVencimiento);

    SELECT SCOPE_IDENTITY() AS 'Id Lote';
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_DarDeBaja
   Módulo:     Inventario
   Qué hace:   Da de baja una cantidad de un lote por vencimiento, daño o pérdida, sin superar lo
               que queda en la sucursal.
   Parámetros: @IdLote INT, @IdUsuario INT, @Cantidad DECIMAL(10,2), @Motivo VARCHAR(20),
               @Observacion VARCHAR(200)
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Supervisor o Administrador
   Errores:    50005, 50022
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_DarDeBaja
    @IdLote INT,
    @IdUsuario INT,
    @Cantidad DECIMAL(10,2),
    @Motivo VARCHAR(20),
    @Observacion VARCHAR(200)
AS
BEGIN
    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) > 2
        THROW 50022, 'Esta acción solo la puede realizar un Supervisor o el Administrador.', 1;

    IF dbo.fn_StockLote((SELECT IdSucursal FROM Usuarios WHERE IdUsuario = @IdUsuario), @IdLote) < @Cantidad
        THROW 50005, 'La cantidad supera lo que queda de este lote en su sucursal.', 1;

    INSERT INTO Bajas (IdLote, IdSucursal, IdUsuario, Cantidad, Motivo, Observacion)
    SELECT @IdLote, IdSucursal, @IdUsuario, @Cantidad, @Motivo, @Observacion
    FROM Usuarios
    WHERE IdUsuario = @IdUsuario;

    INSERT INTO Historial (IdUsuario, IdSucursal, Modulo, Accion, IdRegistro, Descripcion)
    SELECT IdUsuario, IdSucursal, 'Inventario', 'Baja', @IdLote, 'Baja de un lote por motivo: ' + @Motivo
    FROM Usuarios
    WHERE IdUsuario = @IdUsuario;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_RegistrarEntregaFamilia
   Módulo:     Entregas
   Qué hace:   Crea la cabecera de una entrega a una familia. No la permite si la familia recibió
               ayuda hace menos de 7 días.
   Parámetros: @IdFamilia INT, @IdUsuario INT, @IdEmergencia INT, @Observacion VARCHAR(200)
   Devuelve:   Id Entrega
   Permiso:    Cualquier usuario con sesión
   Errores:    50006
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_RegistrarEntregaFamilia
    @IdFamilia INT,
    @IdUsuario INT,
    @IdEmergencia INT,
    @Observacion VARCHAR(200)
AS
BEGIN
    IF dbo.fn_DiasDesdeUltimaEntrega(@IdFamilia) < 7
        THROW 50006, 'Esta familia ya recibió ayuda hace menos de 7 días.', 1;

    INSERT INTO Entregas (IdFamilia, IdSucursal, IdUsuario, IdEmergencia, Observacion)
    SELECT @IdFamilia, IdSucursal, @IdUsuario, @IdEmergencia, @Observacion
    FROM Usuarios
    WHERE IdUsuario = @IdUsuario;

    SELECT SCOPE_IDENTITY() AS 'Id Entrega';

    INSERT INTO Historial (IdUsuario, IdSucursal, Modulo, Accion, IdRegistro, Descripcion)
    SELECT IdUsuario, IdSucursal, 'Entregas', 'Entrega', SCOPE_IDENTITY(), 'Entrega de ayuda a una familia'
    FROM Usuarios
    WHERE IdUsuario = @IdUsuario;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_RegistrarEntregaInstitucion
   Módulo:     Entregas
   Qué hace:   Crea la cabecera de una entrega a una institución (comedor, hogar, albergue).
   Parámetros: @IdInstitucion INT, @IdUsuario INT, @IdEmergencia INT, @Observacion VARCHAR(200)
   Devuelve:   Id Entrega
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_RegistrarEntregaInstitucion
    @IdInstitucion INT,
    @IdUsuario INT,
    @IdEmergencia INT,
    @Observacion VARCHAR(200)
AS
BEGIN
    INSERT INTO Entregas (IdInstitucion, IdSucursal, IdUsuario, IdEmergencia, Observacion)
    SELECT @IdInstitucion, IdSucursal, @IdUsuario, @IdEmergencia, @Observacion
    FROM Usuarios
    WHERE IdUsuario = @IdUsuario;

    SELECT SCOPE_IDENTITY() AS 'Id Entrega';

    INSERT INTO Historial (IdUsuario, IdSucursal, Modulo, Accion, IdRegistro, Descripcion)
    SELECT IdUsuario, IdSucursal, 'Entregas', 'Entrega', SCOPE_IDENTITY(), 'Entrega de ayuda a una institución'
    FROM Usuarios
    WHERE IdUsuario = @IdUsuario;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_AgregarArticuloEntrega
   Módulo:     Entregas
   Qué hace:   Agrega un producto a una entrega desde un lote. Aplica la regla FEFO: no deja
               entregar un lote vencido, sin stock suficiente o si hay otro lote del mismo artículo
               que vence antes.
   Parámetros: @IdEntrega INT, @IdLote INT, @Cantidad DECIMAL(10,2)
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Cualquier usuario con sesión
   Errores:    50007 a 50009
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_AgregarArticuloEntrega
    @IdEntrega INT,
    @IdLote INT,
    @Cantidad DECIMAL(10,2)
AS
BEGIN
    DECLARE @IdSucursal INT = (SELECT IdSucursal FROM Entregas WHERE IdEntrega = @IdEntrega);
    DECLARE @Hoy DATE = CAST(SYSDATETIME() AS DATE);

    IF (SELECT FechaVencimiento FROM Lotes WHERE IdLote = @IdLote) < @Hoy
        THROW 50007, 'Este lote está vencido y no se puede entregar. Debe darse de baja.', 1;

    IF dbo.fn_StockLote(@IdSucursal, @IdLote) < @Cantidad
        THROW 50008, 'No hay suficiente cantidad en este lote. Elija otro lote o solicite una transferencia.', 1;

    IF (SELECT COUNT(*)
        FROM Lotes elegido
        INNER JOIN Lotes l ON l.IdArticulo = elegido.IdArticulo AND l.FechaVencimiento < elegido.FechaVencimiento
        INNER JOIN dbo.fn_StockLotes() s ON s.IdLote = l.IdLote AND s.IdSucursal = @IdSucursal
        WHERE elegido.IdLote = @IdLote
          AND l.FechaVencimiento >= @Hoy
          AND s.Stock > 0) > 0
        THROW 50009, 'Hay otro lote de este artículo que vence antes. Entregue primero ese lote.', 1;

    INSERT INTO DetalleEntrega (IdEntrega, IdLote, Cantidad)
    VALUES (@IdEntrega, @IdLote, @Cantidad);
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_SolicitarTransferencia
   Módulo:     Transferencias
   Qué hace:   Crea una solicitud de transferencia desde la sucursal del usuario hacia otra sucursal
               (origen), en estado Solicitada.
   Parámetros: @IdSucursalOrigen INT, @IdUsuarioSolicita INT, @Motivo VARCHAR(200)
   Devuelve:   Id Transferencia
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_SolicitarTransferencia
    @IdSucursalOrigen INT,
    @IdUsuarioSolicita INT,
    @Motivo VARCHAR(200)
AS
BEGIN
    INSERT INTO Transferencias (IdSucursalOrigen, IdSucursalDestino, Motivo, IdUsuarioSolicita)
    SELECT @IdSucursalOrigen, IdSucursal, @Motivo, @IdUsuarioSolicita
    FROM Usuarios
    WHERE IdUsuario = @IdUsuarioSolicita;

    SELECT SCOPE_IDENTITY() AS 'Id Transferencia';

    INSERT INTO Historial (IdUsuario, IdSucursal, Modulo, Accion, IdRegistro, Descripcion)
    SELECT IdUsuario, IdSucursal, 'Transferencias', 'Solicitud', SCOPE_IDENTITY(), 'Solicitud de recursos a otra sucursal'
    FROM Usuarios
    WHERE IdUsuario = @IdUsuarioSolicita;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_AgregarLoteTransferencia
   Módulo:     Transferencias
   Qué hace:   Agrega un lote y su cantidad a una transferencia solicitada, si la sucursal de origen
               tiene esa cantidad y el lote no está vencido.
   Parámetros: @IdTransferencia INT, @IdLote INT, @Cantidad DECIMAL(10,2)
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Cualquier usuario con sesión
   Errores:    50010 a 50012
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_AgregarLoteTransferencia
    @IdTransferencia INT,
    @IdLote INT,
    @Cantidad DECIMAL(10,2)
AS
BEGIN
    IF (SELECT Estado FROM Transferencias WHERE IdTransferencia = @IdTransferencia) <> 'Solicitada'
        THROW 50010, 'Solo se pueden agregar lotes a una transferencia solicitada.', 1;

    IF dbo.fn_DiasParaVencer(@IdLote) < 0
        THROW 50011, 'No se puede transferir un lote vencido.', 1;

    IF dbo.fn_StockLote((SELECT IdSucursalOrigen FROM Transferencias WHERE IdTransferencia = @IdTransferencia), @IdLote) < @Cantidad
        THROW 50012, 'La sucursal de origen no tiene esa cantidad en este lote.', 1;

    INSERT INTO DetalleTransferencia (IdTransferencia, IdLote, Cantidad)
    VALUES (@IdTransferencia, @IdLote, @Cantidad);
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_EnviarTransferencia
   Módulo:     Transferencias
   Qué hace:   La sucursal de origen envía la transferencia: pasa a estado Enviada y el stock sale
               de su inventario.
   Parámetros: @IdTransferencia INT, @IdUsuarioResponde INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Supervisor o Administrador
   Errores:    50013 a 50016, 50022
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_EnviarTransferencia
    @IdTransferencia INT,
    @IdUsuarioResponde INT
AS
BEGIN
    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuarioResponde), 99) > 2
        THROW 50022, 'Esta acción solo la puede realizar un Supervisor o el Administrador.', 1;

    IF (SELECT Estado FROM Transferencias WHERE IdTransferencia = @IdTransferencia) <> 'Solicitada'
        THROW 50013, 'Solo se puede enviar una transferencia que está en estado Solicitada.', 1;

    IF (SELECT IdSucursal FROM Usuarios WHERE IdUsuario = @IdUsuarioResponde)
       <> (SELECT IdSucursalOrigen FROM Transferencias WHERE IdTransferencia = @IdTransferencia)
        THROW 50014, 'Solo un usuario de la sucursal de origen puede enviar esta transferencia.', 1;

    IF (SELECT COUNT(*) FROM DetalleTransferencia WHERE IdTransferencia = @IdTransferencia) = 0
        THROW 50015, 'La transferencia no tiene lotes.', 1;

    IF (SELECT COUNT(*) FROM DetalleTransferencia dt
        INNER JOIN Transferencias t ON t.IdTransferencia = dt.IdTransferencia
        WHERE dt.IdTransferencia = @IdTransferencia
          AND (dbo.fn_StockLote(t.IdSucursalOrigen, dt.IdLote) < dt.Cantidad OR dbo.fn_DiasParaVencer(dt.IdLote) < 0)) > 0
        THROW 50016, 'Algún lote ya no tiene stock suficiente o se venció.', 1;

    UPDATE Transferencias
    SET Estado = 'Enviada', IdUsuarioResponde = @IdUsuarioResponde, FechaRespuesta = SYSDATETIME()
    WHERE IdTransferencia = @IdTransferencia;

    INSERT INTO Historial (IdUsuario, IdSucursal, Modulo, Accion, IdRegistro, Descripcion)
    SELECT IdUsuario, IdSucursal, 'Transferencias', 'Envío', @IdTransferencia, 'Se enviaron los recursos solicitados'
    FROM Usuarios
    WHERE IdUsuario = @IdUsuarioResponde;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_RechazarTransferencia
   Módulo:     Transferencias
   Qué hace:   La sucursal de origen rechaza una transferencia solicitada.
   Parámetros: @IdTransferencia INT, @IdUsuarioResponde INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Supervisor o Administrador
   Errores:    50017, 50018, 50022
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_RechazarTransferencia
    @IdTransferencia INT,
    @IdUsuarioResponde INT
AS
BEGIN
    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuarioResponde), 99) > 2
        THROW 50022, 'Esta acción solo la puede realizar un Supervisor o el Administrador.', 1;

    IF (SELECT Estado FROM Transferencias WHERE IdTransferencia = @IdTransferencia) <> 'Solicitada'
        THROW 50017, 'Solo se puede rechazar una transferencia solicitada.', 1;

    IF (SELECT IdSucursal FROM Usuarios WHERE IdUsuario = @IdUsuarioResponde)
       <> (SELECT IdSucursalOrigen FROM Transferencias WHERE IdTransferencia = @IdTransferencia)
        THROW 50018, 'Solo la sucursal de origen puede rechazar la transferencia.', 1;

    UPDATE Transferencias
    SET Estado = 'Rechazada', IdUsuarioResponde = @IdUsuarioResponde, FechaRespuesta = SYSDATETIME()
    WHERE IdTransferencia = @IdTransferencia;

    INSERT INTO Historial (IdUsuario, IdSucursal, Modulo, Accion, IdRegistro, Descripcion)
    SELECT IdUsuario, IdSucursal, 'Transferencias', 'Rechazo', @IdTransferencia, 'Se rechazó la solicitud de recursos'
    FROM Usuarios
    WHERE IdUsuario = @IdUsuarioResponde;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_RecibirTransferencia
   Módulo:     Transferencias
   Qué hace:   La sucursal de destino confirma la recepción: la transferencia pasa a Recibida y el
               stock entra a su inventario.
   Parámetros: @IdTransferencia INT, @IdUsuarioRecibe INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Cualquier usuario con sesión
   Errores:    50019, 50020
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_RecibirTransferencia
    @IdTransferencia INT,
    @IdUsuarioRecibe INT
AS
BEGIN
    IF (SELECT Estado FROM Transferencias WHERE IdTransferencia = @IdTransferencia) <> 'Enviada'
        THROW 50019, 'Solo se puede recibir una transferencia que ya fue enviada.', 1;

    IF (SELECT IdSucursal FROM Usuarios WHERE IdUsuario = @IdUsuarioRecibe)
       <> (SELECT IdSucursalDestino FROM Transferencias WHERE IdTransferencia = @IdTransferencia)
        THROW 50020, 'Solo un usuario de la sucursal de destino puede confirmar la recepción.', 1;

    UPDATE Transferencias
    SET Estado = 'Recibida', IdUsuarioRecibe = @IdUsuarioRecibe, FechaRecepcion = SYSDATETIME()
    WHERE IdTransferencia = @IdTransferencia;

    INSERT INTO Historial (IdUsuario, IdSucursal, Modulo, Accion, IdRegistro, Descripcion)
    SELECT IdUsuario, IdSucursal, 'Transferencias', 'Recepción', @IdTransferencia, 'Se confirmó la llegada de los recursos'
    FROM Usuarios
    WHERE IdUsuario = @IdUsuarioRecibe;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ListarDepartamentos
   Módulo:     Territorio
   Qué hace:   Lista los departamentos con los datos que muestra la grilla.
   Parámetros: Ninguno
   Devuelve:   Id Departamento, Departamento
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ListarDepartamentos
AS
BEGIN
    SELECT IdDepartamento AS 'Id Departamento', NombreDepartamento AS 'Departamento'
    FROM Departamentos
    ORDER BY NombreDepartamento;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ListarSucursales
   Módulo:     Territorio
   Qué hace:   Lista las sucursales activas con su municipio, departamento y dirección.
   Parámetros: Ninguno
   Devuelve:   Id Sucursal, Sucursal, Municipio, Departamento, Teléfono, Dirección
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ListarSucursales
AS
BEGIN
    SELECT s.IdSucursal AS 'Id Sucursal', s.NombreSucursal AS 'Sucursal', m.NombreMunicipio AS 'Municipio',
           d.NombreDepartamento AS 'Departamento', s.Telefono AS 'Teléfono',
           dbo.fn_DireccionSucursal(s.IdSucursal) AS 'Dirección'
    FROM Sucursales s
    INNER JOIN Municipios m ON m.IdMunicipio = s.IdMunicipio
    INNER JOIN Departamentos d ON d.IdDepartamento = m.IdDepartamento
    WHERE s.Activo = 1
    ORDER BY d.NombreDepartamento, s.NombreSucursal;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ListarComunidades
   Módulo:     Territorio
   Qué hace:   Lista las comunidades con los datos que muestra la grilla.
   Parámetros: @IdDepartamento INT
   Devuelve:   Id Comunidad, Comunidad, Municipio
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ListarComunidades
    @IdDepartamento INT
AS
BEGIN
    SELECT c.IdComunidad AS 'Id Comunidad', c.NombreComunidad AS 'Comunidad', m.NombreMunicipio AS 'Municipio'
    FROM Comunidades c
    INNER JOIN Municipios m ON m.IdMunicipio = c.IdMunicipio
    WHERE @IdDepartamento IS NULL OR m.IdDepartamento = @IdDepartamento
    ORDER BY m.NombreMunicipio, c.NombreComunidad;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ListarInstituciones
   Módulo:     Instituciones
   Qué hace:   Lista las instituciones de un departamento, o de todo el país si @IdDepartamento es
               NULL.
   Parámetros: @IdDepartamento INT
   Devuelve:   Id Institución, Institución, Tipo de Institución, Personas Atendidas, Comunidad,
               Dirección
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ListarInstituciones
    @IdDepartamento INT
AS
BEGIN
    SELECT i.IdInstitucion AS 'Id Institución', i.NombreInstitucion AS 'Institución', i.TipoInstitucion AS 'Tipo de Institución',
           i.PersonasAtendidas AS 'Personas Atendidas', c.NombreComunidad AS 'Comunidad',
           dbo.fn_DireccionCompleta(i.Zona, i.Calle, i.NumeroPuerta, i.TipoInmueble, i.NombreEdificio, i.Piso, i.NumeroDepartamento) AS 'Dirección'
    FROM Instituciones i
    INNER JOIN Comunidades c ON c.IdComunidad = i.IdComunidad
    INNER JOIN Municipios m ON m.IdMunicipio = c.IdMunicipio
    WHERE @IdDepartamento IS NULL OR m.IdDepartamento = @IdDepartamento
    ORDER BY i.NombreInstitucion
    OPTION (RECOMPILE);
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ListarDonantes
   Módulo:     Donaciones
   Qué hace:   Lista los donantes para elegirlos al registrar una donación.
   Parámetros: Ninguno
   Devuelve:   Id Donante, Donante, Tipo de Donante
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ListarDonantes
AS
BEGIN
    SELECT IdDonante AS 'Id Donante', NombreDonante AS 'Donante', TipoDonante AS 'Tipo de Donante'
    FROM Donantes
    ORDER BY NombreDonante;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_EmergenciasActivas
   Módulo:     Emergencias
   Qué hace:   Lista las emergencias sin fecha de fin, de un departamento o de todo el país si
               @IdDepartamento es NULL.
   Parámetros: @IdDepartamento INT
   Devuelve:   Id Emergencia, Emergencia, Tipo de Emergencia, Nivel de Alerta, Municipio, Fecha de
               Inicio, Días Activa
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_EmergenciasActivas
    @IdDepartamento INT
AS
BEGIN
    SELECT e.IdEmergencia AS 'Id Emergencia', e.NombreEmergencia AS 'Emergencia', e.TipoEmergencia AS 'Tipo de Emergencia',
           e.NivelAlerta AS 'Nivel de Alerta', m.NombreMunicipio AS 'Municipio', e.FechaInicio AS 'Fecha de Inicio',
           DATEDIFF(DAY, e.FechaInicio, SYSDATETIME()) AS 'Días Activa'
    FROM Emergencias e
    INNER JOIN Municipios m ON m.IdMunicipio = e.IdMunicipio
    WHERE e.FechaFin IS NULL
      AND (@IdDepartamento IS NULL OR m.IdDepartamento = @IdDepartamento)
    ORDER BY e.FechaInicio DESC;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_StockSucursal
   Módulo:     Inventario
   Qué hace:   Muestra el stock de cada artículo en una sucursal, separado en vigente y vencido,
               comparado con el stock mínimo.
   Parámetros: @IdSucursal INT
   Devuelve:   Id Artículo, Artículo, Categoría, Unidad, Stock Disponible, Stock Vencido, Stock
               Mínimo
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_StockSucursal
    @IdSucursal INT
AS
BEGIN
    SELECT a.IdArticulo AS 'Id Artículo', a.NombreArticulo AS 'Artículo', c.NombreCategoria AS 'Categoría',
           a.Unidad AS 'Unidad', ISNULL(s.Vigente, 0) AS 'Stock Disponible',
           ISNULL(s.Vencido, 0) AS 'Stock Vencido', a.StockMinimo AS 'Stock Mínimo'
    FROM Articulos a
    INNER JOIN Categorias c ON c.IdCategoria = a.IdCategoria
    LEFT JOIN dbo.fn_StockArticulos() s ON s.IdArticulo = a.IdArticulo AND s.IdSucursal = @IdSucursal
    ORDER BY c.NombreCategoria, a.NombreArticulo;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_LotesDisponibles
   Módulo:     Inventario
   Qué hace:   Lista los lotes vigentes con stock de un artículo en una sucursal, del que vence
               antes al que vence después (orden FEFO).
   Parámetros: @IdSucursal INT, @IdArticulo INT
   Devuelve:   Id Lote, Artículo, Cantidad Disponible, Unidad, Fecha de Vencimiento, Días para
               Vencer
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_LotesDisponibles
    @IdSucursal INT,
    @IdArticulo INT
AS
BEGIN
    DECLARE @Hoy DATE = CAST(SYSDATETIME() AS DATE);

    SELECT l.IdLote AS 'Id Lote', a.NombreArticulo AS 'Artículo', s.Stock AS 'Cantidad Disponible',
           a.Unidad AS 'Unidad', l.FechaVencimiento AS 'Fecha de Vencimiento', DATEDIFF(DAY, @Hoy, l.FechaVencimiento) AS 'Días para Vencer'
    FROM dbo.fn_StockLotes() s
    INNER JOIN Lotes l ON l.IdLote = s.IdLote
    INNER JOIN Articulos a ON a.IdArticulo = l.IdArticulo
    WHERE s.IdSucursal = @IdSucursal
      AND l.IdArticulo = @IdArticulo
      AND s.Stock > 0
      AND (l.FechaVencimiento IS NULL OR l.FechaVencimiento >= @Hoy)
    ORDER BY ISNULL(l.FechaVencimiento, '9999-12-31');
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ProductosPorVencer
   Módulo:     Inventario
   Qué hace:   Lista los lotes con stock de una sucursal que vencen dentro de los próximos @Dias
               días.
   Parámetros: @IdSucursal INT, @Dias INT
   Devuelve:   Id Lote, Artículo, Cantidad Disponible, Unidad, Fecha de Vencimiento, Días para
               Vencer
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ProductosPorVencer
    @IdSucursal INT,
    @Dias INT
AS
BEGIN
    DECLARE @Hoy DATE = CAST(SYSDATETIME() AS DATE);

    SELECT l.IdLote AS 'Id Lote', a.NombreArticulo AS 'Artículo', s.Stock AS 'Cantidad Disponible',
           a.Unidad AS 'Unidad', l.FechaVencimiento AS 'Fecha de Vencimiento', DATEDIFF(DAY, @Hoy, l.FechaVencimiento) AS 'Días para Vencer'
    FROM dbo.fn_StockLotes() s
    INNER JOIN Lotes l ON l.IdLote = s.IdLote
    INNER JOIN Articulos a ON a.IdArticulo = l.IdArticulo
    WHERE s.IdSucursal = @IdSucursal
      AND s.Stock > 0
      AND l.FechaVencimiento >= @Hoy
      AND DATEDIFF(DAY, @Hoy, l.FechaVencimiento) <= @Dias
    ORDER BY l.FechaVencimiento;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ProductosVencidos
   Módulo:     Inventario
   Qué hace:   Lista los lotes vencidos que todavía tienen stock en una sucursal y deben darse de
               baja.
   Parámetros: @IdSucursal INT
   Devuelve:   Id Lote, Artículo, Cantidad por Dar de Baja, Unidad, Fecha de Vencimiento, Días
               Vencido
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ProductosVencidos
    @IdSucursal INT
AS
BEGIN
    DECLARE @Hoy DATE = CAST(SYSDATETIME() AS DATE);

    SELECT l.IdLote AS 'Id Lote', a.NombreArticulo AS 'Artículo', s.Stock AS 'Cantidad por Dar de Baja',
           a.Unidad AS 'Unidad', l.FechaVencimiento AS 'Fecha de Vencimiento', DATEDIFF(DAY, @Hoy, l.FechaVencimiento) * -1 AS 'Días Vencido'
    FROM dbo.fn_StockLotes() s
    INNER JOIN Lotes l ON l.IdLote = s.IdLote
    INNER JOIN Articulos a ON a.IdArticulo = l.IdArticulo
    WHERE s.IdSucursal = @IdSucursal
      AND s.Stock > 0
      AND l.FechaVencimiento < @Hoy
    ORDER BY l.FechaVencimiento;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_HistorialBajas
   Módulo:     Inventario
   Qué hace:   Lista las bajas de inventario de una sucursal con su motivo, cantidad y responsable.
   Parámetros: @IdSucursal INT
   Devuelve:   Fecha de Baja, Artículo, Cantidad, Unidad, Motivo, Registrado por, Observación
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_HistorialBajas
    @IdSucursal INT
AS
BEGIN
    SELECT b.FechaBaja AS 'Fecha de Baja', a.NombreArticulo AS 'Artículo', b.Cantidad AS 'Cantidad', a.Unidad AS 'Unidad',
           b.Motivo AS 'Motivo', u.Nombres + ' ' + u.Apellidos AS 'Registrado por', b.Observacion AS 'Observación'
    FROM Bajas b
    INNER JOIN Lotes l ON l.IdLote = b.IdLote
    INNER JOIN Articulos a ON a.IdArticulo = l.IdArticulo
    INNER JOIN Usuarios u ON u.IdUsuario = b.IdUsuario
    WHERE b.IdSucursal = @IdSucursal
    ORDER BY b.FechaBaja DESC;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ArticulosStockBajo
   Módulo:     Inventario
   Qué hace:   Lista los artículos cuyo stock vigente en la sucursal está por debajo del stock
               mínimo.
   Parámetros: @IdSucursal INT
   Devuelve:   Artículo, Unidad, Stock Disponible, Stock Mínimo
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ArticulosStockBajo
    @IdSucursal INT
AS
BEGIN
    SELECT a.NombreArticulo AS 'Artículo', a.Unidad AS 'Unidad',
           ISNULL(s.Vigente, 0) AS 'Stock Disponible', a.StockMinimo AS 'Stock Mínimo'
    FROM Articulos a
    LEFT JOIN dbo.fn_StockArticulos() s ON s.IdArticulo = a.IdArticulo AND s.IdSucursal = @IdSucursal
    WHERE ISNULL(s.Vigente, 0) < a.StockMinimo;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ExcedentesDisponibles
   Módulo:     Transferencias
   Qué hace:   Muestra qué sucursales activas tienen stock vigente de un artículo, para saber a
               quién pedirle una transferencia.
   Parámetros: @IdArticulo INT
   Devuelve:   Id Sucursal, Sucursal, Departamento, Stock Disponible, Stock Mínimo, Excedente para
               Compartir, Unidad
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ExcedentesDisponibles
    @IdArticulo INT
AS
BEGIN
    SELECT su.IdSucursal AS 'Id Sucursal', su.NombreSucursal AS 'Sucursal', d.NombreDepartamento AS 'Departamento',
           s.Vigente AS 'Stock Disponible', a.StockMinimo AS 'Stock Mínimo',
           s.Vigente - a.StockMinimo AS 'Excedente para Compartir',
           a.Unidad AS 'Unidad'
    FROM dbo.fn_StockArticulos() s
    INNER JOIN Sucursales su ON su.IdSucursal = s.IdSucursal
    INNER JOIN Municipios m ON m.IdMunicipio = su.IdMunicipio
    INNER JOIN Departamentos d ON d.IdDepartamento = m.IdDepartamento
    INNER JOIN Articulos a ON a.IdArticulo = s.IdArticulo
    WHERE s.IdArticulo = @IdArticulo
      AND su.Activo = 1
      AND s.Vigente > a.StockMinimo
    ORDER BY s.Vigente DESC;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_TransferenciasSucursal
   Módulo:     Transferencias
   Qué hace:   Lista las transferencias en las que una sucursal es origen o destino, con su estado.
   Parámetros: @IdSucursal INT
   Devuelve:   Id Transferencia, Sucursal de Origen, Sucursal de Destino, Motivo, Estado, Fecha de
               Solicitud, Fecha de Respuesta y 2 columnas más
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_TransferenciasSucursal
    @IdSucursal INT
AS
BEGIN
    SELECT t.IdTransferencia AS 'Id Transferencia', so.NombreSucursal AS 'Sucursal de Origen',
           sd.NombreSucursal AS 'Sucursal de Destino', t.Motivo AS 'Motivo', t.Estado AS 'Estado',
           t.FechaSolicitud AS 'Fecha de Solicitud', t.FechaRespuesta AS 'Fecha de Respuesta', t.FechaRecepcion AS 'Fecha de Recepción',
           COUNT(dt.IdDetalleTransferencia) AS 'Lotes'
    FROM Transferencias t
    INNER JOIN Sucursales so ON so.IdSucursal = t.IdSucursalOrigen
    INNER JOIN Sucursales sd ON sd.IdSucursal = t.IdSucursalDestino
    LEFT JOIN DetalleTransferencia dt ON dt.IdTransferencia = t.IdTransferencia
    WHERE t.IdSucursalOrigen = @IdSucursal OR t.IdSucursalDestino = @IdSucursal
    GROUP BY t.IdTransferencia, so.NombreSucursal, sd.NombreSucursal, t.Motivo, t.Estado,
             t.FechaSolicitud, t.FechaRespuesta, t.FechaRecepcion
    ORDER BY t.FechaSolicitud DESC;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_DetalleTransferencia
   Módulo:     Transferencias
   Qué hace:   Muestra los lotes y cantidades que incluye una transferencia.
   Parámetros: @IdTransferencia INT
   Devuelve:   Id Lote, Artículo, Cantidad, Unidad, Fecha de Vencimiento, Disponible en Origen
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_DetalleTransferencia
    @IdTransferencia INT
AS
BEGIN
    SELECT l.IdLote AS 'Id Lote', a.NombreArticulo AS 'Artículo', dt.Cantidad AS 'Cantidad', a.Unidad AS 'Unidad',
           l.FechaVencimiento AS 'Fecha de Vencimiento', dbo.fn_StockLote(t.IdSucursalOrigen, l.IdLote) AS 'Disponible en Origen'
    FROM DetalleTransferencia dt
    INNER JOIN Transferencias t ON t.IdTransferencia = dt.IdTransferencia
    INNER JOIN Lotes l ON l.IdLote = dt.IdLote
    INNER JOIN Articulos a ON a.IdArticulo = l.IdArticulo
    WHERE dt.IdTransferencia = @IdTransferencia;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_BuscarFamilias
   Módulo:     Familias
   Qué hace:   Busca familias por apellido, nombre de integrante, documento o zona, dentro de un
               departamento o en todo el país.
   Parámetros: @Texto VARCHAR(100), @IdDepartamento INT
   Devuelve:   Id Familia, Integrante, Documento, Comunidad, Puntaje, Prioridad, Motivo de la
               Prioridad
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_BuscarFamilias
    @Texto VARCHAR(100),
    @IdDepartamento INT
AS
BEGIN
    SELECT f.IdFamilia AS 'Id Familia', i.Nombres + ' ' + i.Apellidos AS 'Integrante', i.Documento AS 'Documento',
           c.NombreComunidad AS 'Comunidad', p.Puntaje AS 'Puntaje',
           np.NombreNivel AS 'Prioridad', ISNULL(f.MotivoAjuste, 'Calculada por puntaje') AS 'Motivo de la Prioridad'
    FROM Integrantes i
    INNER JOIN Familias f ON f.IdFamilia = i.IdFamilia
    INNER JOIN Comunidades c ON c.IdComunidad = f.IdComunidad
    INNER JOIN dbo.fn_PrioridadFamilias() p ON p.IdFamilia = f.IdFamilia
    INNER JOIN NivelesPrioridad np ON np.IdNivel = p.[Id Nivel]
    WHERE (@IdDepartamento IS NULL OR p.IdDepartamento = @IdDepartamento)
      AND (i.Nombres LIKE '%' + @Texto + '%'
           OR i.Apellidos LIKE '%' + @Texto + '%'
           OR i.Documento LIKE @Texto + '%')
    OPTION (RECOMPILE);
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_FamiliasPorAtender
   Módulo:     Familias
   Qué hace:   Lista las familias ordenadas por prioridad y días sin ayuda, con su dirección, para
               decidir a quién entregar primero.
   Parámetros: @IdDepartamento INT
   Devuelve:   Id Familia, Jefe de Hogar, Comunidad, Teléfono, Puntaje, Prioridad, Días sin Ayuda y
               3 columnas más
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_FamiliasPorAtender
    @IdDepartamento INT
AS
BEGIN
    SELECT f.IdFamilia AS 'Id Familia', j.Nombres + ' ' + j.Apellidos AS 'Jefe de Hogar',
           c.NombreComunidad AS 'Comunidad', f.Telefono AS 'Teléfono',
           p.Puntaje AS 'Puntaje', np.NombreNivel AS 'Prioridad',
           p.[Días sin Ayuda] AS 'Días sin Ayuda',
           ISNULL(f.MotivoAjuste, 'Calculada por puntaje') AS 'Motivo de la Prioridad',
           dbo.fn_DireccionCompleta(f.Zona, f.Calle, f.NumeroPuerta, f.TipoInmueble, f.NombreEdificio, f.Piso, f.NumeroDepartamento) AS 'Dirección',
           f.ReferenciaDireccion AS 'Referencia'
    FROM dbo.fn_PrioridadFamilias() p
    INNER JOIN Familias f ON f.IdFamilia = p.IdFamilia
    INNER JOIN Comunidades c ON c.IdComunidad = f.IdComunidad
    INNER JOIN NivelesPrioridad np ON np.IdNivel = p.[Id Nivel]
    LEFT JOIN Integrantes j ON j.IdFamilia = f.IdFamilia AND j.EsJefeHogar = 1
    WHERE (@IdDepartamento IS NULL OR p.IdDepartamento = @IdDepartamento)
      AND (p.[Días sin Ayuda] IS NULL OR p.[Días sin Ayuda] >= 15)
    ORDER BY np.PuntajeMinimo DESC, p.Puntaje DESC
    OPTION (RECOMPILE);
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_HistorialFamilia
   Módulo:     Familias
   Qué hace:   Muestra todas las entregas que recibió una familia, con fecha, productos y
               cantidades.
   Parámetros: @IdFamilia INT
   Devuelve:   Id Entrega, Fecha de Entrega, Sucursal, Artículo, Cantidad, Unidad, Emergencia y 1
               columnas más
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_HistorialFamilia
    @IdFamilia INT
AS
BEGIN
    SELECT e.IdEntrega AS 'Id Entrega', e.FechaEntrega AS 'Fecha de Entrega', s.NombreSucursal AS 'Sucursal',
           a.NombreArticulo AS 'Artículo', de.Cantidad AS 'Cantidad', a.Unidad AS 'Unidad',
           ISNULL(em.NombreEmergencia, 'Atención regular') AS 'Emergencia', u.Nombres + ' ' + u.Apellidos AS 'Registrado por'
    FROM Entregas e
    INNER JOIN Sucursales s ON s.IdSucursal = e.IdSucursal
    INNER JOIN DetalleEntrega de ON de.IdEntrega = e.IdEntrega
    INNER JOIN Lotes l ON l.IdLote = de.IdLote
    INNER JOIN Articulos a ON a.IdArticulo = l.IdArticulo
    INNER JOIN Usuarios u ON u.IdUsuario = e.IdUsuario
    LEFT JOIN Emergencias em ON em.IdEmergencia = e.IdEmergencia
    WHERE e.IdFamilia = @IdFamilia
    ORDER BY e.FechaEntrega DESC;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_EntregasPorEmergencia
   Módulo:     Reportes
   Qué hace:   Reporte de lo entregado durante una emergencia, para la rendición de cuentas.
   Parámetros: @IdEmergencia INT
   Devuelve:   Id Entrega, Fecha de Entrega, Beneficiario, Sucursal, Productos Entregados
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_EntregasPorEmergencia
    @IdEmergencia INT
AS
BEGIN
    SELECT e.IdEntrega AS 'Id Entrega', e.FechaEntrega AS 'Fecha de Entrega',
           ISNULL(j.Nombres + ' ' + j.Apellidos, i.NombreInstitucion) AS 'Beneficiario',
           s.NombreSucursal AS 'Sucursal', COUNT(de.IdDetalleEntrega) AS 'Productos Entregados'
    FROM Entregas e
    INNER JOIN Sucursales s ON s.IdSucursal = e.IdSucursal
    LEFT JOIN Integrantes j ON j.IdFamilia = e.IdFamilia AND j.EsJefeHogar = 1
    LEFT JOIN Instituciones i ON i.IdInstitucion = e.IdInstitucion
    LEFT JOIN DetalleEntrega de ON de.IdEntrega = e.IdEntrega
    WHERE e.IdEmergencia = @IdEmergencia
    GROUP BY e.IdEntrega, e.FechaEntrega, j.Nombres, j.Apellidos, i.NombreInstitucion, s.NombreSucursal
    ORDER BY e.FechaEntrega DESC;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ReporteDonantes
   Módulo:     Reportes
   Qué hace:   Reporte por donante de lo donado en un año, con totales y sin nombres de familias,
               para informar a los donantes.
   Parámetros: @Anio INT, @IdDepartamento INT
   Devuelve:   Donante, Tipo de Donante, Donaciones, Lotes Donados, Dinero Donado (Bs)
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ReporteDonantes
    @Anio INT,
    @IdDepartamento INT
AS
BEGIN
    DECLARE @Desde DATE = DATEFROMPARTS(@Anio, 1, 1);
    DECLARE @Hasta DATE = DATEADD(YEAR, 1, @Desde);

    SELECT dn.NombreDonante AS 'Donante', dn.TipoDonante AS 'Tipo de Donante',
           (SELECT COUNT(*) FROM Donaciones d
            INNER JOIN Sucursales s ON s.IdSucursal = d.IdSucursal
            INNER JOIN Municipios m ON m.IdMunicipio = s.IdMunicipio
            WHERE d.IdDonante = dn.IdDonante AND d.FechaDonacion >= @Desde AND d.FechaDonacion < @Hasta
              AND (@IdDepartamento IS NULL OR m.IdDepartamento = @IdDepartamento)) AS 'Donaciones',
           (SELECT COUNT(*) FROM Lotes l INNER JOIN Donaciones d ON d.IdDonacion = l.IdDonacion
            INNER JOIN Sucursales s ON s.IdSucursal = d.IdSucursal
            INNER JOIN Municipios m ON m.IdMunicipio = s.IdMunicipio
            WHERE d.IdDonante = dn.IdDonante AND d.FechaDonacion >= @Desde AND d.FechaDonacion < @Hasta
              AND (@IdDepartamento IS NULL OR m.IdDepartamento = @IdDepartamento)) AS 'Lotes Donados',
           (SELECT ISNULL(SUM(d.MontoDinero), 0) FROM Donaciones d
            INNER JOIN Sucursales s ON s.IdSucursal = d.IdSucursal
            INNER JOIN Municipios m ON m.IdMunicipio = s.IdMunicipio
            WHERE d.IdDonante = dn.IdDonante AND d.FechaDonacion >= @Desde AND d.FechaDonacion < @Hasta
              AND (@IdDepartamento IS NULL OR m.IdDepartamento = @IdDepartamento)) AS 'Dinero Donado (Bs)'
    FROM Donantes dn
    ORDER BY dn.NombreDonante
    OPTION (RECOMPILE);
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ResumenNacional
   Módulo:     Reportes
   Qué hace:   Resumen por departamento: sucursales activas, familias registradas, entregas y otros
               totales del país.
   Parámetros: Ninguno
   Devuelve:   Departamento, Sucursales, Familias Registradas, Instituciones Registradas, Entregas
               Realizadas, Emergencias Activas, Transferencias Enviadas y 1 columnas más
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ResumenNacional
AS
BEGIN
    SELECT d.NombreDepartamento AS 'Departamento',
           (SELECT COUNT(*) FROM Sucursales s INNER JOIN Municipios m ON m.IdMunicipio = s.IdMunicipio
            WHERE m.IdDepartamento = d.IdDepartamento AND s.Activo = 1) AS 'Sucursales',
           (SELECT COUNT(*) FROM Familias f INNER JOIN Comunidades c ON c.IdComunidad = f.IdComunidad
            INNER JOIN Municipios m ON m.IdMunicipio = c.IdMunicipio
            WHERE m.IdDepartamento = d.IdDepartamento) AS 'Familias Registradas',
           (SELECT COUNT(*) FROM Instituciones i INNER JOIN Comunidades c ON c.IdComunidad = i.IdComunidad
            INNER JOIN Municipios m ON m.IdMunicipio = c.IdMunicipio
            WHERE m.IdDepartamento = d.IdDepartamento) AS 'Instituciones Registradas',
           (SELECT COUNT(*) FROM Entregas e INNER JOIN Sucursales s ON s.IdSucursal = e.IdSucursal
            INNER JOIN Municipios m ON m.IdMunicipio = s.IdMunicipio
            WHERE m.IdDepartamento = d.IdDepartamento) AS 'Entregas Realizadas',
           (SELECT COUNT(*) FROM Emergencias e INNER JOIN Municipios m ON m.IdMunicipio = e.IdMunicipio
            WHERE m.IdDepartamento = d.IdDepartamento AND e.FechaFin IS NULL) AS 'Emergencias Activas',
           (SELECT COUNT(*) FROM Transferencias t INNER JOIN Sucursales s ON s.IdSucursal = t.IdSucursalOrigen
            INNER JOIN Municipios m ON m.IdMunicipio = s.IdMunicipio
            WHERE m.IdDepartamento = d.IdDepartamento AND t.Estado IN ('Enviada', 'Recibida')) AS 'Transferencias Enviadas',
           (SELECT COUNT(*) FROM Transferencias t INNER JOIN Sucursales s ON s.IdSucursal = t.IdSucursalDestino
            INNER JOIN Municipios m ON m.IdMunicipio = s.IdMunicipio
            WHERE m.IdDepartamento = d.IdDepartamento AND t.Estado = 'Recibida') AS 'Transferencias Recibidas'
    FROM Departamentos d
    ORDER BY d.NombreDepartamento;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ListarCampanas
   Módulo:     Donaciones
   Qué hace:   Lista las campañas de una sucursal para elegirlas al registrar una donación.
   Parámetros: @IdSucursal INT
   Devuelve:   Id Campaña, Campaña, Fecha de Inicio, Fecha de Fin
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ListarCampanas
    @IdSucursal INT
AS
BEGIN
    SELECT IdCampana AS 'Id Campaña', NombreCampana AS 'Campaña', FechaInicio AS 'Fecha de Inicio', FechaFin AS 'Fecha de Fin'
    FROM Campanas
    WHERE IdSucursal = @IdSucursal
      AND (FechaFin IS NULL OR FechaFin >= CAST(SYSDATETIME() AS DATE))
    ORDER BY NombreCampana;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ListarArticulos
   Módulo:     Inventario
   Qué hace:   Lista los artículos con los datos que muestra la grilla.
   Parámetros: Ninguno
   Devuelve:   Id Artículo, Artículo, Categoría, Unidad, Es Perecedero
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ListarArticulos
AS
BEGIN
    SELECT a.IdArticulo AS 'Id Artículo', a.NombreArticulo AS 'Artículo', c.NombreCategoria AS 'Categoría',
           a.Unidad AS 'Unidad', a.EsPerecedero AS 'Es Perecedero'
    FROM Articulos a
    INNER JOIN Categorias c ON c.IdCategoria = a.IdCategoria
    ORDER BY a.NombreArticulo;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ListarIntegrantes
   Módulo:     Familias
   Qué hace:   Lista los integrantes de una familia con su edad y condiciones.
   Parámetros: @IdFamilia INT
   Devuelve:   Id Integrante, Integrante, Documento, Edad, Sexo, Jefe de Hogar, Tiene Enfermedad y 1
               columnas más
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ListarIntegrantes
    @IdFamilia INT
AS
BEGIN
    SELECT IdIntegrante AS 'Id Integrante', Nombres + ' ' + Apellidos AS 'Integrante', Documento AS 'Documento',
           dbo.fn_Edad(FechaNacimiento) AS 'Edad', Sexo AS 'Sexo', EsJefeHogar AS 'Jefe de Hogar',
           TieneEnfermedad AS 'Tiene Enfermedad', TieneDiscapacidad AS 'Tiene Discapacidad'
    FROM Integrantes
    WHERE IdFamilia = @IdFamilia
    ORDER BY EsJefeHogar DESC, FechaNacimiento;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_AjustarPrioridad
   Módulo:     Familias
   Qué hace:   Un Supervisor ajusta a mano el nivel de prioridad de una familia de su departamento,
               con un motivo obligatorio que queda registrado.
   Parámetros: @IdFamilia INT, @IdNivel INT, @Motivo VARCHAR(200), @IdUsuario INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Supervisor o Administrador
   Errores:    50022 a 50024
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_AjustarPrioridad
    @IdFamilia INT,
    @IdNivel INT,
    @Motivo VARCHAR(200),
    @IdUsuario INT
AS
BEGIN
    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) > 2
        THROW 50022, 'Esta acción solo la puede realizar un Supervisor o el Administrador.', 1;

    IF dbo.fn_NivelUsuario(@IdUsuario) = 2
       AND dbo.fn_DepartamentoComunidad((SELECT IdComunidad FROM Familias WHERE IdFamilia = @IdFamilia))
           <> dbo.fn_DepartamentoSucursal((SELECT IdSucursal FROM Usuarios WHERE IdUsuario = @IdUsuario))
        THROW 50023, 'Un Supervisor solo puede ajustar la prioridad de familias de su departamento.', 1;

    IF @IdNivel IS NOT NULL AND (@Motivo IS NULL OR LEN(@Motivo) < 10)
        THROW 50024, 'Escriba un motivo de al menos 10 caracteres para justificar el ajuste.', 1;

    IF @IdNivel IS NULL
    BEGIN
        UPDATE Familias
        SET IdNivelAjustado = NULL, MotivoAjuste = NULL
        WHERE IdFamilia = @IdFamilia;

        INSERT INTO Historial (IdUsuario, IdSucursal, Modulo, Accion, IdRegistro, Descripcion)
        SELECT IdUsuario, IdSucursal, 'Familias', 'Ajuste de prioridad', @IdFamilia, 'Se quitó el ajuste manual; vuelve a la prioridad calculada'
        FROM Usuarios
        WHERE IdUsuario = @IdUsuario;
    END

    IF @IdNivel IS NOT NULL
    BEGIN
        UPDATE Familias
        SET IdNivelAjustado = @IdNivel, MotivoAjuste = @Motivo
        WHERE IdFamilia = @IdFamilia;

        INSERT INTO Historial (IdUsuario, IdSucursal, Modulo, Accion, IdRegistro, Descripcion)
        SELECT IdUsuario, IdSucursal, 'Familias', 'Ajuste de prioridad', @IdFamilia, 'Prioridad ajustada a ' + (SELECT NombreNivel FROM NivelesPrioridad WHERE IdNivel = @IdNivel) + '. Motivo: ' + @Motivo
        FROM Usuarios
        WHERE IdUsuario = @IdUsuario;
    END
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ListarNivelesPrioridad
   Módulo:     Familias
   Qué hace:   Lista los niveles de prioridad con los datos que muestra la grilla.
   Parámetros: Ninguno
   Devuelve:   Id Nivel, Nivel, Puntaje Mínimo, Puntaje Máximo
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ListarNivelesPrioridad
AS
BEGIN
    SELECT IdNivel AS 'Id Nivel', NombreNivel AS 'Nivel', PuntajeMinimo AS 'Puntaje Mínimo', PuntajeMaximo AS 'Puntaje Máximo'
    FROM NivelesPrioridad
    ORDER BY PuntajeMinimo;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ListarRoles
   Módulo:     Seguridad
   Qué hace:   Lista los roles con los datos que muestra la grilla.
   Parámetros: Ninguno
   Devuelve:   Id Rol, Rol, Nivel Jerárquico, Qué puede hacer
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ListarRoles
AS
BEGIN
    SELECT IdRol AS 'Id Rol', NombreRol AS 'Rol', NivelJerarquico AS 'Nivel Jerárquico', Descripcion AS 'Qué puede hacer'
    FROM Roles
    ORDER BY NivelJerarquico;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ListarHistorial
   Módulo:     Seguridad
   Qué hace:   Lista el Historial entre dos fechas y, si se indica, de un módulo. El Administrador
               ve todo el país, el Supervisor su sucursal y el Empleado solo sus propias acciones.
   Parámetros: @IdUsuario INT, @FechaDesde DATE, @FechaHasta DATE, @Modulo VARCHAR(20)
   Devuelve:   Id, Fecha y Hora, Usuario, Rol, Sucursal, Módulo, Acción y 2 columnas más
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ListarHistorial
    @IdUsuario INT,
    @FechaDesde DATE,
    @FechaHasta DATE,
    @Modulo VARCHAR(20)
AS
BEGIN
    DECLARE @Nivel INT = dbo.fn_NivelUsuario(@IdUsuario);
    DECLARE @IdSucursal INT = (SELECT IdSucursal FROM Usuarios WHERE IdUsuario = @IdUsuario);

    SELECT h.IdHistorial AS 'Id', h.FechaHora AS 'Fecha y Hora', u.NombreUsuario AS 'Usuario', r.NombreRol AS 'Rol',
           s.NombreSucursal AS 'Sucursal', h.Modulo AS 'Módulo', h.Accion AS 'Acción',
           h.IdRegistro AS 'N.º de Registro', h.Descripcion AS 'Descripción'
    FROM Historial h
    INNER JOIN Usuarios u ON u.IdUsuario = h.IdUsuario
    INNER JOIN Roles r ON r.IdRol = u.IdRol
    INNER JOIN Sucursales s ON s.IdSucursal = h.IdSucursal
    WHERE h.FechaHora >= @FechaDesde
      AND h.FechaHora < DATEADD(DAY, 1, @FechaHasta)
      AND (@Modulo IS NULL OR h.Modulo = @Modulo)
      AND (@Nivel = 1
           OR (@Nivel = 2 AND h.IdSucursal = @IdSucursal AND r.NivelJerarquico >= 2)
           OR h.IdUsuario = @IdUsuario)
    ORDER BY h.FechaHora DESC
    OPTION (RECOMPILE);
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_NotificacionesUsuario
   Módulo:     Notificaciones
   Qué hace:   Arma los avisos del usuario según su rol (lotes vencidos, por vencer, transferencias
               pendientes, familias sin ayuda y acciones del día) con su importancia y el módulo al
               que llevan.
   Parámetros: @IdUsuario INT
   Devuelve:   Importancia, Notificación, Cantidad, Módulo
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_NotificacionesUsuario
    @IdUsuario INT
AS
BEGIN
    DECLARE @IdSucursal INT = (SELECT IdSucursal FROM Usuarios WHERE IdUsuario = @IdUsuario);
    DECLARE @IdDepartamento INT = dbo.fn_DepartamentoSucursal(@IdSucursal);
    DECLARE @Nivel INT = dbo.fn_NivelUsuario(@IdUsuario);
    DECLARE @Hoy DATE = CAST(SYSDATETIME() AS DATE);
    DECLARE @Manana DATE = DATEADD(DAY, 1, @Hoy);

    SELECT 'Alta' AS 'Importancia', 'Familias de prioridad Alta o Crítica sin ayuda hace 15 días o más en su departamento' AS 'Notificación',
           COUNT(*) AS 'Cantidad', 'Familias' AS 'Módulo'
    FROM dbo.fn_PrioridadFamilias() p
    INNER JOIN NivelesPrioridad np ON np.IdNivel = p.[Id Nivel]
    WHERE p.IdDepartamento = @IdDepartamento
      AND np.NombreNivel IN ('Alta', 'Crítica')
      AND (p.[Días sin Ayuda] IS NULL OR p.[Días sin Ayuda] >= 15);

    SELECT 'Media' AS 'Importancia', 'Lotes de su sucursal que vencen en los próximos 15 días' AS 'Notificación',
           COUNT(*) AS 'Cantidad', 'Inventario' AS 'Módulo'
    FROM dbo.fn_StockLotes() s
    INNER JOIN Lotes l ON l.IdLote = s.IdLote
    WHERE s.IdSucursal = @IdSucursal
      AND s.Stock > 0
      AND l.FechaVencimiento >= @Hoy
      AND l.FechaVencimiento <= DATEADD(DAY, 15, @Hoy);

    SELECT 'Media' AS 'Importancia', 'Transferencias enviadas a su sucursal que debe confirmar al recibirlas' AS 'Notificación',
           COUNT(*) AS 'Cantidad', 'Transferencias' AS 'Módulo'
    FROM Transferencias
    WHERE Estado = 'Enviada'
      AND IdSucursalDestino = @IdSucursal;

    IF @Nivel = 3
    BEGIN
        SELECT 'Información' AS 'Importancia', 'Entregas que usted registró hoy' AS 'Notificación',
               COUNT(*) AS 'Cantidad', 'Historial' AS 'Módulo'
        FROM Entregas
        WHERE IdUsuario = @IdUsuario
          AND FechaEntrega >= @Hoy
          AND FechaEntrega < @Manana;
    END

    IF @Nivel <= 2
    BEGIN
        SELECT 'Alta' AS 'Importancia', 'Lotes vencidos en su sucursal pendientes de dar de baja' AS 'Notificación',
               COUNT(*) AS 'Cantidad', 'Inventario' AS 'Módulo'
        FROM dbo.fn_StockLotes() s
        INNER JOIN Lotes l ON l.IdLote = s.IdLote
        WHERE s.IdSucursal = @IdSucursal
          AND s.Stock > 0
          AND l.FechaVencimiento < @Hoy;

        SELECT 'Alta' AS 'Importancia', 'Solicitudes de otras sucursales que esperan su respuesta' AS 'Notificación',
               COUNT(*) AS 'Cantidad', 'Transferencias' AS 'Módulo'
        FROM Transferencias
        WHERE Estado = 'Solicitada'
          AND IdSucursalOrigen = @IdSucursal;

        SELECT 'Media' AS 'Importancia', 'Artículos de su sucursal por debajo del stock mínimo' AS 'Notificación',
               COUNT(*) AS 'Cantidad', 'Inventario' AS 'Módulo'
        FROM Articulos a
        LEFT JOIN dbo.fn_StockArticulos() s ON s.IdArticulo = a.IdArticulo AND s.IdSucursal = @IdSucursal
        WHERE ISNULL(s.Vigente, 0) < a.StockMinimo;

        SELECT 'Información' AS 'Importancia', 'Acciones registradas hoy por el personal de su sucursal' AS 'Notificación',
               COUNT(*) AS 'Cantidad', 'Historial' AS 'Módulo'
        FROM Historial
        WHERE IdSucursal = @IdSucursal
          AND FechaHora >= @Hoy
          AND FechaHora < @Manana;
    END

    IF @Nivel = 1
    BEGIN
        SELECT 'Alta' AS 'Importancia', 'Emergencias activas con alerta Roja o Naranja en el país' AS 'Notificación',
               COUNT(*) AS 'Cantidad', 'Reportes' AS 'Módulo'
        FROM Emergencias
        WHERE FechaFin IS NULL
          AND NivelAlerta IN ('Roja', 'Naranja');

        SELECT 'Alta' AS 'Importancia', 'Familias de prioridad Crítica sin ayuda hace 15 días o más en todo el país' AS 'Notificación',
               COUNT(*) AS 'Cantidad', 'Reportes' AS 'Módulo'
        FROM dbo.fn_PrioridadFamilias() p
        INNER JOIN NivelesPrioridad np ON np.IdNivel = p.[Id Nivel]
        WHERE np.NombreNivel = 'Crítica'
          AND (p.[Días sin Ayuda] IS NULL OR p.[Días sin Ayuda] >= 15);

        SELECT 'Media' AS 'Importancia', 'Lotes vencidos sin dar de baja en todas las sucursales' AS 'Notificación',
               COUNT(*) AS 'Cantidad', 'Inventario' AS 'Módulo'
        FROM dbo.fn_StockLotes() s
        INNER JOIN Sucursales su ON su.IdSucursal = s.IdSucursal
        INNER JOIN Lotes l ON l.IdLote = s.IdLote
        WHERE su.Activo = 1
          AND s.Stock > 0
          AND l.FechaVencimiento < @Hoy;

        SELECT 'Información' AS 'Importancia', 'Acciones registradas hoy en todo el sistema' AS 'Notificación',
               COUNT(*) AS 'Cantidad', 'Historial' AS 'Módulo'
        FROM Historial
        WHERE FechaHora >= @Hoy
          AND FechaHora < @Manana;
    END
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_AnotarHistorial
   Módulo:     Seguridad
   Qué hace:   Agrega una fila al Historial con el usuario, su sucursal, el módulo, la acción, el
               registro afectado y una descripción. La usan los procedimientos de modificar y
               eliminar.
   Parámetros: @IdUsuario INT, @Modulo VARCHAR(20), @Accion VARCHAR(30), @IdRegistro INT,
               @Descripcion VARCHAR(400)
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  Es el que escribe en el Historial
   ================================================================================================ */
CREATE PROCEDURE sp_AnotarHistorial
    @IdUsuario INT,
    @Modulo VARCHAR(20),
    @Accion VARCHAR(30),
    @IdRegistro INT,
    @Descripcion VARCHAR(400)
AS
BEGIN
    INSERT INTO Historial (IdUsuario, IdSucursal, Modulo, Accion, IdRegistro, Descripcion)
    SELECT IdUsuario, IdSucursal, @Modulo, @Accion, @IdRegistro, @Descripcion
    FROM Usuarios
    WHERE IdUsuario = @IdUsuario;
END;
GO
/* ================================================================================================
   PROCEDIMIENTO: sp_ListarConfiguracionSeguridad
   Módulo:     Seguridad
   Qué hace:   Muestra la configuración de seguridad del ingreso (intentos, bloqueo e inactividad) y
               qué usuario la cambió por última vez.
   Parámetros: Ninguno
   Devuelve:   Id Configuración, Máximo de Intentos, Minutos de Bloqueo, Minutos de Inactividad,
               Modificado por, Fecha de Modificación
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ListarConfiguracionSeguridad
AS
BEGIN
    SELECT c.IdConfiguracion AS 'Id Configuración', c.MaximoIntentos AS 'Máximo de Intentos',
           c.MinutosBloqueo AS 'Minutos de Bloqueo', c.MinutosInactividad AS 'Minutos de Inactividad',
           ISNULL(u.Nombres + ' ' + u.Apellidos, 'Valores iniciales') AS 'Modificado por',
           c.FechaModificacion AS 'Fecha de Modificación'
    FROM ConfiguracionSeguridad c
    LEFT JOIN Usuarios u ON u.IdUsuario = c.IdUsuarioModifica;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ObtenerConfiguracionSeguridad
   Módulo:     Seguridad
   Qué hace:   Devuelve la configuración de seguridad para cargarla en la ventana de modificación.
   Parámetros: @IdConfiguracion INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ObtenerConfiguracionSeguridad
    @IdConfiguracion INT
AS
BEGIN
    SELECT IdConfiguracion, MaximoIntentos, MinutosBloqueo, MinutosInactividad
    FROM ConfiguracionSeguridad
    WHERE IdConfiguracion = @IdConfiguracion;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ModificarConfiguracionSeguridad
   Módulo:     Seguridad
   Qué hace:   Cambia el máximo de intentos, los minutos de bloqueo y los minutos de inactividad, y
               guarda qué Administrador hizo el cambio y cuándo.
   Parámetros: @IdConfiguracion INT, @MaximoIntentos INT, @MinutosBloqueo INT, @MinutosInactividad
               INT, @IdUsuario INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Solo el Administrador
   Errores:    50021, 50025, 50064 a 50066
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_ModificarConfiguracionSeguridad
    @IdConfiguracion INT,
    @MaximoIntentos INT,
    @MinutosBloqueo INT,
    @MinutosInactividad INT,
    @IdUsuario INT
AS
BEGIN
    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) <> 1
        THROW 50021, 'Solo el Administrador puede realizar esta acción.', 1;
    IF NOT EXISTS (SELECT 1 FROM ConfiguracionSeguridad WHERE IdConfiguracion = @IdConfiguracion)
        THROW 50025, 'El registro que intenta modificar no existe.', 1;
    IF @MaximoIntentos < 3 OR @MaximoIntentos > 10
        THROW 50064, 'El máximo de intentos debe estar entre 3 y 10.', 1;
    IF @MinutosBloqueo < 1 OR @MinutosBloqueo > 1440
        THROW 50065, 'Los minutos de bloqueo deben estar entre 1 y 1440 (un día).', 1;
    IF @MinutosInactividad < 1 OR @MinutosInactividad > 120
        THROW 50066, 'Los minutos de inactividad deben estar entre 1 y 120.', 1;

    UPDATE ConfiguracionSeguridad
    SET MaximoIntentos = @MaximoIntentos, MinutosBloqueo = @MinutosBloqueo, MinutosInactividad = @MinutosInactividad,
        IdUsuarioModifica = @IdUsuario, FechaModificacion = SYSDATETIME()
    WHERE IdConfiguracion = @IdConfiguracion;

    DECLARE @Descripcion VARCHAR(400) = 'Configuración de seguridad: ' + CAST(@MaximoIntentos AS VARCHAR(10)) + ' intentos, '
        + CAST(@MinutosBloqueo AS VARCHAR(10)) + ' min de bloqueo, ' + CAST(@MinutosInactividad AS VARCHAR(10)) + ' min de inactividad';
    EXEC sp_AnotarHistorial @IdUsuario, 'Administración', 'Modificación', @IdConfiguracion, @Descripcion;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ValidarEliminacion
   Módulo:     Seguridad
   Qué hace:   Control común antes de eliminar: comprueba que el hash de la contraseña de quien
               elimina sea correcto y que el motivo tenga al menos 10 caracteres. Si algo falla se
               detiene todo y no se elimina nada.
   Parámetros: @IdUsuario INT, @Motivo VARCHAR(200), @ContrasenaHash VARBINARY(32)
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Cualquier usuario con sesión
   Errores:    50041, 50042
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ValidarEliminacion
    @IdUsuario INT,
    @Motivo VARCHAR(200),
    @ContrasenaHash VARBINARY(32)
AS
BEGIN
    IF (SELECT COUNT(*) FROM Usuarios
        WHERE IdUsuario = @IdUsuario AND Activo = 1 AND ContrasenaHash = HASHBYTES('SHA2_256', @ContrasenaHash)) = 0
        THROW 50041, 'La contraseña de confirmación no es correcta. No se eliminó nada.', 1;

    IF @Motivo IS NULL OR LEN(@Motivo) < 10
        THROW 50042, 'Escriba el motivo de la eliminación (al menos 10 caracteres). No se eliminó nada.', 1;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_RegistrarDepartamento
   Módulo:     Territorio
   Qué hace:   Agrega un departamento a la tabla Departamentos y devuelve su Id.
   Parámetros: @NombreDepartamento VARCHAR(30), @IdUsuario INT
   Devuelve:   Id Departamento
   Permiso:    Solo el Administrador
   Errores:    50021
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_RegistrarDepartamento
    @NombreDepartamento VARCHAR(30),
    @IdUsuario INT
AS
BEGIN
    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) <> 1
        THROW 50021, 'Solo el Administrador puede realizar esta acción.', 1;

    INSERT INTO Departamentos (NombreDepartamento) VALUES (@NombreDepartamento);

    DECLARE @Id INT = SCOPE_IDENTITY();
    DECLARE @Descripcion VARCHAR(400) = 'Nuevo departamento: ' + @NombreDepartamento;
    SELECT @Id AS 'Id Departamento';
    EXEC sp_AnotarHistorial @IdUsuario, 'Territorio', 'Registro', @Id, @Descripcion;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ObtenerDepartamento
   Módulo:     Territorio
   Qué hace:   Devuelve los datos de un departamento según su Id, para cargarlos en la ventana de
               modificación.
   Parámetros: @IdDepartamento INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ObtenerDepartamento
    @IdDepartamento INT
AS
BEGIN
    SELECT IdDepartamento, NombreDepartamento FROM Departamentos WHERE IdDepartamento = @IdDepartamento;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ModificarDepartamento
   Módulo:     Territorio
   Qué hace:   Modifica los datos de un departamento en la tabla Departamentos.
   Parámetros: @IdDepartamento INT, @NombreDepartamento VARCHAR(30), @IdUsuario INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Solo el Administrador
   Errores:    50021, 50025
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_ModificarDepartamento
    @IdDepartamento INT,
    @NombreDepartamento VARCHAR(30),
    @IdUsuario INT
AS
BEGIN
    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) <> 1
        THROW 50021, 'Solo el Administrador puede realizar esta acción.', 1;
    IF NOT EXISTS (SELECT 1 FROM Departamentos WHERE IdDepartamento = @IdDepartamento)
        THROW 50025, 'El registro que intenta modificar no existe.', 1;

    UPDATE Departamentos SET NombreDepartamento = @NombreDepartamento WHERE IdDepartamento = @IdDepartamento;

    DECLARE @Descripcion VARCHAR(400) = 'Se modificó el departamento: ' + @NombreDepartamento;
    EXEC sp_AnotarHistorial @IdUsuario, 'Territorio', 'Modificación', @IdDepartamento, @Descripcion;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_EliminarDepartamento
   Módulo:     Territorio
   Qué hace:   Elimina un departamento. Antes revisa el permiso, la contraseña (hash) y el motivo
               con sp_ValidarEliminacion, y que no tenga datos relacionados.
   Parámetros: @IdDepartamento INT, @IdUsuario INT, @Motivo VARCHAR(200), @ContrasenaHash
               VARBINARY(32)
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Solo el Administrador
   Errores:    50021, 50026, 50030, 50041, 50042
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_EliminarDepartamento
    @IdDepartamento INT,
    @IdUsuario INT,
    @Motivo VARCHAR(200),
    @ContrasenaHash VARBINARY(32)
AS
BEGIN
    EXEC sp_ValidarEliminacion @IdUsuario, @Motivo, @ContrasenaHash;

    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) <> 1
        THROW 50021, 'Solo el Administrador puede realizar esta acción.', 1;

    DECLARE @Nombre VARCHAR(120) = (SELECT NombreDepartamento FROM Departamentos WHERE IdDepartamento = @IdDepartamento);
    IF @Nombre IS NULL
        THROW 50026, 'El registro que intenta eliminar no existe.', 1;
    IF EXISTS (SELECT 1 FROM Municipios WHERE IdDepartamento = @IdDepartamento)
        THROW 50030, 'No se puede eliminar el departamento porque tiene municipios registrados.', 1;

    DELETE FROM Departamentos WHERE IdDepartamento = @IdDepartamento;

    DECLARE @Descripcion VARCHAR(400) = 'Se eliminó el departamento: ' + @Nombre + '. Motivo: ' + @Motivo;
    EXEC sp_AnotarHistorial @IdUsuario, 'Territorio', 'Eliminación', @IdDepartamento, @Descripcion;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ListarMunicipios
   Módulo:     Territorio
   Qué hace:   Lista los municipios con los datos que muestra la grilla.
   Parámetros: @IdDepartamento INT
   Devuelve:   Id Municipio, Municipio, Departamento
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ListarMunicipios
    @IdDepartamento INT
AS
BEGIN
    SELECT m.IdMunicipio AS 'Id Municipio', m.NombreMunicipio AS 'Municipio', d.NombreDepartamento AS 'Departamento'
    FROM Municipios m
    INNER JOIN Departamentos d ON d.IdDepartamento = m.IdDepartamento
    WHERE @IdDepartamento IS NULL OR m.IdDepartamento = @IdDepartamento
    ORDER BY d.NombreDepartamento, m.NombreMunicipio;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ObtenerMunicipio
   Módulo:     Territorio
   Qué hace:   Devuelve los datos de un municipio según su Id, para cargarlos en la ventana de
               modificación.
   Parámetros: @IdMunicipio INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ObtenerMunicipio
    @IdMunicipio INT
AS
BEGIN
    SELECT IdMunicipio, IdDepartamento, NombreMunicipio FROM Municipios WHERE IdMunicipio = @IdMunicipio;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ModificarMunicipio
   Módulo:     Territorio
   Qué hace:   Modifica los datos de un municipio en la tabla Municipios.
   Parámetros: @IdMunicipio INT, @IdDepartamento INT, @NombreMunicipio VARCHAR(60), @IdUsuario INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Solo el Administrador
   Errores:    50021, 50025
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_ModificarMunicipio
    @IdMunicipio INT,
    @IdDepartamento INT,
    @NombreMunicipio VARCHAR(60),
    @IdUsuario INT
AS
BEGIN
    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) <> 1
        THROW 50021, 'Solo el Administrador puede realizar esta acción.', 1;
    IF NOT EXISTS (SELECT 1 FROM Municipios WHERE IdMunicipio = @IdMunicipio)
        THROW 50025, 'El registro que intenta modificar no existe.', 1;

    UPDATE Municipios
    SET IdDepartamento = @IdDepartamento, NombreMunicipio = @NombreMunicipio
    WHERE IdMunicipio = @IdMunicipio;

    DECLARE @Descripcion VARCHAR(400) = 'Se modificó el municipio: ' + @NombreMunicipio;
    EXEC sp_AnotarHistorial @IdUsuario, 'Territorio', 'Modificación', @IdMunicipio, @Descripcion;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_EliminarMunicipio
   Módulo:     Territorio
   Qué hace:   Elimina un municipio. Antes revisa el permiso, la contraseña (hash) y el motivo con
               sp_ValidarEliminacion, y que no tenga datos relacionados.
   Parámetros: @IdMunicipio INT, @IdUsuario INT, @Motivo VARCHAR(200), @ContrasenaHash VARBINARY(32)
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Solo el Administrador
   Errores:    50021, 50026, 50030, 50041, 50042
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_EliminarMunicipio
    @IdMunicipio INT,
    @IdUsuario INT,
    @Motivo VARCHAR(200),
    @ContrasenaHash VARBINARY(32)
AS
BEGIN
    EXEC sp_ValidarEliminacion @IdUsuario, @Motivo, @ContrasenaHash;

    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) <> 1
        THROW 50021, 'Solo el Administrador puede realizar esta acción.', 1;

    DECLARE @Nombre VARCHAR(120) = (SELECT NombreMunicipio FROM Municipios WHERE IdMunicipio = @IdMunicipio);
    IF @Nombre IS NULL
        THROW 50026, 'El registro que intenta eliminar no existe.', 1;
    IF EXISTS (SELECT 1 FROM Comunidades WHERE IdMunicipio = @IdMunicipio)
        THROW 50030, 'No se puede eliminar el municipio porque tiene comunidades registradas.', 1;
    IF EXISTS (SELECT 1 FROM Sucursales WHERE IdMunicipio = @IdMunicipio)
        THROW 50030, 'No se puede eliminar el municipio porque tiene sucursales registradas.', 1;
    IF EXISTS (SELECT 1 FROM Emergencias WHERE IdMunicipio = @IdMunicipio)
        THROW 50030, 'No se puede eliminar el municipio porque tiene emergencias registradas.', 1;

    DELETE FROM Municipios WHERE IdMunicipio = @IdMunicipio;

    DECLARE @Descripcion VARCHAR(400) = 'Se eliminó el municipio: ' + @Nombre + '. Motivo: ' + @Motivo;
    EXEC sp_AnotarHistorial @IdUsuario, 'Territorio', 'Eliminación', @IdMunicipio, @Descripcion;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ObtenerComunidad
   Módulo:     Territorio
   Qué hace:   Devuelve los datos de una comunidad según su Id, para cargarlos en la ventana de
               modificación.
   Parámetros: @IdComunidad INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ObtenerComunidad
    @IdComunidad INT
AS
BEGIN
    SELECT c.IdComunidad, c.IdMunicipio, m.IdDepartamento, c.NombreComunidad, c.EsRural
    FROM Comunidades c
    INNER JOIN Municipios m ON m.IdMunicipio = c.IdMunicipio
    WHERE c.IdComunidad = @IdComunidad;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ModificarComunidad
   Módulo:     Territorio
   Qué hace:   Modifica los datos de una comunidad en la tabla Comunidades.
   Parámetros: @IdComunidad INT, @IdMunicipio INT, @NombreComunidad VARCHAR(80), @EsRural BIT,
               @IdUsuario INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Solo el Administrador
   Errores:    50021, 50025
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_ModificarComunidad
    @IdComunidad INT,
    @IdMunicipio INT,
    @NombreComunidad VARCHAR(80),
    @EsRural BIT,
    @IdUsuario INT
AS
BEGIN
    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) <> 1
        THROW 50021, 'Solo el Administrador puede realizar esta acción.', 1;
    IF NOT EXISTS (SELECT 1 FROM Comunidades WHERE IdComunidad = @IdComunidad)
        THROW 50025, 'El registro que intenta modificar no existe.', 1;

    UPDATE Comunidades
    SET IdMunicipio = @IdMunicipio, NombreComunidad = @NombreComunidad, EsRural = @EsRural
    WHERE IdComunidad = @IdComunidad;

    DECLARE @Descripcion VARCHAR(400) = 'Se modificó la comunidad: ' + @NombreComunidad;
    EXEC sp_AnotarHistorial @IdUsuario, 'Territorio', 'Modificación', @IdComunidad, @Descripcion;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_EliminarComunidad
   Módulo:     Territorio
   Qué hace:   Elimina una comunidad. Antes revisa el permiso, la contraseña (hash) y el motivo con
               sp_ValidarEliminacion, y que no tenga datos relacionados.
   Parámetros: @IdComunidad INT, @IdUsuario INT, @Motivo VARCHAR(200), @ContrasenaHash VARBINARY(32)
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Solo el Administrador
   Errores:    50021, 50026, 50030, 50041, 50042
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_EliminarComunidad
    @IdComunidad INT,
    @IdUsuario INT,
    @Motivo VARCHAR(200),
    @ContrasenaHash VARBINARY(32)
AS
BEGIN
    EXEC sp_ValidarEliminacion @IdUsuario, @Motivo, @ContrasenaHash;

    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) <> 1
        THROW 50021, 'Solo el Administrador puede realizar esta acción.', 1;

    DECLARE @Nombre VARCHAR(120) = (SELECT NombreComunidad FROM Comunidades WHERE IdComunidad = @IdComunidad);
    IF @Nombre IS NULL
        THROW 50026, 'El registro que intenta eliminar no existe.', 1;
    IF EXISTS (SELECT 1 FROM Familias WHERE IdComunidad = @IdComunidad)
        THROW 50030, 'No se puede eliminar la comunidad porque tiene familias registradas.', 1;
    IF EXISTS (SELECT 1 FROM Instituciones WHERE IdComunidad = @IdComunidad)
        THROW 50030, 'No se puede eliminar la comunidad porque tiene instituciones registradas.', 1;

    DELETE FROM Comunidades WHERE IdComunidad = @IdComunidad;

    DECLARE @Descripcion VARCHAR(400) = 'Se eliminó la comunidad: ' + @Nombre + '. Motivo: ' + @Motivo;
    EXEC sp_AnotarHistorial @IdUsuario, 'Territorio', 'Eliminación', @IdComunidad, @Descripcion;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ListarTodasSucursales
   Módulo:     Territorio
   Qué hace:   Lista todas las sucursales, activas e inactivas, para el módulo Mantenimiento.
   Parámetros: Ninguno
   Devuelve:   Id Sucursal, Sucursal, Municipio, Departamento, Dirección, Referencia, Teléfono y 2
               columnas más
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ListarTodasSucursales
AS
BEGIN
    SELECT s.IdSucursal AS 'Id Sucursal', s.NombreSucursal AS 'Sucursal', m.NombreMunicipio AS 'Municipio',
           d.NombreDepartamento AS 'Departamento', dbo.fn_DireccionSucursal(s.IdSucursal) AS 'Dirección',
           s.ReferenciaDireccion AS 'Referencia', s.Telefono AS 'Teléfono',
           s.Activo AS 'Activa', s.FechaApertura AS 'Fecha de Apertura'
    FROM Sucursales s
    INNER JOIN Municipios m ON m.IdMunicipio = s.IdMunicipio
    INNER JOIN Departamentos d ON d.IdDepartamento = m.IdDepartamento
    ORDER BY d.NombreDepartamento, s.NombreSucursal;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ObtenerSucursal
   Módulo:     Territorio
   Qué hace:   Devuelve los datos de una sucursal según su Id, para cargarlos en la ventana de
               modificación.
   Parámetros: @IdSucursal INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ObtenerSucursal
    @IdSucursal INT
AS
BEGIN
    SELECT s.IdSucursal, s.IdMunicipio, m.IdDepartamento, s.NombreSucursal,
           s.Zona, s.Calle, s.NumeroPuerta, s.TipoInmueble, s.NombreEdificio, s.Piso, s.NumeroDepartamento,
           s.ReferenciaDireccion, s.Telefono, s.Activo
    FROM Sucursales s
    INNER JOIN Municipios m ON m.IdMunicipio = s.IdMunicipio
    WHERE s.IdSucursal = @IdSucursal;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ModificarSucursal
   Módulo:     Territorio
   Qué hace:   Modifica los datos de una sucursal en la tabla Sucursales. Antes revisa la dirección
               con sp_ValidarDireccion.
   Parámetros: @IdSucursal INT, @IdMunicipio INT, @NombreSucursal VARCHAR(80), @Zona VARCHAR(60),
               @Calle VARCHAR(80), @NumeroPuerta VARCHAR(10), @TipoInmueble VARCHAR(15),
               @NombreEdificio VARCHAR(60), @Piso VARCHAR(10), @NumeroDepartamento VARCHAR(10),
               @ReferenciaDireccion VARCHAR(150), @Telefono VARCHAR(8), @Activo BIT, @IdUsuario INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Solo el Administrador
   Errores:    50021, 50025, 50031
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_ModificarSucursal
    @IdSucursal INT,
    @IdMunicipio INT,
    @NombreSucursal VARCHAR(80),
    @Zona VARCHAR(60),
    @Calle VARCHAR(80),
    @NumeroPuerta VARCHAR(10),
    @TipoInmueble VARCHAR(15),
    @NombreEdificio VARCHAR(60),
    @Piso VARCHAR(10),
    @NumeroDepartamento VARCHAR(10),
    @ReferenciaDireccion VARCHAR(150),
    @Telefono VARCHAR(8),
    @Activo BIT,
    @IdUsuario INT
AS
BEGIN
    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) <> 1
        THROW 50021, 'Solo el Administrador puede realizar esta acción.', 1;
    IF NOT EXISTS (SELECT 1 FROM Sucursales WHERE IdSucursal = @IdSucursal)
        THROW 50025, 'El registro que intenta modificar no existe.', 1;
    IF @Activo = 0 AND @IdSucursal = (SELECT IdSucursal FROM Usuarios WHERE IdUsuario = @IdUsuario)
        THROW 50031, 'No puede desactivar la sucursal a la que usted pertenece.', 1;

    EXEC sp_ValidarDireccion @Zona, @Calle, @NumeroPuerta, @TipoInmueble, @NombreEdificio, @Piso, @NumeroDepartamento;

    UPDATE Sucursales
    SET IdMunicipio = @IdMunicipio, NombreSucursal = @NombreSucursal,
        Zona = @Zona, Calle = @Calle, NumeroPuerta = @NumeroPuerta, TipoInmueble = @TipoInmueble,
        NombreEdificio = @NombreEdificio, Piso = @Piso, NumeroDepartamento = @NumeroDepartamento,
        ReferenciaDireccion = @ReferenciaDireccion,
        Telefono = @Telefono, Activo = @Activo
    WHERE IdSucursal = @IdSucursal;

    DECLARE @Descripcion VARCHAR(400) = 'Se modificó la sucursal: ' + @NombreSucursal;
    EXEC sp_AnotarHistorial @IdUsuario, 'Territorio', 'Modificación', @IdSucursal, @Descripcion;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_EliminarSucursal
   Módulo:     Territorio
   Qué hace:   Elimina una sucursal. Antes revisa el permiso, la contraseña (hash) y el motivo con
               sp_ValidarEliminacion, y que no tenga datos relacionados. Si la sucursal ya tiene
               movimientos no se borra: queda desactivada (baja lógica).
   Parámetros: @IdSucursal INT, @IdUsuario INT, @Motivo VARCHAR(200), @ContrasenaHash VARBINARY(32)
   Devuelve:   Resultado
   Permiso:    Solo el Administrador
   Errores:    50021, 50026, 50031, 50041, 50042
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_EliminarSucursal
    @IdSucursal INT,
    @IdUsuario INT,
    @Motivo VARCHAR(200),
    @ContrasenaHash VARBINARY(32)
AS
BEGIN
    EXEC sp_ValidarEliminacion @IdUsuario, @Motivo, @ContrasenaHash;

    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) <> 1
        THROW 50021, 'Solo el Administrador puede realizar esta acción.', 1;

    DECLARE @Nombre VARCHAR(120) = (SELECT NombreSucursal FROM Sucursales WHERE IdSucursal = @IdSucursal);
    IF @Nombre IS NULL
        THROW 50026, 'El registro que intenta eliminar no existe.', 1;
    IF @IdSucursal = (SELECT IdSucursal FROM Usuarios WHERE IdUsuario = @IdUsuario)
        THROW 50031, 'No puede eliminar la sucursal a la que usted pertenece.', 1;

    DECLARE @Descripcion VARCHAR(400);

    IF EXISTS (SELECT 1 FROM Usuarios WHERE IdSucursal = @IdSucursal)
       OR EXISTS (SELECT 1 FROM Campanas WHERE IdSucursal = @IdSucursal)
       OR EXISTS (SELECT 1 FROM Donaciones WHERE IdSucursal = @IdSucursal)
       OR EXISTS (SELECT 1 FROM Bajas WHERE IdSucursal = @IdSucursal)
       OR EXISTS (SELECT 1 FROM Entregas WHERE IdSucursal = @IdSucursal)
       OR EXISTS (SELECT 1 FROM Transferencias WHERE IdSucursalOrigen = @IdSucursal OR IdSucursalDestino = @IdSucursal)
       OR EXISTS (SELECT 1 FROM Historial WHERE IdSucursal = @IdSucursal)
    BEGIN
        UPDATE Sucursales SET Activo = 0 WHERE IdSucursal = @IdSucursal;
        SET @Descripcion = 'Se desactivó la sucursal (tiene movimientos): ' + @Nombre + '. Motivo: ' + @Motivo;
        SELECT 'La sucursal tiene movimientos registrados, por eso no se borró: quedó desactivada.' AS 'Resultado';
    END
    ELSE
    BEGIN
        DELETE FROM Sucursales WHERE IdSucursal = @IdSucursal;
        SET @Descripcion = 'Se eliminó la sucursal: ' + @Nombre + '. Motivo: ' + @Motivo;
        SELECT 'La sucursal fue eliminada.' AS 'Resultado';
    END

    EXEC sp_AnotarHistorial @IdUsuario, 'Territorio', 'Eliminación', @IdSucursal, @Descripcion;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_RegistrarRol
   Módulo:     Seguridad
   Qué hace:   Agrega un rol a la tabla Roles y devuelve su Id.
   Parámetros: @NombreRol VARCHAR(30), @NivelJerarquico INT, @Descripcion VARCHAR(250), @IdUsuario
               INT
   Devuelve:   Id Rol
   Permiso:    Solo el Administrador
   Errores:    50021
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_RegistrarRol
    @NombreRol VARCHAR(30),
    @NivelJerarquico INT,
    @Descripcion VARCHAR(250),
    @IdUsuario INT
AS
BEGIN
    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) <> 1
        THROW 50021, 'Solo el Administrador puede realizar esta acción.', 1;

    INSERT INTO Roles (NombreRol, NivelJerarquico, Descripcion) VALUES (@NombreRol, @NivelJerarquico, @Descripcion);

    DECLARE @Id INT = SCOPE_IDENTITY();
    DECLARE @Texto VARCHAR(400) = 'Nuevo rol: ' + @NombreRol;
    SELECT @Id AS 'Id Rol';
    EXEC sp_AnotarHistorial @IdUsuario, 'Seguridad', 'Registro', @Id, @Texto;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ObtenerRol
   Módulo:     Seguridad
   Qué hace:   Devuelve los datos de un rol según su Id, para cargarlos en la ventana de
               modificación.
   Parámetros: @IdRol INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ObtenerRol
    @IdRol INT
AS
BEGIN
    SELECT IdRol, NombreRol, NivelJerarquico, Descripcion FROM Roles WHERE IdRol = @IdRol;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ModificarRol
   Módulo:     Seguridad
   Qué hace:   Modifica los datos de un rol en la tabla Roles.
   Parámetros: @IdRol INT, @NombreRol VARCHAR(30), @NivelJerarquico INT, @Descripcion VARCHAR(250),
               @IdUsuario INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Solo el Administrador
   Errores:    50021, 50025, 50032
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_ModificarRol
    @IdRol INT,
    @NombreRol VARCHAR(30),
    @NivelJerarquico INT,
    @Descripcion VARCHAR(250),
    @IdUsuario INT
AS
BEGIN
    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) <> 1
        THROW 50021, 'Solo el Administrador puede realizar esta acción.', 1;
    IF NOT EXISTS (SELECT 1 FROM Roles WHERE IdRol = @IdRol)
        THROW 50025, 'El registro que intenta modificar no existe.', 1;
    IF @IdRol = (SELECT IdRol FROM Usuarios WHERE IdUsuario = @IdUsuario) AND @NivelJerarquico <> 1
        THROW 50032, 'No puede cambiar el nivel jerárquico de su propio rol de Administrador.', 1;

    UPDATE Roles
    SET NombreRol = @NombreRol, NivelJerarquico = @NivelJerarquico, Descripcion = @Descripcion
    WHERE IdRol = @IdRol;

    DECLARE @Texto VARCHAR(400) = 'Se modificó el rol: ' + @NombreRol;
    EXEC sp_AnotarHistorial @IdUsuario, 'Seguridad', 'Modificación', @IdRol, @Texto;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_EliminarRol
   Módulo:     Seguridad
   Qué hace:   Elimina un rol. Antes revisa el permiso, la contraseña (hash) y el motivo con
               sp_ValidarEliminacion, y que no tenga datos relacionados.
   Parámetros: @IdRol INT, @IdUsuario INT, @Motivo VARCHAR(200), @ContrasenaHash VARBINARY(32)
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Solo el Administrador
   Errores:    50021, 50026, 50030, 50041, 50042
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_EliminarRol
    @IdRol INT,
    @IdUsuario INT,
    @Motivo VARCHAR(200),
    @ContrasenaHash VARBINARY(32)
AS
BEGIN
    EXEC sp_ValidarEliminacion @IdUsuario, @Motivo, @ContrasenaHash;

    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) <> 1
        THROW 50021, 'Solo el Administrador puede realizar esta acción.', 1;

    DECLARE @Nombre VARCHAR(120) = (SELECT NombreRol FROM Roles WHERE IdRol = @IdRol);
    IF @Nombre IS NULL
        THROW 50026, 'El registro que intenta eliminar no existe.', 1;
    IF EXISTS (SELECT 1 FROM Usuarios WHERE IdRol = @IdRol)
        THROW 50030, 'No se puede eliminar el rol porque hay usuarios que lo tienen asignado.', 1;

    DELETE FROM Roles WHERE IdRol = @IdRol;

    DECLARE @Texto VARCHAR(400) = 'Se eliminó el rol: ' + @Nombre + '. Motivo: ' + @Motivo;
    EXEC sp_AnotarHistorial @IdUsuario, 'Seguridad', 'Eliminación', @IdRol, @Texto;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ListarUsuarios
   Módulo:     Seguridad
   Qué hace:   Lista los usuarios con los datos que muestra la grilla.
   Parámetros: Ninguno
   Devuelve:   Id Usuario, Usuario, Nombre Completo, Rol, Sucursal, Activo, Fecha de Creación y 2
               columnas más
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ListarUsuarios
AS
BEGIN
    SELECT u.IdUsuario AS 'Id Usuario', u.NombreUsuario AS 'Usuario', u.Nombres + ' ' + u.Apellidos AS 'Nombre Completo',
           r.NombreRol AS 'Rol', s.NombreSucursal AS 'Sucursal', u.Activo AS 'Activo', u.FechaCreacion AS 'Fecha de Creación',
           u.UltimoIngreso AS 'Último Ingreso', u.BloqueadoHasta AS 'Bloqueado Hasta'
    FROM Usuarios u
    INNER JOIN Roles r ON r.IdRol = u.IdRol
    INNER JOIN Sucursales s ON s.IdSucursal = u.IdSucursal
    ORDER BY r.NivelJerarquico, u.NombreUsuario;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ObtenerUsuario
   Módulo:     Seguridad
   Qué hace:   Devuelve los datos de un usuario según su Id, para cargarlos en la ventana de
               modificación.
   Parámetros: @IdUsuario INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ObtenerUsuario
    @IdUsuario INT
AS
BEGIN
    SELECT IdUsuario, IdRol, IdSucursal, NombreUsuario, Nombres, Apellidos, Activo
    FROM Usuarios
    WHERE IdUsuario = @IdUsuario;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ModificarUsuario
   Módulo:     Seguridad
   Qué hace:   Modifica los datos de un usuario en la tabla Usuarios.
   Parámetros: @IdUsuario INT, @IdRol INT, @IdSucursal INT, @NombreUsuario VARCHAR(30), @Nombres
               VARCHAR(60), @Apellidos VARCHAR(80), @Activo BIT, @IdUsuarioAdmin INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Solo el Administrador
   Errores:    50021, 50025, 50033, 50056
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_ModificarUsuario
    @IdUsuario INT,
    @IdRol INT,
    @IdSucursal INT,
    @NombreUsuario VARCHAR(30),
    @Nombres VARCHAR(60),
    @Apellidos VARCHAR(80),
    @Activo BIT,
    @IdUsuarioAdmin INT
AS
BEGIN
    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuarioAdmin), 99) <> 1
        THROW 50021, 'Solo el Administrador puede realizar esta acción.', 1;
    IF NOT EXISTS (SELECT 1 FROM Usuarios WHERE IdUsuario = @IdUsuario)
        THROW 50025, 'El registro que intenta modificar no existe.', 1;
    IF @IdUsuario = @IdUsuarioAdmin
       AND (@Activo = 0 OR @IdRol <> (SELECT IdRol FROM Usuarios WHERE IdUsuario = @IdUsuario))
        THROW 50033, 'No puede desactivar su propio usuario ni cambiar su propio rol.', 1;
    IF dbo.fn_NombreUsuarioProhibido(@NombreUsuario) = 1
        THROW 50056, 'Ese nombre de usuario no está permitido porque es muy fácil de adivinar (por ejemplo admin o root).', 1;

    UPDATE Usuarios
    SET IdRol = @IdRol, IdSucursal = @IdSucursal, NombreUsuario = @NombreUsuario,
        Nombres = @Nombres, Apellidos = @Apellidos, Activo = @Activo
    WHERE IdUsuario = @IdUsuario;

    DECLARE @Descripcion VARCHAR(400) = 'Se modificó el usuario: ' + @NombreUsuario;
    EXEC sp_AnotarHistorial @IdUsuarioAdmin, 'Seguridad', 'Modificación', @IdUsuario, @Descripcion;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_CambiarContrasena
   Módulo:     Seguridad
   Qué hace:   Guarda la sal y el hash de una contraseña nueva. Si el usuario cambia la suya debe
               enviar el hash de la actual; si el Administrador la cambia a otro usuario, queda como
               temporal y deberá cambiarse al ingresar.
   Parámetros: @IdUsuario INT, @ContrasenaSal VARBINARY(16), @ContrasenaHash VARBINARY(32),
               @Iteraciones INT, @IdUsuarioAdmin INT, @ContrasenaActualHash VARBINARY(32)
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    El propio usuario, o el Administrador para otro usuario
   Errores:    50001, 50021, 50025, 50057
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_CambiarContrasena
    @IdUsuario INT,
    @ContrasenaSal VARBINARY(16),
    @ContrasenaHash VARBINARY(32),
    @Iteraciones INT,
    @IdUsuarioAdmin INT,
    @ContrasenaActualHash VARBINARY(32) = NULL
AS
BEGIN
    IF @IdUsuario <> @IdUsuarioAdmin AND ISNULL(dbo.fn_NivelUsuario(@IdUsuarioAdmin), 99) <> 1
        THROW 50021, 'Solo el Administrador puede realizar esta acción.', 1;
    IF NOT EXISTS (SELECT 1 FROM Usuarios WHERE IdUsuario = @IdUsuario)
        THROW 50025, 'El registro que intenta modificar no existe.', 1;
    IF DATALENGTH(@ContrasenaSal) <> 16 OR DATALENGTH(@ContrasenaHash) <> 32 OR ISNULL(@Iteraciones, 0) < 100000
        THROW 50001, 'La contraseña no llegó en el formato seguro que exige el sistema.', 1;
    IF @IdUsuario = @IdUsuarioAdmin
       AND NOT EXISTS (SELECT 1 FROM Usuarios
                       WHERE IdUsuario = @IdUsuario AND ContrasenaHash = HASHBYTES('SHA2_256', @ContrasenaActualHash))
        THROW 50057, 'La contraseña actual no es correcta.', 1;

    DECLARE @DebeCambiar BIT = 1;
    IF @IdUsuario = @IdUsuarioAdmin
        SET @DebeCambiar = 0;

    UPDATE Usuarios
    SET ContrasenaHash = HASHBYTES('SHA2_256', @ContrasenaHash), ContrasenaSal = @ContrasenaSal, Iteraciones = @Iteraciones,
        DebeCambiarContrasena = @DebeCambiar, FechaCambioContrasena = SYSDATETIME(), IntentosFallidos = 0, BloqueadoHasta = NULL
    WHERE IdUsuario = @IdUsuario;

    IF @IdUsuario = @IdUsuarioAdmin
        EXEC sp_AnotarHistorial @IdUsuarioAdmin, 'Seguridad', 'Modificación', @IdUsuario, 'El usuario cambió su propia contraseña';
    ELSE
        EXEC sp_AnotarHistorial @IdUsuarioAdmin, 'Seguridad', 'Modificación', @IdUsuario, 'El Administrador asignó una contraseña temporal a un usuario';
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_DesbloquearUsuario
   Módulo:     Seguridad
   Qué hace:   Quita el bloqueo por intentos fallidos de una cuenta antes de que pasen los minutos
               de espera.
   Parámetros: @IdUsuario INT, @IdUsuarioAdmin INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Solo el Administrador
   Errores:    50021, 50025
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_DesbloquearUsuario
    @IdUsuario INT,
    @IdUsuarioAdmin INT
AS
BEGIN
    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuarioAdmin), 99) <> 1
        THROW 50021, 'Solo el Administrador puede realizar esta acción.', 1;
    IF NOT EXISTS (SELECT 1 FROM Usuarios WHERE IdUsuario = @IdUsuario)
        THROW 50025, 'El registro que intenta modificar no existe.', 1;

    UPDATE Usuarios SET IntentosFallidos = 0, BloqueadoHasta = NULL WHERE IdUsuario = @IdUsuario;

    EXEC sp_AnotarHistorial @IdUsuarioAdmin, 'Seguridad', 'Desbloqueo', @IdUsuario, 'El Administrador desbloqueó la cuenta de un usuario';
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_EliminarUsuario
   Módulo:     Seguridad
   Qué hace:   Elimina un usuario. Antes revisa el permiso, la contraseña (hash) y el motivo con
               sp_ValidarEliminacion, y que no tenga datos relacionados. Si el usuario ya registró
               algo no se borra: queda desactivado (baja lógica).
   Parámetros: @IdUsuario INT, @IdUsuarioAdmin INT, @Motivo VARCHAR(200), @ContrasenaHash
               VARBINARY(32)
   Devuelve:   Resultado
   Permiso:    Solo el Administrador
   Errores:    50021, 50026, 50033, 50041, 50042
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_EliminarUsuario
    @IdUsuario INT,
    @IdUsuarioAdmin INT,
    @Motivo VARCHAR(200),
    @ContrasenaHash VARBINARY(32)
AS
BEGIN
    EXEC sp_ValidarEliminacion @IdUsuarioAdmin, @Motivo, @ContrasenaHash;

    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuarioAdmin), 99) <> 1
        THROW 50021, 'Solo el Administrador puede realizar esta acción.', 1;

    DECLARE @Nombre VARCHAR(120) = (SELECT NombreUsuario FROM Usuarios WHERE IdUsuario = @IdUsuario);
    IF @Nombre IS NULL
        THROW 50026, 'El registro que intenta eliminar no existe.', 1;
    IF @IdUsuario = @IdUsuarioAdmin
        THROW 50033, 'No puede eliminar su propio usuario.', 1;

    DECLARE @Descripcion VARCHAR(400);

    IF EXISTS (SELECT 1 FROM Historial WHERE IdUsuario = @IdUsuario)
       OR EXISTS (SELECT 1 FROM Familias WHERE IdUsuarioRegistro = @IdUsuario)
       OR EXISTS (SELECT 1 FROM Donaciones WHERE IdUsuario = @IdUsuario)
       OR EXISTS (SELECT 1 FROM Bajas WHERE IdUsuario = @IdUsuario)
       OR EXISTS (SELECT 1 FROM Entregas WHERE IdUsuario = @IdUsuario)
       OR EXISTS (SELECT 1 FROM Transferencias
                  WHERE IdUsuarioSolicita = @IdUsuario OR IdUsuarioResponde = @IdUsuario OR IdUsuarioRecibe = @IdUsuario)
    BEGIN
        UPDATE Usuarios SET Activo = 0 WHERE IdUsuario = @IdUsuario;
        SET @Descripcion = 'Se desactivó el usuario (tiene actividad registrada): ' + @Nombre + '. Motivo: ' + @Motivo;
        SELECT 'El usuario tiene actividad registrada, por eso no se borró: quedó desactivado y ya no puede ingresar.' AS 'Resultado';
    END
    ELSE
    BEGIN
        DELETE FROM Usuarios WHERE IdUsuario = @IdUsuario;
        SET @Descripcion = 'Se eliminó el usuario: ' + @Nombre + '. Motivo: ' + @Motivo;
        SELECT 'El usuario fue eliminado.' AS 'Resultado';
    END

    EXEC sp_AnotarHistorial @IdUsuarioAdmin, 'Seguridad', 'Eliminación', @IdUsuario, @Descripcion;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_RegistrarNivelPrioridad
   Módulo:     Familias
   Qué hace:   Agrega un nivel de prioridad a la tabla NivelesPrioridad y devuelve su Id.
   Parámetros: @NombreNivel VARCHAR(20), @PuntajeMinimo INT, @PuntajeMaximo INT, @IdUsuario INT
   Devuelve:   Id Nivel
   Permiso:    Solo el Administrador
   Errores:    50021, 50034
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_RegistrarNivelPrioridad
    @NombreNivel VARCHAR(20),
    @PuntajeMinimo INT,
    @PuntajeMaximo INT,
    @IdUsuario INT
AS
BEGIN
    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) <> 1
        THROW 50021, 'Solo el Administrador puede realizar esta acción.', 1;
    IF EXISTS (SELECT 1 FROM NivelesPrioridad WHERE @PuntajeMinimo <= PuntajeMaximo AND @PuntajeMaximo >= PuntajeMinimo)
        THROW 50034, 'El rango de puntaje se cruza con el de otro nivel de prioridad.', 1;

    INSERT INTO NivelesPrioridad (NombreNivel, PuntajeMinimo, PuntajeMaximo)
    VALUES (@NombreNivel, @PuntajeMinimo, @PuntajeMaximo);

    DECLARE @Id INT = SCOPE_IDENTITY();
    DECLARE @Descripcion VARCHAR(400) = 'Nuevo nivel de prioridad: ' + @NombreNivel;
    SELECT @Id AS 'Id Nivel';
    EXEC sp_AnotarHistorial @IdUsuario, 'Familias', 'Registro', @Id, @Descripcion;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ObtenerNivelPrioridad
   Módulo:     Familias
   Qué hace:   Devuelve los datos de un nivel de prioridad según su Id, para cargarlos en la ventana
               de modificación.
   Parámetros: @IdNivel INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ObtenerNivelPrioridad
    @IdNivel INT
AS
BEGIN
    SELECT IdNivel, NombreNivel, PuntajeMinimo, PuntajeMaximo FROM NivelesPrioridad WHERE IdNivel = @IdNivel;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ModificarNivelPrioridad
   Módulo:     Familias
   Qué hace:   Modifica los datos de un nivel de prioridad en la tabla NivelesPrioridad.
   Parámetros: @IdNivel INT, @NombreNivel VARCHAR(20), @PuntajeMinimo INT, @PuntajeMaximo INT,
               @IdUsuario INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Solo el Administrador
   Errores:    50021, 50025, 50034
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_ModificarNivelPrioridad
    @IdNivel INT,
    @NombreNivel VARCHAR(20),
    @PuntajeMinimo INT,
    @PuntajeMaximo INT,
    @IdUsuario INT
AS
BEGIN
    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) <> 1
        THROW 50021, 'Solo el Administrador puede realizar esta acción.', 1;
    IF NOT EXISTS (SELECT 1 FROM NivelesPrioridad WHERE IdNivel = @IdNivel)
        THROW 50025, 'El registro que intenta modificar no existe.', 1;
    IF EXISTS (SELECT 1 FROM NivelesPrioridad
               WHERE IdNivel <> @IdNivel AND @PuntajeMinimo <= PuntajeMaximo AND @PuntajeMaximo >= PuntajeMinimo)
        THROW 50034, 'El rango de puntaje se cruza con el de otro nivel de prioridad.', 1;

    UPDATE NivelesPrioridad
    SET NombreNivel = @NombreNivel, PuntajeMinimo = @PuntajeMinimo, PuntajeMaximo = @PuntajeMaximo
    WHERE IdNivel = @IdNivel;

    DECLARE @Descripcion VARCHAR(400) = 'Se modificó el nivel de prioridad: ' + @NombreNivel;
    EXEC sp_AnotarHistorial @IdUsuario, 'Familias', 'Modificación', @IdNivel, @Descripcion;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_EliminarNivelPrioridad
   Módulo:     Familias
   Qué hace:   Elimina un nivel de prioridad. Antes revisa el permiso, la contraseña (hash) y el
               motivo con sp_ValidarEliminacion, y que no tenga datos relacionados.
   Parámetros: @IdNivel INT, @IdUsuario INT, @Motivo VARCHAR(200), @ContrasenaHash VARBINARY(32)
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Solo el Administrador
   Errores:    50021, 50026, 50030, 50041, 50042
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_EliminarNivelPrioridad
    @IdNivel INT,
    @IdUsuario INT,
    @Motivo VARCHAR(200),
    @ContrasenaHash VARBINARY(32)
AS
BEGIN
    EXEC sp_ValidarEliminacion @IdUsuario, @Motivo, @ContrasenaHash;

    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) <> 1
        THROW 50021, 'Solo el Administrador puede realizar esta acción.', 1;

    DECLARE @Nombre VARCHAR(120) = (SELECT NombreNivel FROM NivelesPrioridad WHERE IdNivel = @IdNivel);
    IF @Nombre IS NULL
        THROW 50026, 'El registro que intenta eliminar no existe.', 1;
    IF EXISTS (SELECT 1 FROM Familias WHERE IdNivelAjustado = @IdNivel)
        THROW 50030, 'No se puede eliminar el nivel porque hay familias con esta prioridad ajustada manualmente.', 1;

    DELETE FROM NivelesPrioridad WHERE IdNivel = @IdNivel;

    DECLARE @Descripcion VARCHAR(400) = 'Se eliminó el nivel de prioridad: ' + @Nombre + '. Motivo: ' + @Motivo;
    EXEC sp_AnotarHistorial @IdUsuario, 'Familias', 'Eliminación', @IdNivel, @Descripcion;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ListarFamilias
   Módulo:     Familias
   Qué hace:   Lista las familias con los datos que muestra la grilla.
   Parámetros: @IdDepartamento INT
   Devuelve:   Id Familia, Jefe de Hogar, Comunidad, Dirección, Referencia, Teléfono, Integrantes y
               2 columnas más
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ListarFamilias
    @IdDepartamento INT
AS
BEGIN
    SELECT f.IdFamilia AS 'Id Familia', ISNULL(j.Nombres + ' ' + j.Apellidos, 'Sin jefe de hogar') AS 'Jefe de Hogar',
           c.NombreComunidad AS 'Comunidad', dbo.fn_DireccionCompleta(f.Zona, f.Calle, f.NumeroPuerta, f.TipoInmueble, f.NombreEdificio, f.Piso, f.NumeroDepartamento) AS 'Dirección',
           f.ReferenciaDireccion AS 'Referencia', f.Telefono AS 'Teléfono',
           (SELECT COUNT(*) FROM Integrantes i WHERE i.IdFamilia = f.IdFamilia) AS 'Integrantes',
           np.NombreNivel AS 'Prioridad', f.FechaRegistro AS 'Fecha de Registro'
    FROM Familias f
    INNER JOIN Comunidades c ON c.IdComunidad = f.IdComunidad
    INNER JOIN dbo.fn_PrioridadFamilias() p ON p.IdFamilia = f.IdFamilia
    LEFT JOIN NivelesPrioridad np ON np.IdNivel = p.[Id Nivel]
    LEFT JOIN Integrantes j ON j.IdFamilia = f.IdFamilia AND j.EsJefeHogar = 1
    WHERE @IdDepartamento IS NULL OR p.IdDepartamento = @IdDepartamento
    ORDER BY f.IdFamilia
    OPTION (RECOMPILE);
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ObtenerFamilia
   Módulo:     Familias
   Qué hace:   Devuelve los datos de una familia según su Id, para cargarlos en la ventana de
               modificación.
   Parámetros: @IdFamilia INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ObtenerFamilia
    @IdFamilia INT
AS
BEGIN
    SELECT f.IdFamilia, f.IdComunidad, c.IdMunicipio,
           f.Zona, f.Calle, f.NumeroPuerta, f.TipoInmueble, f.NombreEdificio, f.Piso, f.NumeroDepartamento,
           f.ReferenciaDireccion, f.Telefono, f.IdNivelAjustado, f.MotivoAjuste
    FROM Familias f
    INNER JOIN Comunidades c ON c.IdComunidad = f.IdComunidad
    WHERE f.IdFamilia = @IdFamilia;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ModificarFamilia
   Módulo:     Familias
   Qué hace:   Modifica los datos de una familia en la tabla Familias. Antes revisa la dirección con
               sp_ValidarDireccionFamilia.
   Parámetros: @IdFamilia INT, @IdComunidad INT, @Zona VARCHAR(60), @Calle VARCHAR(80),
               @NumeroPuerta VARCHAR(10), @TipoInmueble VARCHAR(15), @NombreEdificio VARCHAR(60),
               @Piso VARCHAR(10), @NumeroDepartamento VARCHAR(10), @ReferenciaDireccion
               VARCHAR(150), @Telefono VARCHAR(8), @IdUsuario INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Cualquier usuario con sesión
   Errores:    50025
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_ModificarFamilia
    @IdFamilia INT,
    @IdComunidad INT,
    @Zona VARCHAR(60),
    @Calle VARCHAR(80),
    @NumeroPuerta VARCHAR(10),
    @TipoInmueble VARCHAR(15),
    @NombreEdificio VARCHAR(60),
    @Piso VARCHAR(10),
    @NumeroDepartamento VARCHAR(10),
    @ReferenciaDireccion VARCHAR(150),
    @Telefono VARCHAR(8),
    @IdUsuario INT
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM Familias WHERE IdFamilia = @IdFamilia)
        THROW 50025, 'El registro que intenta modificar no existe.', 1;

    EXEC sp_ValidarDireccionFamilia @Zona, @Calle, @NumeroPuerta, @TipoInmueble, @NombreEdificio, @Piso, @NumeroDepartamento;

    UPDATE Familias
    SET IdComunidad = @IdComunidad,
        Zona = @Zona, Calle = @Calle, NumeroPuerta = @NumeroPuerta, TipoInmueble = @TipoInmueble,
        NombreEdificio = @NombreEdificio, Piso = @Piso, NumeroDepartamento = @NumeroDepartamento,
        ReferenciaDireccion = @ReferenciaDireccion,
        Telefono = @Telefono
    WHERE IdFamilia = @IdFamilia;

    EXEC sp_AnotarHistorial @IdUsuario, 'Familias', 'Modificación', @IdFamilia, 'Se modificaron los datos de la familia';
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_EliminarFamilia
   Módulo:     Familias
   Qué hace:   Elimina una familia. Antes revisa el permiso, la contraseña (hash) y el motivo con
               sp_ValidarEliminacion, y que no tenga datos relacionados. Elimina también sus
               integrantes. No se permite si la familia ya recibió entregas.
   Parámetros: @IdFamilia INT, @IdUsuario INT, @Motivo VARCHAR(200), @ContrasenaHash VARBINARY(32)
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Supervisor o Administrador
   Errores:    50022, 50026, 50030, 50041, 50042
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_EliminarFamilia
    @IdFamilia INT,
    @IdUsuario INT,
    @Motivo VARCHAR(200),
    @ContrasenaHash VARBINARY(32)
AS
BEGIN
    EXEC sp_ValidarEliminacion @IdUsuario, @Motivo, @ContrasenaHash;

    SET XACT_ABORT ON;

    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) > 2
        THROW 50022, 'Esta acción solo la puede realizar un Supervisor o el Administrador.', 1;
    IF NOT EXISTS (SELECT 1 FROM Familias WHERE IdFamilia = @IdFamilia)
        THROW 50026, 'El registro que intenta eliminar no existe.', 1;
    IF EXISTS (SELECT 1 FROM Entregas WHERE IdFamilia = @IdFamilia)
        THROW 50030, 'No se puede eliminar la familia porque ya tiene entregas de ayuda registradas.', 1;

    BEGIN TRANSACTION;
        DELETE FROM Integrantes WHERE IdFamilia = @IdFamilia;
        DELETE FROM Familias WHERE IdFamilia = @IdFamilia;
    COMMIT TRANSACTION;

    DECLARE @Descripcion VARCHAR(400) = 'Se eliminó la familia y sus integrantes. Motivo: ' + @Motivo;
    EXEC sp_AnotarHistorial @IdUsuario, 'Familias', 'Eliminación', @IdFamilia, @Descripcion;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ObtenerIntegrante
   Módulo:     Familias
   Qué hace:   Devuelve los datos de un integrante de una familia según su Id, para cargarlos en la
               ventana de modificación.
   Parámetros: @IdIntegrante INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ObtenerIntegrante
    @IdIntegrante INT
AS
BEGIN
    SELECT IdIntegrante, IdFamilia, Nombres, Apellidos, Documento, FechaNacimiento, Sexo,
           EsJefeHogar, TieneEnfermedad, TieneDiscapacidad
    FROM Integrantes
    WHERE IdIntegrante = @IdIntegrante;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ModificarIntegrante
   Módulo:     Familias
   Qué hace:   Modifica los datos de un integrante de una familia en la tabla Integrantes.
   Parámetros: @IdIntegrante INT, @Nombres VARCHAR(60), @Apellidos VARCHAR(80), @Documento
               VARCHAR(20), @FechaNacimiento DATE, @Sexo CHAR(1), @EsJefeHogar BIT, @TieneEnfermedad
               BIT, @TieneDiscapacidad BIT, @IdUsuario INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Cualquier usuario con sesión
   Errores:    50002, 50025
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_ModificarIntegrante
    @IdIntegrante INT,
    @Nombres VARCHAR(60),
    @Apellidos VARCHAR(80),
    @Documento VARCHAR(20),
    @FechaNacimiento DATE,
    @Sexo CHAR(1),
    @EsJefeHogar BIT,
    @TieneEnfermedad BIT,
    @TieneDiscapacidad BIT,
    @IdUsuario INT
AS
BEGIN
    DECLARE @IdFamilia INT = (SELECT IdFamilia FROM Integrantes WHERE IdIntegrante = @IdIntegrante);
    IF @IdFamilia IS NULL
        THROW 50025, 'El registro que intenta modificar no existe.', 1;
    IF @EsJefeHogar = 1
       AND EXISTS (SELECT 1 FROM Integrantes WHERE IdFamilia = @IdFamilia AND EsJefeHogar = 1 AND IdIntegrante <> @IdIntegrante)
        THROW 50002, 'Esta familia ya tiene un jefe de hogar registrado.', 1;

    UPDATE Integrantes
    SET Nombres = @Nombres, Apellidos = @Apellidos, Documento = @Documento, FechaNacimiento = @FechaNacimiento,
        Sexo = @Sexo, EsJefeHogar = @EsJefeHogar, TieneEnfermedad = @TieneEnfermedad, TieneDiscapacidad = @TieneDiscapacidad
    WHERE IdIntegrante = @IdIntegrante;

    DECLARE @Descripcion VARCHAR(400) = 'Se modificó al integrante: ' + @Nombres + ' ' + @Apellidos;
    EXEC sp_AnotarHistorial @IdUsuario, 'Familias', 'Modificación', @IdFamilia, @Descripcion;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_EliminarIntegrante
   Módulo:     Familias
   Qué hace:   Elimina un integrante de una familia. Antes revisa el permiso, la contraseña (hash) y
               el motivo con sp_ValidarEliminacion, y que no tenga datos relacionados.
   Parámetros: @IdIntegrante INT, @IdUsuario INT, @Motivo VARCHAR(200), @ContrasenaHash
               VARBINARY(32)
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Supervisor o Administrador
   Errores:    50022, 50026, 50041, 50042
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_EliminarIntegrante
    @IdIntegrante INT,
    @IdUsuario INT,
    @Motivo VARCHAR(200),
    @ContrasenaHash VARBINARY(32)
AS
BEGIN
    EXEC sp_ValidarEliminacion @IdUsuario, @Motivo, @ContrasenaHash;

    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) > 2
        THROW 50022, 'Esta acción solo la puede realizar un Supervisor o el Administrador.', 1;

    DECLARE @IdFamilia INT = (SELECT IdFamilia FROM Integrantes WHERE IdIntegrante = @IdIntegrante);
    DECLARE @Nombre VARCHAR(150) = (SELECT Nombres + ' ' + Apellidos FROM Integrantes WHERE IdIntegrante = @IdIntegrante);
    IF @IdFamilia IS NULL
        THROW 50026, 'El registro que intenta eliminar no existe.', 1;

    DELETE FROM Integrantes WHERE IdIntegrante = @IdIntegrante;

    DECLARE @Descripcion VARCHAR(400) = 'Se eliminó al integrante: ' + @Nombre + '. Motivo: ' + @Motivo;
    EXEC sp_AnotarHistorial @IdUsuario, 'Familias', 'Eliminación', @IdFamilia, @Descripcion;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ObtenerInstitucion
   Módulo:     Instituciones
   Qué hace:   Devuelve los datos de una institución según su Id, para cargarlos en la ventana de
               modificación.
   Parámetros: @IdInstitucion INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ObtenerInstitucion
    @IdInstitucion INT
AS
BEGIN
    SELECT i.IdInstitucion, i.IdComunidad, c.IdMunicipio, i.NombreInstitucion, i.TipoInstitucion, i.PersonasAtendidas,
           i.Zona, i.Calle, i.NumeroPuerta, i.TipoInmueble, i.NombreEdificio, i.Piso, i.NumeroDepartamento,
           i.ReferenciaDireccion, i.Telefono
    FROM Instituciones i
    INNER JOIN Comunidades c ON c.IdComunidad = i.IdComunidad
    WHERE i.IdInstitucion = @IdInstitucion;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ModificarInstitucion
   Módulo:     Instituciones
   Qué hace:   Modifica los datos de una institución en la tabla Instituciones. Antes revisa la
               dirección con sp_ValidarDireccion.
   Parámetros: @IdInstitucion INT, @IdComunidad INT, @NombreInstitucion VARCHAR(100),
               @TipoInstitucion VARCHAR(40), @PersonasAtendidas INT, @Zona VARCHAR(60), @Calle
               VARCHAR(80), @NumeroPuerta VARCHAR(10), @TipoInmueble VARCHAR(15), @NombreEdificio
               VARCHAR(60), @Piso VARCHAR(10), @NumeroDepartamento VARCHAR(10), @ReferenciaDireccion
               VARCHAR(150), @Telefono VARCHAR(8), @IdUsuario INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Supervisor o Administrador
   Errores:    50022, 50025
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_ModificarInstitucion
    @IdInstitucion INT,
    @IdComunidad INT,
    @NombreInstitucion VARCHAR(100),
    @TipoInstitucion VARCHAR(40),
    @PersonasAtendidas INT,
    @Zona VARCHAR(60),
    @Calle VARCHAR(80),
    @NumeroPuerta VARCHAR(10),
    @TipoInmueble VARCHAR(15),
    @NombreEdificio VARCHAR(60),
    @Piso VARCHAR(10),
    @NumeroDepartamento VARCHAR(10),
    @ReferenciaDireccion VARCHAR(150),
    @Telefono VARCHAR(8),
    @IdUsuario INT
AS
BEGIN
    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) > 2
        THROW 50022, 'Esta acción solo la puede realizar un Supervisor o el Administrador.', 1;
    IF NOT EXISTS (SELECT 1 FROM Instituciones WHERE IdInstitucion = @IdInstitucion)
        THROW 50025, 'El registro que intenta modificar no existe.', 1;

    EXEC sp_ValidarDireccion @Zona, @Calle, @NumeroPuerta, @TipoInmueble, @NombreEdificio, @Piso, @NumeroDepartamento;

    UPDATE Instituciones
    SET IdComunidad = @IdComunidad, NombreInstitucion = @NombreInstitucion, TipoInstitucion = @TipoInstitucion,
        PersonasAtendidas = @PersonasAtendidas,
        Zona = @Zona, Calle = @Calle, NumeroPuerta = @NumeroPuerta, TipoInmueble = @TipoInmueble,
        NombreEdificio = @NombreEdificio, Piso = @Piso, NumeroDepartamento = @NumeroDepartamento,
        ReferenciaDireccion = @ReferenciaDireccion,
        Telefono = @Telefono
    WHERE IdInstitucion = @IdInstitucion;

    DECLARE @Descripcion VARCHAR(400) = 'Se modificó la institución: ' + @NombreInstitucion;
    EXEC sp_AnotarHistorial @IdUsuario, 'Instituciones', 'Modificación', @IdInstitucion, @Descripcion;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_EliminarInstitucion
   Módulo:     Instituciones
   Qué hace:   Elimina una institución. Antes revisa el permiso, la contraseña (hash) y el motivo
               con sp_ValidarEliminacion, y que no tenga datos relacionados.
   Parámetros: @IdInstitucion INT, @IdUsuario INT, @Motivo VARCHAR(200), @ContrasenaHash
               VARBINARY(32)
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Supervisor o Administrador
   Errores:    50022, 50026, 50030, 50041, 50042
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_EliminarInstitucion
    @IdInstitucion INT,
    @IdUsuario INT,
    @Motivo VARCHAR(200),
    @ContrasenaHash VARBINARY(32)
AS
BEGIN
    EXEC sp_ValidarEliminacion @IdUsuario, @Motivo, @ContrasenaHash;

    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) > 2
        THROW 50022, 'Esta acción solo la puede realizar un Supervisor o el Administrador.', 1;

    DECLARE @Nombre VARCHAR(120) = (SELECT NombreInstitucion FROM Instituciones WHERE IdInstitucion = @IdInstitucion);
    IF @Nombre IS NULL
        THROW 50026, 'El registro que intenta eliminar no existe.', 1;
    IF EXISTS (SELECT 1 FROM Entregas WHERE IdInstitucion = @IdInstitucion)
        THROW 50030, 'No se puede eliminar la institución porque ya tiene entregas de ayuda registradas.', 1;

    DELETE FROM Instituciones WHERE IdInstitucion = @IdInstitucion;

    DECLARE @Descripcion VARCHAR(400) = 'Se eliminó la institución: ' + @Nombre + '. Motivo: ' + @Motivo;
    EXEC sp_AnotarHistorial @IdUsuario, 'Instituciones', 'Eliminación', @IdInstitucion, @Descripcion;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ListarEmergencias
   Módulo:     Emergencias
   Qué hace:   Lista las emergencias con los datos que muestra la grilla.
   Parámetros: @IdDepartamento INT
   Devuelve:   Id Emergencia, Emergencia, Tipo de Emergencia, Nivel de Alerta, Municipio, Fecha de
               Inicio, Fecha de Fin
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ListarEmergencias
    @IdDepartamento INT
AS
BEGIN
    SELECT e.IdEmergencia AS 'Id Emergencia', e.NombreEmergencia AS 'Emergencia', e.TipoEmergencia AS 'Tipo de Emergencia',
           e.NivelAlerta AS 'Nivel de Alerta', m.NombreMunicipio AS 'Municipio', e.FechaInicio AS 'Fecha de Inicio',
           e.FechaFin AS 'Fecha de Fin'
    FROM Emergencias e
    INNER JOIN Municipios m ON m.IdMunicipio = e.IdMunicipio
    WHERE @IdDepartamento IS NULL OR m.IdDepartamento = @IdDepartamento
    ORDER BY e.FechaInicio DESC;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ObtenerEmergencia
   Módulo:     Emergencias
   Qué hace:   Devuelve los datos de una emergencia según su Id, para cargarlos en la ventana de
               modificación.
   Parámetros: @IdEmergencia INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ObtenerEmergencia
    @IdEmergencia INT
AS
BEGIN
    SELECT e.IdEmergencia, e.IdMunicipio, m.IdDepartamento, e.NombreEmergencia, e.TipoEmergencia, e.NivelAlerta,
           e.FechaInicio, e.FechaFin
    FROM Emergencias e
    INNER JOIN Municipios m ON m.IdMunicipio = e.IdMunicipio
    WHERE e.IdEmergencia = @IdEmergencia;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ModificarEmergencia
   Módulo:     Emergencias
   Qué hace:   Modifica los datos de una emergencia en la tabla Emergencias.
   Parámetros: @IdEmergencia INT, @IdMunicipio INT, @NombreEmergencia VARCHAR(100), @TipoEmergencia
               VARCHAR(30), @NivelAlerta VARCHAR(10), @FechaInicio DATE, @FechaFin DATE, @IdUsuario
               INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Supervisor o Administrador
   Errores:    50022, 50025
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_ModificarEmergencia
    @IdEmergencia INT,
    @IdMunicipio INT,
    @NombreEmergencia VARCHAR(100),
    @TipoEmergencia VARCHAR(30),
    @NivelAlerta VARCHAR(10),
    @FechaInicio DATE,
    @FechaFin DATE,
    @IdUsuario INT
AS
BEGIN
    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) > 2
        THROW 50022, 'Esta acción solo la puede realizar un Supervisor o el Administrador.', 1;
    IF NOT EXISTS (SELECT 1 FROM Emergencias WHERE IdEmergencia = @IdEmergencia)
        THROW 50025, 'El registro que intenta modificar no existe.', 1;

    UPDATE Emergencias
    SET IdMunicipio = @IdMunicipio, NombreEmergencia = @NombreEmergencia, TipoEmergencia = @TipoEmergencia,
        NivelAlerta = @NivelAlerta, FechaInicio = @FechaInicio, FechaFin = @FechaFin
    WHERE IdEmergencia = @IdEmergencia;

    DECLARE @Descripcion VARCHAR(400) = 'Se modificó la emergencia: ' + @NombreEmergencia;
    EXEC sp_AnotarHistorial @IdUsuario, 'Emergencias', 'Modificación', @IdEmergencia, @Descripcion;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_EliminarEmergencia
   Módulo:     Emergencias
   Qué hace:   Elimina una emergencia. Antes revisa el permiso, la contraseña (hash) y el motivo con
               sp_ValidarEliminacion, y que no tenga datos relacionados.
   Parámetros: @IdEmergencia INT, @IdUsuario INT, @Motivo VARCHAR(200), @ContrasenaHash
               VARBINARY(32)
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Supervisor o Administrador
   Errores:    50022, 50026, 50030, 50041, 50042
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_EliminarEmergencia
    @IdEmergencia INT,
    @IdUsuario INT,
    @Motivo VARCHAR(200),
    @ContrasenaHash VARBINARY(32)
AS
BEGIN
    EXEC sp_ValidarEliminacion @IdUsuario, @Motivo, @ContrasenaHash;

    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) > 2
        THROW 50022, 'Esta acción solo la puede realizar un Supervisor o el Administrador.', 1;

    DECLARE @Nombre VARCHAR(120) = (SELECT NombreEmergencia FROM Emergencias WHERE IdEmergencia = @IdEmergencia);
    IF @Nombre IS NULL
        THROW 50026, 'El registro que intenta eliminar no existe.', 1;
    IF EXISTS (SELECT 1 FROM Entregas WHERE IdEmergencia = @IdEmergencia)
        THROW 50030, 'No se puede eliminar la emergencia porque tiene entregas asociadas. Puede cerrarla.', 1;
    IF EXISTS (SELECT 1 FROM Campanas WHERE IdEmergencia = @IdEmergencia)
        THROW 50030, 'No se puede eliminar la emergencia porque tiene campañas asociadas. Puede cerrarla.', 1;

    DELETE FROM Emergencias WHERE IdEmergencia = @IdEmergencia;

    DECLARE @Descripcion VARCHAR(400) = 'Se eliminó la emergencia: ' + @Nombre + '. Motivo: ' + @Motivo;
    EXEC sp_AnotarHistorial @IdUsuario, 'Emergencias', 'Eliminación', @IdEmergencia, @Descripcion;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ListarTodasCampanas
   Módulo:     Donaciones
   Qué hace:   Lista todas las campañas, de una sucursal o de todo el país si @IdSucursal es NULL.
   Parámetros: @IdSucursal INT
   Devuelve:   Id Campaña, Campaña, Sucursal, Emergencia, Fecha de Inicio, Fecha de Fin
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ListarTodasCampanas
    @IdSucursal INT
AS
BEGIN
    SELECT c.IdCampana AS 'Id Campaña', c.NombreCampana AS 'Campaña', s.NombreSucursal AS 'Sucursal',
           ISNULL(e.NombreEmergencia, 'Sin emergencia') AS 'Emergencia', c.FechaInicio AS 'Fecha de Inicio',
           c.FechaFin AS 'Fecha de Fin'
    FROM Campanas c
    INNER JOIN Sucursales s ON s.IdSucursal = c.IdSucursal
    LEFT JOIN Emergencias e ON e.IdEmergencia = c.IdEmergencia
    WHERE @IdSucursal IS NULL OR c.IdSucursal = @IdSucursal
    ORDER BY c.FechaInicio DESC;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ObtenerCampana
   Módulo:     Donaciones
   Qué hace:   Devuelve los datos de una campaña según su Id, para cargarlos en la ventana de
               modificación.
   Parámetros: @IdCampana INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ObtenerCampana
    @IdCampana INT
AS
BEGIN
    SELECT IdCampana, IdSucursal, IdEmergencia, NombreCampana, FechaInicio, FechaFin
    FROM Campanas
    WHERE IdCampana = @IdCampana;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ModificarCampana
   Módulo:     Donaciones
   Qué hace:   Modifica los datos de una campaña en la tabla Campanas.
   Parámetros: @IdCampana INT, @IdSucursal INT, @IdEmergencia INT, @NombreCampana VARCHAR(100),
               @FechaInicio DATE, @FechaFin DATE, @IdUsuario INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Supervisor o Administrador
   Errores:    50022, 50025
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_ModificarCampana
    @IdCampana INT,
    @IdSucursal INT,
    @IdEmergencia INT,
    @NombreCampana VARCHAR(100),
    @FechaInicio DATE,
    @FechaFin DATE,
    @IdUsuario INT
AS
BEGIN
    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) > 2
        THROW 50022, 'Esta acción solo la puede realizar un Supervisor o el Administrador.', 1;
    IF NOT EXISTS (SELECT 1 FROM Campanas WHERE IdCampana = @IdCampana)
        THROW 50025, 'El registro que intenta modificar no existe.', 1;

    UPDATE Campanas
    SET IdSucursal = @IdSucursal, IdEmergencia = @IdEmergencia, NombreCampana = @NombreCampana,
        FechaInicio = @FechaInicio, FechaFin = @FechaFin
    WHERE IdCampana = @IdCampana;

    DECLARE @Descripcion VARCHAR(400) = 'Se modificó la campaña: ' + @NombreCampana;
    EXEC sp_AnotarHistorial @IdUsuario, 'Donaciones', 'Modificación', @IdCampana, @Descripcion;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_EliminarCampana
   Módulo:     Donaciones
   Qué hace:   Elimina una campaña. Antes revisa el permiso, la contraseña (hash) y el motivo con
               sp_ValidarEliminacion, y que no tenga datos relacionados.
   Parámetros: @IdCampana INT, @IdUsuario INT, @Motivo VARCHAR(200), @ContrasenaHash VARBINARY(32)
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Supervisor o Administrador
   Errores:    50022, 50026, 50030, 50041, 50042
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_EliminarCampana
    @IdCampana INT,
    @IdUsuario INT,
    @Motivo VARCHAR(200),
    @ContrasenaHash VARBINARY(32)
AS
BEGIN
    EXEC sp_ValidarEliminacion @IdUsuario, @Motivo, @ContrasenaHash;

    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) > 2
        THROW 50022, 'Esta acción solo la puede realizar un Supervisor o el Administrador.', 1;

    DECLARE @Nombre VARCHAR(120) = (SELECT NombreCampana FROM Campanas WHERE IdCampana = @IdCampana);
    IF @Nombre IS NULL
        THROW 50026, 'El registro que intenta eliminar no existe.', 1;
    IF EXISTS (SELECT 1 FROM Donaciones WHERE IdCampana = @IdCampana)
        THROW 50030, 'No se puede eliminar la campaña porque tiene donaciones asociadas.', 1;

    DELETE FROM Campanas WHERE IdCampana = @IdCampana;

    DECLARE @Descripcion VARCHAR(400) = 'Se eliminó la campaña: ' + @Nombre + '. Motivo: ' + @Motivo;
    EXEC sp_AnotarHistorial @IdUsuario, 'Donaciones', 'Eliminación', @IdCampana, @Descripcion;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ListarCategorias
   Módulo:     Inventario
   Qué hace:   Lista las categorías de artículos con los datos que muestra la grilla.
   Parámetros: Ninguno
   Devuelve:   Id Categoría, Categoría, Artículos
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ListarCategorias
AS
BEGIN
    SELECT c.IdCategoria AS 'Id Categoría', c.NombreCategoria AS 'Categoría',
           (SELECT COUNT(*) FROM Articulos a WHERE a.IdCategoria = c.IdCategoria) AS 'Artículos'
    FROM Categorias c
    ORDER BY c.NombreCategoria;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ObtenerCategoria
   Módulo:     Inventario
   Qué hace:   Devuelve los datos de una categoría de artículos según su Id, para cargarlos en la
               ventana de modificación.
   Parámetros: @IdCategoria INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ObtenerCategoria
    @IdCategoria INT
AS
BEGIN
    SELECT IdCategoria, NombreCategoria FROM Categorias WHERE IdCategoria = @IdCategoria;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_RegistrarCategoria
   Módulo:     Inventario
   Qué hace:   Agrega una categoría de artículos a la tabla Categorias y devuelve su Id.
   Parámetros: @NombreCategoria VARCHAR(50), @IdUsuario INT
   Devuelve:   Id Categoría
   Permiso:    Supervisor o Administrador
   Errores:    50022
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_RegistrarCategoria
    @NombreCategoria VARCHAR(50),
    @IdUsuario INT
AS
BEGIN
    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) > 2
        THROW 50022, 'Esta acción solo la puede realizar un Supervisor o el Administrador.', 1;

    INSERT INTO Categorias (NombreCategoria) VALUES (@NombreCategoria);

    DECLARE @Id INT = SCOPE_IDENTITY();
    DECLARE @Descripcion VARCHAR(400) = 'Nueva categoría: ' + @NombreCategoria;
    SELECT @Id AS 'Id Categoría';
    EXEC sp_AnotarHistorial @IdUsuario, 'Inventario', 'Registro', @Id, @Descripcion;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ModificarCategoria
   Módulo:     Inventario
   Qué hace:   Modifica los datos de una categoría de artículos en la tabla Categorias.
   Parámetros: @IdCategoria INT, @NombreCategoria VARCHAR(50), @IdUsuario INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Supervisor o Administrador
   Errores:    50022, 50025
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_ModificarCategoria
    @IdCategoria INT,
    @NombreCategoria VARCHAR(50),
    @IdUsuario INT
AS
BEGIN
    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) > 2
        THROW 50022, 'Esta acción solo la puede realizar un Supervisor o el Administrador.', 1;
    IF NOT EXISTS (SELECT 1 FROM Categorias WHERE IdCategoria = @IdCategoria)
        THROW 50025, 'El registro que intenta modificar no existe.', 1;

    UPDATE Categorias SET NombreCategoria = @NombreCategoria WHERE IdCategoria = @IdCategoria;

    DECLARE @Descripcion VARCHAR(400) = 'Se modificó la categoría: ' + @NombreCategoria;
    EXEC sp_AnotarHistorial @IdUsuario, 'Inventario', 'Modificación', @IdCategoria, @Descripcion;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_EliminarCategoria
   Módulo:     Inventario
   Qué hace:   Elimina una categoría de artículos. Antes revisa el permiso, la contraseña (hash) y
               el motivo con sp_ValidarEliminacion, y que no tenga datos relacionados.
   Parámetros: @IdCategoria INT, @IdUsuario INT, @Motivo VARCHAR(200), @ContrasenaHash VARBINARY(32)
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Supervisor o Administrador
   Errores:    50022, 50026, 50030, 50041, 50042
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_EliminarCategoria
    @IdCategoria INT,
    @IdUsuario INT,
    @Motivo VARCHAR(200),
    @ContrasenaHash VARBINARY(32)
AS
BEGIN
    EXEC sp_ValidarEliminacion @IdUsuario, @Motivo, @ContrasenaHash;

    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) > 2
        THROW 50022, 'Esta acción solo la puede realizar un Supervisor o el Administrador.', 1;

    DECLARE @Nombre VARCHAR(120) = (SELECT NombreCategoria FROM Categorias WHERE IdCategoria = @IdCategoria);
    IF @Nombre IS NULL
        THROW 50026, 'El registro que intenta eliminar no existe.', 1;
    IF EXISTS (SELECT 1 FROM Articulos WHERE IdCategoria = @IdCategoria)
        THROW 50030, 'No se puede eliminar la categoría porque tiene artículos registrados.', 1;

    DELETE FROM Categorias WHERE IdCategoria = @IdCategoria;

    DECLARE @Descripcion VARCHAR(400) = 'Se eliminó la categoría: ' + @Nombre + '. Motivo: ' + @Motivo;
    EXEC sp_AnotarHistorial @IdUsuario, 'Inventario', 'Eliminación', @IdCategoria, @Descripcion;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ObtenerArticulo
   Módulo:     Inventario
   Qué hace:   Devuelve los datos de un artículo según su Id, para cargarlos en la ventana de
               modificación.
   Parámetros: @IdArticulo INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ObtenerArticulo
    @IdArticulo INT
AS
BEGIN
    SELECT IdArticulo, IdCategoria, NombreArticulo, Unidad, EsPerecedero, StockMinimo
    FROM Articulos
    WHERE IdArticulo = @IdArticulo;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_RegistrarArticulo
   Módulo:     Inventario
   Qué hace:   Agrega un artículo a la tabla Articulos y devuelve su Id.
   Parámetros: @IdCategoria INT, @NombreArticulo VARCHAR(80), @Unidad VARCHAR(10), @EsPerecedero
               BIT, @StockMinimo DECIMAL(10,2), @IdUsuario INT
   Devuelve:   Id Artículo
   Permiso:    Cualquier usuario con sesión
   Errores:    50061 a 50063
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_RegistrarArticulo
    @IdCategoria INT,
    @NombreArticulo VARCHAR(80),
    @Unidad VARCHAR(10),
    @EsPerecedero BIT,
    @StockMinimo DECIMAL(10,2),
    @IdUsuario INT
AS
BEGIN
    IF dbo.fn_NivelUsuario(@IdUsuario) IS NULL
        THROW 50062, 'Su usuario no está activo. Vuelva a iniciar sesión.', 1;
    IF EXISTS (SELECT 1 FROM Articulos WHERE NombreArticulo = LTRIM(RTRIM(@NombreArticulo)))
        THROW 50061, 'Ya existe un artículo con ese nombre. Búsquelo en la lista de artículos.', 1;
    IF NOT EXISTS (SELECT 1 FROM Categorias WHERE IdCategoria = @IdCategoria)
        THROW 50063, 'Elija una categoría de la lista.', 1;

    SET @NombreArticulo = LTRIM(RTRIM(@NombreArticulo));

    INSERT INTO Articulos (IdCategoria, NombreArticulo, Unidad, EsPerecedero, StockMinimo)
    VALUES (@IdCategoria, @NombreArticulo, @Unidad, @EsPerecedero, @StockMinimo);

    DECLARE @Id INT = SCOPE_IDENTITY();
    DECLARE @Descripcion VARCHAR(400) = 'Nuevo artículo: ' + @NombreArticulo;
    SELECT @Id AS 'Id Artículo';
    EXEC sp_AnotarHistorial @IdUsuario, 'Inventario', 'Registro', @Id, @Descripcion;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ModificarArticulo
   Módulo:     Inventario
   Qué hace:   Modifica los datos de un artículo en la tabla Articulos.
   Parámetros: @IdArticulo INT, @IdCategoria INT, @NombreArticulo VARCHAR(80), @Unidad VARCHAR(10),
               @EsPerecedero BIT, @StockMinimo DECIMAL(10,2), @IdUsuario INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Supervisor o Administrador
   Errores:    50022, 50025, 50035
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_ModificarArticulo
    @IdArticulo INT,
    @IdCategoria INT,
    @NombreArticulo VARCHAR(80),
    @Unidad VARCHAR(10),
    @EsPerecedero BIT,
    @StockMinimo DECIMAL(10,2),
    @IdUsuario INT
AS
BEGIN
    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) > 2
        THROW 50022, 'Esta acción solo la puede realizar un Supervisor o el Administrador.', 1;
    IF NOT EXISTS (SELECT 1 FROM Articulos WHERE IdArticulo = @IdArticulo)
        THROW 50025, 'El registro que intenta modificar no existe.', 1;
    IF @EsPerecedero = 1 AND EXISTS (SELECT 1 FROM Lotes WHERE IdArticulo = @IdArticulo AND FechaVencimiento IS NULL)
        THROW 50035, 'No se puede marcar como perecedero: hay lotes de este artículo sin fecha de vencimiento.', 1;

    UPDATE Articulos
    SET IdCategoria = @IdCategoria, NombreArticulo = @NombreArticulo, Unidad = @Unidad,
        EsPerecedero = @EsPerecedero, StockMinimo = @StockMinimo
    WHERE IdArticulo = @IdArticulo;

    DECLARE @Descripcion VARCHAR(400) = 'Se modificó el artículo: ' + @NombreArticulo;
    EXEC sp_AnotarHistorial @IdUsuario, 'Inventario', 'Modificación', @IdArticulo, @Descripcion;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_EliminarArticulo
   Módulo:     Inventario
   Qué hace:   Elimina un artículo. Antes revisa el permiso, la contraseña (hash) y el motivo con
               sp_ValidarEliminacion, y que no tenga datos relacionados.
   Parámetros: @IdArticulo INT, @IdUsuario INT, @Motivo VARCHAR(200), @ContrasenaHash VARBINARY(32)
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Supervisor o Administrador
   Errores:    50022, 50026, 50030, 50041, 50042
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_EliminarArticulo
    @IdArticulo INT,
    @IdUsuario INT,
    @Motivo VARCHAR(200),
    @ContrasenaHash VARBINARY(32)
AS
BEGIN
    EXEC sp_ValidarEliminacion @IdUsuario, @Motivo, @ContrasenaHash;

    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) > 2
        THROW 50022, 'Esta acción solo la puede realizar un Supervisor o el Administrador.', 1;

    DECLARE @Nombre VARCHAR(120) = (SELECT NombreArticulo FROM Articulos WHERE IdArticulo = @IdArticulo);
    IF @Nombre IS NULL
        THROW 50026, 'El registro que intenta eliminar no existe.', 1;
    IF EXISTS (SELECT 1 FROM Lotes WHERE IdArticulo = @IdArticulo)
        THROW 50030, 'No se puede eliminar el artículo porque tiene lotes registrados en el inventario.', 1;

    DELETE FROM Articulos WHERE IdArticulo = @IdArticulo;

    DECLARE @Descripcion VARCHAR(400) = 'Se eliminó el artículo: ' + @Nombre + '. Motivo: ' + @Motivo;
    EXEC sp_AnotarHistorial @IdUsuario, 'Inventario', 'Eliminación', @IdArticulo, @Descripcion;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ListarDonantesCompleto
   Módulo:     Donaciones
   Qué hace:   Lista los donantes con todos sus datos para el módulo Mantenimiento.
   Parámetros: Ninguno
   Devuelve:   Id Donante, Donante, Tipo de Donante, Teléfono, Correo Electrónico
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ListarDonantesCompleto
AS
BEGIN
    SELECT IdDonante AS 'Id Donante', NombreDonante AS 'Donante', TipoDonante AS 'Tipo de Donante',
           Telefono AS 'Teléfono', Correo AS 'Correo Electrónico'
    FROM Donantes
    ORDER BY NombreDonante;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ObtenerDonante
   Módulo:     Donaciones
   Qué hace:   Devuelve los datos de un donante según su Id, para cargarlos en la ventana de
               modificación.
   Parámetros: @IdDonante INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ObtenerDonante
    @IdDonante INT
AS
BEGIN
    SELECT IdDonante, NombreDonante, TipoDonante, Telefono, Correo FROM Donantes WHERE IdDonante = @IdDonante;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ModificarDonante
   Módulo:     Donaciones
   Qué hace:   Modifica los datos de un donante en la tabla Donantes.
   Parámetros: @IdDonante INT, @NombreDonante VARCHAR(120), @TipoDonante VARCHAR(30), @Telefono
               VARCHAR(8), @Correo VARCHAR(100), @IdUsuario INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Cualquier usuario con sesión
   Errores:    50025
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_ModificarDonante
    @IdDonante INT,
    @NombreDonante VARCHAR(120),
    @TipoDonante VARCHAR(30),
    @Telefono VARCHAR(8),
    @Correo VARCHAR(100),
    @IdUsuario INT
AS
BEGIN
    IF NOT EXISTS (SELECT 1 FROM Donantes WHERE IdDonante = @IdDonante)
        THROW 50025, 'El registro que intenta modificar no existe.', 1;

    UPDATE Donantes
    SET NombreDonante = @NombreDonante, TipoDonante = @TipoDonante, Telefono = @Telefono, Correo = @Correo
    WHERE IdDonante = @IdDonante;

    DECLARE @Descripcion VARCHAR(400) = 'Se modificó el donante: ' + @NombreDonante;
    EXEC sp_AnotarHistorial @IdUsuario, 'Donaciones', 'Modificación', @IdDonante, @Descripcion;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_EliminarDonante
   Módulo:     Donaciones
   Qué hace:   Elimina un donante. Antes revisa el permiso, la contraseña (hash) y el motivo con
               sp_ValidarEliminacion, y que no tenga datos relacionados.
   Parámetros: @IdDonante INT, @IdUsuario INT, @Motivo VARCHAR(200), @ContrasenaHash VARBINARY(32)
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Supervisor o Administrador
   Errores:    50022, 50026, 50030, 50041, 50042
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_EliminarDonante
    @IdDonante INT,
    @IdUsuario INT,
    @Motivo VARCHAR(200),
    @ContrasenaHash VARBINARY(32)
AS
BEGIN
    EXEC sp_ValidarEliminacion @IdUsuario, @Motivo, @ContrasenaHash;

    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) > 2
        THROW 50022, 'Esta acción solo la puede realizar un Supervisor o el Administrador.', 1;

    DECLARE @Nombre VARCHAR(120) = (SELECT NombreDonante FROM Donantes WHERE IdDonante = @IdDonante);
    IF @Nombre IS NULL
        THROW 50026, 'El registro que intenta eliminar no existe.', 1;
    IF EXISTS (SELECT 1 FROM Donaciones WHERE IdDonante = @IdDonante)
        THROW 50030, 'No se puede eliminar el donante porque tiene donaciones registradas.', 1;

    DELETE FROM Donantes WHERE IdDonante = @IdDonante;

    DECLARE @Descripcion VARCHAR(400) = 'Se eliminó el donante: ' + @Nombre + '. Motivo: ' + @Motivo;
    EXEC sp_AnotarHistorial @IdUsuario, 'Donaciones', 'Eliminación', @IdDonante, @Descripcion;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ListarDonaciones
   Módulo:     Donaciones
   Qué hace:   Lista las donaciones con los datos que muestra la grilla.
   Parámetros: @IdSucursal INT
   Devuelve:   Id Donación, Fecha de Donación, Donante, Sucursal, Campaña, Dinero (Bs), Lotes y 2
               columnas más
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ListarDonaciones
    @IdSucursal INT
AS
BEGIN
    SELECT d.IdDonacion AS 'Id Donación', d.FechaDonacion AS 'Fecha de Donación',
           ISNULL(dn.NombreDonante, 'Anónimo') AS 'Donante', s.NombreSucursal AS 'Sucursal',
           ISNULL(c.NombreCampana, 'Sin campaña') AS 'Campaña', d.MontoDinero AS 'Dinero (Bs)',
           (SELECT COUNT(*) FROM Lotes l WHERE l.IdDonacion = d.IdDonacion) AS 'Lotes',
           u.Nombres + ' ' + u.Apellidos AS 'Registrado por', d.Observacion AS 'Observación'
    FROM Donaciones d
    INNER JOIN Sucursales s ON s.IdSucursal = d.IdSucursal
    INNER JOIN Usuarios u ON u.IdUsuario = d.IdUsuario
    LEFT JOIN Donantes dn ON dn.IdDonante = d.IdDonante
    LEFT JOIN Campanas c ON c.IdCampana = d.IdCampana
    WHERE @IdSucursal IS NULL OR d.IdSucursal = @IdSucursal
    ORDER BY d.FechaDonacion DESC;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ObtenerDonacion
   Módulo:     Donaciones
   Qué hace:   Devuelve los datos de una donación según su Id, para cargarlos en la ventana de
               modificación.
   Parámetros: @IdDonacion INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ObtenerDonacion
    @IdDonacion INT
AS
BEGIN
    SELECT IdDonacion, IdDonante, IdSucursal, IdUsuario, IdCampana, FechaDonacion, MontoDinero, Observacion
    FROM Donaciones
    WHERE IdDonacion = @IdDonacion;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ModificarDonacion
   Módulo:     Donaciones
   Qué hace:   Modifica los datos de una donación en la tabla Donaciones.
   Parámetros: @IdDonacion INT, @IdDonante INT, @IdCampana INT, @MontoDinero DECIMAL(10,2),
               @Observacion VARCHAR(200), @IdUsuario INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Quien lo registró, o un Supervisor o el Administrador
   Errores:    50025, 50036
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_ModificarDonacion
    @IdDonacion INT,
    @IdDonante INT,
    @IdCampana INT,
    @MontoDinero DECIMAL(10,2),
    @Observacion VARCHAR(200),
    @IdUsuario INT
AS
BEGIN
    DECLARE @IdRegistrador INT = (SELECT IdUsuario FROM Donaciones WHERE IdDonacion = @IdDonacion);
    IF @IdRegistrador IS NULL
        THROW 50025, 'El registro que intenta modificar no existe.', 1;
    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) > 2 AND @IdRegistrador <> @IdUsuario
        THROW 50036, 'Solo puede modificar o eliminar lo que usted registró. Pida ayuda a un Supervisor.', 1;

    UPDATE Donaciones
    SET IdDonante = @IdDonante, IdCampana = @IdCampana, MontoDinero = @MontoDinero, Observacion = @Observacion
    WHERE IdDonacion = @IdDonacion;

    EXEC sp_AnotarHistorial @IdUsuario, 'Donaciones', 'Modificación', @IdDonacion, 'Se modificó una donación';
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_EliminarDonacion
   Módulo:     Donaciones
   Qué hace:   Elimina una donación. Antes revisa el permiso, la contraseña (hash) y el motivo con
               sp_ValidarEliminacion, y que no tenga datos relacionados. Elimina también sus lotes,
               solo si ningún lote fue usado en entregas, transferencias o bajas.
   Parámetros: @IdDonacion INT, @IdUsuario INT, @Motivo VARCHAR(200), @ContrasenaHash VARBINARY(32)
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Quien lo registró, o un Supervisor o el Administrador
   Errores:    50026, 50030, 50036, 50041, 50042
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_EliminarDonacion
    @IdDonacion INT,
    @IdUsuario INT,
    @Motivo VARCHAR(200),
    @ContrasenaHash VARBINARY(32)
AS
BEGIN
    EXEC sp_ValidarEliminacion @IdUsuario, @Motivo, @ContrasenaHash;

    SET XACT_ABORT ON;

    DECLARE @IdRegistrador INT = (SELECT IdUsuario FROM Donaciones WHERE IdDonacion = @IdDonacion);
    IF @IdRegistrador IS NULL
        THROW 50026, 'El registro que intenta eliminar no existe.', 1;
    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) > 2 AND @IdRegistrador <> @IdUsuario
        THROW 50036, 'Solo puede modificar o eliminar lo que usted registró. Pida ayuda a un Supervisor.', 1;
    IF EXISTS (SELECT 1 FROM Lotes l WHERE l.IdDonacion = @IdDonacion
               AND (EXISTS (SELECT 1 FROM DetalleEntrega de WHERE de.IdLote = l.IdLote)
                    OR EXISTS (SELECT 1 FROM DetalleTransferencia dt WHERE dt.IdLote = l.IdLote)
                    OR EXISTS (SELECT 1 FROM Bajas b WHERE b.IdLote = l.IdLote)))
        THROW 50030, 'No se puede eliminar la donación porque sus productos ya fueron entregados, transferidos o dados de baja.', 1;

    BEGIN TRANSACTION;
        DELETE FROM Lotes WHERE IdDonacion = @IdDonacion;
        DELETE FROM Donaciones WHERE IdDonacion = @IdDonacion;
    COMMIT TRANSACTION;

    DECLARE @Descripcion VARCHAR(400) = 'Se eliminó una donación y sus lotes. Motivo: ' + @Motivo;
    EXEC sp_AnotarHistorial @IdUsuario, 'Donaciones', 'Eliminación', @IdDonacion, @Descripcion;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ListarLotesDonacion
   Módulo:     Donaciones
   Qué hace:   Lista los lotes que llegaron en una donación.
   Parámetros: @IdDonacion INT
   Devuelve:   Id Lote, Artículo, Cantidad Donada, Unidad, Fecha de Vencimiento, Disponible en la
               Sucursal
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ListarLotesDonacion
    @IdDonacion INT
AS
BEGIN
    SELECT l.IdLote AS 'Id Lote', a.NombreArticulo AS 'Artículo', l.Cantidad AS 'Cantidad Donada', a.Unidad AS 'Unidad',
           l.FechaVencimiento AS 'Fecha de Vencimiento', dbo.fn_StockLote(d.IdSucursal, l.IdLote) AS 'Disponible en la Sucursal'
    FROM Lotes l
    INNER JOIN Articulos a ON a.IdArticulo = l.IdArticulo
    INNER JOIN Donaciones d ON d.IdDonacion = l.IdDonacion
    WHERE l.IdDonacion = @IdDonacion
    ORDER BY a.NombreArticulo;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ObtenerLote
   Módulo:     Inventario
   Qué hace:   Devuelve los datos de un lote según su Id, para cargarlos en la ventana de
               modificación.
   Parámetros: @IdLote INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ObtenerLote
    @IdLote INT
AS
BEGIN
    SELECT IdLote, IdDonacion, IdArticulo, Cantidad, FechaVencimiento FROM Lotes WHERE IdLote = @IdLote;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ModificarLote
   Módulo:     Inventario
   Qué hace:   Modifica los datos de un lote en la tabla Lotes.
   Parámetros: @IdLote INT, @Cantidad DECIMAL(10,2), @FechaVencimiento DATE, @IdUsuario INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Quien lo registró, o un Supervisor o el Administrador
   Errores:    50003, 50025, 50036, 50037
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_ModificarLote
    @IdLote INT,
    @Cantidad DECIMAL(10,2),
    @FechaVencimiento DATE,
    @IdUsuario INT
AS
BEGIN
    DECLARE @IdRegistrador INT = (SELECT d.IdUsuario FROM Lotes l INNER JOIN Donaciones d ON d.IdDonacion = l.IdDonacion
                                  WHERE l.IdLote = @IdLote);
    IF @IdRegistrador IS NULL
        THROW 50025, 'El registro que intenta modificar no existe.', 1;
    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) > 2 AND @IdRegistrador <> @IdUsuario
        THROW 50036, 'Solo puede modificar o eliminar lo que usted registró. Pida ayuda a un Supervisor.', 1;
    IF (SELECT a.EsPerecedero FROM Lotes l INNER JOIN Articulos a ON a.IdArticulo = l.IdArticulo WHERE l.IdLote = @IdLote) = 1
       AND @FechaVencimiento IS NULL
        THROW 50003, 'Este artículo es perecedero: debe registrar su fecha de vencimiento.', 1;
    IF (SELECT l.Cantidad - @Cantidad FROM Lotes l WHERE l.IdLote = @IdLote)
       > (SELECT dbo.fn_StockLote(d.IdSucursal, l.IdLote) FROM Lotes l INNER JOIN Donaciones d ON d.IdDonacion = l.IdDonacion
          WHERE l.IdLote = @IdLote)
        THROW 50037, 'No se puede reducir tanto la cantidad: parte de este lote ya fue entregada, transferida o dada de baja.', 1;

    UPDATE Lotes SET Cantidad = @Cantidad, FechaVencimiento = @FechaVencimiento WHERE IdLote = @IdLote;

    EXEC sp_AnotarHistorial @IdUsuario, 'Inventario', 'Modificación', @IdLote, 'Se modificó un lote';
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_EliminarLote
   Módulo:     Inventario
   Qué hace:   Elimina un lote. Antes revisa el permiso, la contraseña (hash) y el motivo con
               sp_ValidarEliminacion, y que no tenga datos relacionados.
   Parámetros: @IdLote INT, @IdUsuario INT, @Motivo VARCHAR(200), @ContrasenaHash VARBINARY(32)
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Quien lo registró, o un Supervisor o el Administrador
   Errores:    50026, 50030, 50036, 50041, 50042
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_EliminarLote
    @IdLote INT,
    @IdUsuario INT,
    @Motivo VARCHAR(200),
    @ContrasenaHash VARBINARY(32)
AS
BEGIN
    EXEC sp_ValidarEliminacion @IdUsuario, @Motivo, @ContrasenaHash;

    DECLARE @IdRegistrador INT = (SELECT d.IdUsuario FROM Lotes l INNER JOIN Donaciones d ON d.IdDonacion = l.IdDonacion
                                  WHERE l.IdLote = @IdLote);
    IF @IdRegistrador IS NULL
        THROW 50026, 'El registro que intenta eliminar no existe.', 1;
    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) > 2 AND @IdRegistrador <> @IdUsuario
        THROW 50036, 'Solo puede modificar o eliminar lo que usted registró. Pida ayuda a un Supervisor.', 1;
    IF EXISTS (SELECT 1 FROM DetalleEntrega WHERE IdLote = @IdLote)
       OR EXISTS (SELECT 1 FROM DetalleTransferencia WHERE IdLote = @IdLote)
       OR EXISTS (SELECT 1 FROM Bajas WHERE IdLote = @IdLote)
        THROW 50030, 'No se puede eliminar el lote porque ya fue entregado, transferido o dado de baja.', 1;

    DELETE FROM Lotes WHERE IdLote = @IdLote;

    DECLARE @Descripcion VARCHAR(400) = 'Se eliminó un lote. Motivo: ' + @Motivo;
    EXEC sp_AnotarHistorial @IdUsuario, 'Inventario', 'Eliminación', @IdLote, @Descripcion;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ListarBajas
   Módulo:     Inventario
   Qué hace:   Lista las bajas de inventario con los datos que muestra la grilla.
   Parámetros: @IdSucursal INT
   Devuelve:   Id Baja, Fecha de Baja, Id Lote, Artículo, Cantidad, Unidad, Motivo y 2 columnas más
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ListarBajas
    @IdSucursal INT
AS
BEGIN
    SELECT b.IdBaja AS 'Id Baja', b.FechaBaja AS 'Fecha de Baja', b.IdLote AS 'Id Lote', a.NombreArticulo AS 'Artículo',
           b.Cantidad AS 'Cantidad', a.Unidad AS 'Unidad', b.Motivo AS 'Motivo',
           u.Nombres + ' ' + u.Apellidos AS 'Registrado por', b.Observacion AS 'Observación'
    FROM Bajas b
    INNER JOIN Lotes l ON l.IdLote = b.IdLote
    INNER JOIN Articulos a ON a.IdArticulo = l.IdArticulo
    INNER JOIN Usuarios u ON u.IdUsuario = b.IdUsuario
    WHERE @IdSucursal IS NULL OR b.IdSucursal = @IdSucursal
    ORDER BY b.FechaBaja DESC;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ObtenerBaja
   Módulo:     Inventario
   Qué hace:   Devuelve los datos de una baja de inventario según su Id, para cargarlos en la
               ventana de modificación.
   Parámetros: @IdBaja INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ObtenerBaja
    @IdBaja INT
AS
BEGIN
    SELECT IdBaja, IdLote, IdSucursal, IdUsuario, Cantidad, Motivo, FechaBaja, Observacion FROM Bajas WHERE IdBaja = @IdBaja;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ModificarBaja
   Módulo:     Inventario
   Qué hace:   Modifica los datos de una baja de inventario en la tabla Bajas.
   Parámetros: @IdBaja INT, @Cantidad DECIMAL(10,2), @Motivo VARCHAR(20), @Observacion VARCHAR(200),
               @IdUsuario INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Supervisor o Administrador
   Errores:    50005, 50022, 50025
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_ModificarBaja
    @IdBaja INT,
    @Cantidad DECIMAL(10,2),
    @Motivo VARCHAR(20),
    @Observacion VARCHAR(200),
    @IdUsuario INT
AS
BEGIN
    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) > 2
        THROW 50022, 'Esta acción solo la puede realizar un Supervisor o el Administrador.', 1;
    IF NOT EXISTS (SELECT 1 FROM Bajas WHERE IdBaja = @IdBaja)
        THROW 50025, 'El registro que intenta modificar no existe.', 1;
    IF (SELECT dbo.fn_StockLote(IdSucursal, IdLote) + Cantidad FROM Bajas WHERE IdBaja = @IdBaja) < @Cantidad
        THROW 50005, 'La cantidad supera lo que queda de este lote en su sucursal.', 1;

    UPDATE Bajas SET Cantidad = @Cantidad, Motivo = @Motivo, Observacion = @Observacion WHERE IdBaja = @IdBaja;

    EXEC sp_AnotarHistorial @IdUsuario, 'Inventario', 'Modificación', @IdBaja, 'Se modificó una baja de inventario';
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_EliminarBaja
   Módulo:     Inventario
   Qué hace:   Elimina una baja de inventario. Antes revisa el permiso, la contraseña (hash) y el
               motivo con sp_ValidarEliminacion, y que no tenga datos relacionados. La cantidad dada
               de baja vuelve al stock de la sucursal.
   Parámetros: @IdBaja INT, @IdUsuario INT, @Motivo VARCHAR(200), @ContrasenaHash VARBINARY(32)
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Supervisor o Administrador
   Errores:    50022, 50026, 50041, 50042
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_EliminarBaja
    @IdBaja INT,
    @IdUsuario INT,
    @Motivo VARCHAR(200),
    @ContrasenaHash VARBINARY(32)
AS
BEGIN
    EXEC sp_ValidarEliminacion @IdUsuario, @Motivo, @ContrasenaHash;

    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) > 2
        THROW 50022, 'Esta acción solo la puede realizar un Supervisor o el Administrador.', 1;
    IF NOT EXISTS (SELECT 1 FROM Bajas WHERE IdBaja = @IdBaja)
        THROW 50026, 'El registro que intenta eliminar no existe.', 1;

    DELETE FROM Bajas WHERE IdBaja = @IdBaja;

    DECLARE @Descripcion VARCHAR(400) = 'Se eliminó una baja; la cantidad volvió al stock. Motivo: ' + @Motivo;
    EXEC sp_AnotarHistorial @IdUsuario, 'Inventario', 'Eliminación', @IdBaja, @Descripcion;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ListarEntregas
   Módulo:     Entregas
   Qué hace:   Lista las entregas con los datos que muestra la grilla.
   Parámetros: @IdSucursal INT
   Devuelve:   Id Entrega, Fecha de Entrega, Beneficiario, Sucursal, Emergencia, Productos,
               Registrado por y 1 columnas más
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ListarEntregas
    @IdSucursal INT
AS
BEGIN
    SELECT e.IdEntrega AS 'Id Entrega', e.FechaEntrega AS 'Fecha de Entrega',
           ISNULL(i.NombreInstitucion, ISNULL(j.Nombres + ' ' + j.Apellidos, 'Familia N.º ' + CAST(e.IdFamilia AS VARCHAR(10)))) AS 'Beneficiario',
           s.NombreSucursal AS 'Sucursal', ISNULL(em.NombreEmergencia, 'Atención regular') AS 'Emergencia',
           (SELECT COUNT(*) FROM DetalleEntrega de WHERE de.IdEntrega = e.IdEntrega) AS 'Productos',
           u.Nombres + ' ' + u.Apellidos AS 'Registrado por', e.Observacion AS 'Observación'
    FROM Entregas e
    INNER JOIN Sucursales s ON s.IdSucursal = e.IdSucursal
    INNER JOIN Usuarios u ON u.IdUsuario = e.IdUsuario
    LEFT JOIN Integrantes j ON j.IdFamilia = e.IdFamilia AND j.EsJefeHogar = 1
    LEFT JOIN Instituciones i ON i.IdInstitucion = e.IdInstitucion
    LEFT JOIN Emergencias em ON em.IdEmergencia = e.IdEmergencia
    WHERE @IdSucursal IS NULL OR e.IdSucursal = @IdSucursal
    ORDER BY e.FechaEntrega DESC;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ObtenerEntrega
   Módulo:     Entregas
   Qué hace:   Devuelve los datos de una entrega según su Id, para cargarlos en la ventana de
               modificación.
   Parámetros: @IdEntrega INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ObtenerEntrega
    @IdEntrega INT
AS
BEGIN
    SELECT IdEntrega, IdFamilia, IdInstitucion, IdSucursal, IdUsuario, IdEmergencia, FechaEntrega, Observacion
    FROM Entregas
    WHERE IdEntrega = @IdEntrega;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ModificarEntrega
   Módulo:     Entregas
   Qué hace:   Modifica los datos de una entrega en la tabla Entregas.
   Parámetros: @IdEntrega INT, @IdEmergencia INT, @Observacion VARCHAR(200), @IdUsuario INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Quien lo registró, o un Supervisor o el Administrador
   Errores:    50025, 50036
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_ModificarEntrega
    @IdEntrega INT,
    @IdEmergencia INT,
    @Observacion VARCHAR(200),
    @IdUsuario INT
AS
BEGIN
    DECLARE @IdRegistrador INT = (SELECT IdUsuario FROM Entregas WHERE IdEntrega = @IdEntrega);
    IF @IdRegistrador IS NULL
        THROW 50025, 'El registro que intenta modificar no existe.', 1;
    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) > 2 AND @IdRegistrador <> @IdUsuario
        THROW 50036, 'Solo puede modificar o eliminar lo que usted registró. Pida ayuda a un Supervisor.', 1;

    UPDATE Entregas SET IdEmergencia = @IdEmergencia, Observacion = @Observacion WHERE IdEntrega = @IdEntrega;

    EXEC sp_AnotarHistorial @IdUsuario, 'Entregas', 'Modificación', @IdEntrega, 'Se modificó una entrega';
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_EliminarEntrega
   Módulo:     Entregas
   Qué hace:   Elimina una entrega. Antes revisa el permiso, la contraseña (hash) y el motivo con
               sp_ValidarEliminacion, y que no tenga datos relacionados. Elimina también su detalle;
               los productos vuelven al stock de la sucursal.
   Parámetros: @IdEntrega INT, @IdUsuario INT, @Motivo VARCHAR(200), @ContrasenaHash VARBINARY(32)
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Quien lo registró, o un Supervisor o el Administrador
   Errores:    50026, 50036, 50041, 50042
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_EliminarEntrega
    @IdEntrega INT,
    @IdUsuario INT,
    @Motivo VARCHAR(200),
    @ContrasenaHash VARBINARY(32)
AS
BEGIN
    EXEC sp_ValidarEliminacion @IdUsuario, @Motivo, @ContrasenaHash;

    SET XACT_ABORT ON;

    DECLARE @IdRegistrador INT = (SELECT IdUsuario FROM Entregas WHERE IdEntrega = @IdEntrega);
    IF @IdRegistrador IS NULL
        THROW 50026, 'El registro que intenta eliminar no existe.', 1;
    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) > 2 AND @IdRegistrador <> @IdUsuario
        THROW 50036, 'Solo puede modificar o eliminar lo que usted registró. Pida ayuda a un Supervisor.', 1;

    BEGIN TRANSACTION;
        DELETE FROM DetalleEntrega WHERE IdEntrega = @IdEntrega;
        DELETE FROM Entregas WHERE IdEntrega = @IdEntrega;
    COMMIT TRANSACTION;

    DECLARE @Descripcion VARCHAR(400) = 'Se eliminó una entrega; los productos volvieron al stock. Motivo: ' + @Motivo;
    EXEC sp_AnotarHistorial @IdUsuario, 'Entregas', 'Eliminación', @IdEntrega, @Descripcion;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ListarDetalleEntrega
   Módulo:     Entregas
   Qué hace:   Lista los productos y lotes de una entrega.
   Parámetros: @IdEntrega INT
   Devuelve:   Id Detalle, Id Lote, Artículo, Cantidad, Unidad, Fecha de Vencimiento
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ListarDetalleEntrega
    @IdEntrega INT
AS
BEGIN
    SELECT de.IdDetalleEntrega AS 'Id Detalle', l.IdLote AS 'Id Lote', a.NombreArticulo AS 'Artículo',
           de.Cantidad AS 'Cantidad', a.Unidad AS 'Unidad', l.FechaVencimiento AS 'Fecha de Vencimiento'
    FROM DetalleEntrega de
    INNER JOIN Lotes l ON l.IdLote = de.IdLote
    INNER JOIN Articulos a ON a.IdArticulo = l.IdArticulo
    WHERE de.IdEntrega = @IdEntrega
    ORDER BY a.NombreArticulo;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ModificarDetalleEntrega
   Módulo:     Entregas
   Qué hace:   Modifica los datos de un producto del detalle de una entrega en la tabla
               DetalleEntrega.
   Parámetros: @IdDetalleEntrega INT, @Cantidad DECIMAL(10,2), @IdUsuario INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Quien lo registró, o un Supervisor o el Administrador
   Errores:    50008, 50025, 50036
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_ModificarDetalleEntrega
    @IdDetalleEntrega INT,
    @Cantidad DECIMAL(10,2),
    @IdUsuario INT
AS
BEGIN
    DECLARE @IdEntrega INT = (SELECT IdEntrega FROM DetalleEntrega WHERE IdDetalleEntrega = @IdDetalleEntrega);
    IF @IdEntrega IS NULL
        THROW 50025, 'El registro que intenta modificar no existe.', 1;
    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) > 2 AND (SELECT IdUsuario FROM Entregas WHERE IdEntrega = @IdEntrega) <> @IdUsuario
        THROW 50036, 'Solo puede modificar o eliminar lo que usted registró. Pida ayuda a un Supervisor.', 1;
    IF (SELECT dbo.fn_StockLote(e.IdSucursal, de.IdLote) + de.Cantidad
        FROM DetalleEntrega de INNER JOIN Entregas e ON e.IdEntrega = de.IdEntrega
        WHERE de.IdDetalleEntrega = @IdDetalleEntrega) < @Cantidad
        THROW 50008, 'No hay suficiente cantidad en este lote. Elija otro lote o solicite una transferencia.', 1;

    UPDATE DetalleEntrega SET Cantidad = @Cantidad WHERE IdDetalleEntrega = @IdDetalleEntrega;

    EXEC sp_AnotarHistorial @IdUsuario, 'Entregas', 'Modificación', @IdEntrega, 'Se modificó la cantidad de un producto de la entrega';
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_EliminarDetalleEntrega
   Módulo:     Entregas
   Qué hace:   Elimina un producto del detalle de una entrega. Antes revisa el permiso, la
               contraseña (hash) y el motivo con sp_ValidarEliminacion, y que no tenga datos
               relacionados.
   Parámetros: @IdDetalleEntrega INT, @IdUsuario INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Quien lo registró, o un Supervisor o el Administrador
   Errores:    50026, 50036
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_EliminarDetalleEntrega
    @IdDetalleEntrega INT,
    @IdUsuario INT
AS
BEGIN
    DECLARE @IdEntrega INT = (SELECT IdEntrega FROM DetalleEntrega WHERE IdDetalleEntrega = @IdDetalleEntrega);
    IF @IdEntrega IS NULL
        THROW 50026, 'El registro que intenta eliminar no existe.', 1;
    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) > 2 AND (SELECT IdUsuario FROM Entregas WHERE IdEntrega = @IdEntrega) <> @IdUsuario
        THROW 50036, 'Solo puede modificar o eliminar lo que usted registró. Pida ayuda a un Supervisor.', 1;

    DELETE FROM DetalleEntrega WHERE IdDetalleEntrega = @IdDetalleEntrega;

    EXEC sp_AnotarHistorial @IdUsuario, 'Entregas', 'Eliminación', @IdEntrega, 'Se quitó un producto de la entrega; volvió al stock';
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ObtenerTransferencia
   Módulo:     Transferencias
   Qué hace:   Devuelve los datos de una transferencia según su Id, para cargarlos en la ventana de
               modificación.
   Parámetros: @IdTransferencia INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ObtenerTransferencia
    @IdTransferencia INT
AS
BEGIN
    SELECT IdTransferencia, IdSucursalOrigen, IdSucursalDestino, Motivo, Estado, IdUsuarioSolicita, FechaSolicitud,
           IdUsuarioResponde, FechaRespuesta, IdUsuarioRecibe, FechaRecepcion
    FROM Transferencias
    WHERE IdTransferencia = @IdTransferencia;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ModificarTransferencia
   Módulo:     Transferencias
   Qué hace:   Modifica los datos de una transferencia en la tabla Transferencias. Solo mientras
               está Solicitada: después ya movió stock y no se modifica.
   Parámetros: @IdTransferencia INT, @IdSucursalOrigen INT, @Motivo VARCHAR(200), @IdUsuario INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Quien lo registró, o un Supervisor o el Administrador
   Errores:    50025, 50036, 50038, 50039
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_ModificarTransferencia
    @IdTransferencia INT,
    @IdSucursalOrigen INT,
    @Motivo VARCHAR(200),
    @IdUsuario INT
AS
BEGIN
    DECLARE @Estado VARCHAR(15) = (SELECT Estado FROM Transferencias WHERE IdTransferencia = @IdTransferencia);
    IF @Estado IS NULL
        THROW 50025, 'El registro que intenta modificar no existe.', 1;
    IF @Estado <> 'Solicitada'
        THROW 50038, 'Solo se puede modificar una transferencia que sigue en estado Solicitada.', 1;
    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) > 2
       AND (SELECT IdUsuarioSolicita FROM Transferencias WHERE IdTransferencia = @IdTransferencia) <> @IdUsuario
        THROW 50036, 'Solo puede modificar o eliminar lo que usted registró. Pida ayuda a un Supervisor.', 1;
    IF @IdSucursalOrigen <> (SELECT IdSucursalOrigen FROM Transferencias WHERE IdTransferencia = @IdTransferencia)
       AND EXISTS (SELECT 1 FROM DetalleTransferencia WHERE IdTransferencia = @IdTransferencia)
        THROW 50039, 'Para cambiar la sucursal de origen primero quite los lotes de la transferencia.', 1;

    UPDATE Transferencias SET IdSucursalOrigen = @IdSucursalOrigen, Motivo = @Motivo WHERE IdTransferencia = @IdTransferencia;

    EXEC sp_AnotarHistorial @IdUsuario, 'Transferencias', 'Modificación', @IdTransferencia, 'Se modificó una solicitud de transferencia';
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_EliminarTransferencia
   Módulo:     Transferencias
   Qué hace:   Elimina una transferencia. Antes revisa el permiso, la contraseña (hash) y el motivo
               con sp_ValidarEliminacion, y que no tenga datos relacionados. Solo si está Solicitada
               o Rechazada: una Enviada o Recibida ya movió stock entre sucursales.
   Parámetros: @IdTransferencia INT, @IdUsuario INT, @Motivo VARCHAR(200), @ContrasenaHash
               VARBINARY(32)
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Quien lo registró, o un Supervisor o el Administrador
   Errores:    50026, 50036, 50040 a 50042
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_EliminarTransferencia
    @IdTransferencia INT,
    @IdUsuario INT,
    @Motivo VARCHAR(200),
    @ContrasenaHash VARBINARY(32)
AS
BEGIN
    EXEC sp_ValidarEliminacion @IdUsuario, @Motivo, @ContrasenaHash;

    SET XACT_ABORT ON;

    DECLARE @Estado VARCHAR(15) = (SELECT Estado FROM Transferencias WHERE IdTransferencia = @IdTransferencia);
    IF @Estado IS NULL
        THROW 50026, 'El registro que intenta eliminar no existe.', 1;
    IF @Estado NOT IN ('Solicitada', 'Rechazada')
        THROW 50040, 'No se puede eliminar una transferencia que ya fue enviada o recibida.', 1;
    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) > 2
       AND (SELECT IdUsuarioSolicita FROM Transferencias WHERE IdTransferencia = @IdTransferencia) <> @IdUsuario
        THROW 50036, 'Solo puede modificar o eliminar lo que usted registró. Pida ayuda a un Supervisor.', 1;

    BEGIN TRANSACTION;
        DELETE FROM DetalleTransferencia WHERE IdTransferencia = @IdTransferencia;
        DELETE FROM Transferencias WHERE IdTransferencia = @IdTransferencia;
    COMMIT TRANSACTION;

    DECLARE @Descripcion VARCHAR(400) = 'Se eliminó una transferencia. Motivo: ' + @Motivo;
    EXEC sp_AnotarHistorial @IdUsuario, 'Transferencias', 'Eliminación', @IdTransferencia, @Descripcion;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ListarDetalleTransferencia
   Módulo:     Transferencias
   Qué hace:   Lista los lotes de una transferencia para el módulo Mantenimiento.
   Parámetros: @IdTransferencia INT
   Devuelve:   Id Detalle, Id Lote, Artículo, Cantidad, Unidad, Fecha de Vencimiento, Disponible en
               Origen
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ListarDetalleTransferencia
    @IdTransferencia INT
AS
BEGIN
    SELECT dt.IdDetalleTransferencia AS 'Id Detalle', l.IdLote AS 'Id Lote', a.NombreArticulo AS 'Artículo',
           dt.Cantidad AS 'Cantidad', a.Unidad AS 'Unidad', l.FechaVencimiento AS 'Fecha de Vencimiento',
           dbo.fn_StockLote(t.IdSucursalOrigen, l.IdLote) AS 'Disponible en Origen'
    FROM DetalleTransferencia dt
    INNER JOIN Transferencias t ON t.IdTransferencia = dt.IdTransferencia
    INNER JOIN Lotes l ON l.IdLote = dt.IdLote
    INNER JOIN Articulos a ON a.IdArticulo = l.IdArticulo
    WHERE dt.IdTransferencia = @IdTransferencia
    ORDER BY a.NombreArticulo;
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ModificarDetalleTransferencia
   Módulo:     Transferencias
   Qué hace:   Modifica los datos de un lote de una transferencia en la tabla DetalleTransferencia.
   Parámetros: @IdDetalleTransferencia INT, @Cantidad DECIMAL(10,2), @IdUsuario INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Quien lo registró, o un Supervisor o el Administrador
   Errores:    50012, 50025, 50036, 50038
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_ModificarDetalleTransferencia
    @IdDetalleTransferencia INT,
    @Cantidad DECIMAL(10,2),
    @IdUsuario INT
AS
BEGIN
    DECLARE @IdTransferencia INT = (SELECT IdTransferencia FROM DetalleTransferencia WHERE IdDetalleTransferencia = @IdDetalleTransferencia);
    IF @IdTransferencia IS NULL
        THROW 50025, 'El registro que intenta modificar no existe.', 1;
    IF (SELECT Estado FROM Transferencias WHERE IdTransferencia = @IdTransferencia) <> 'Solicitada'
        THROW 50038, 'Solo se puede modificar una transferencia que sigue en estado Solicitada.', 1;
    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) > 2
       AND (SELECT IdUsuarioSolicita FROM Transferencias WHERE IdTransferencia = @IdTransferencia) <> @IdUsuario
        THROW 50036, 'Solo puede modificar o eliminar lo que usted registró. Pida ayuda a un Supervisor.', 1;
    IF (SELECT dbo.fn_StockLote(t.IdSucursalOrigen, dt.IdLote)
        FROM DetalleTransferencia dt INNER JOIN Transferencias t ON t.IdTransferencia = dt.IdTransferencia
        WHERE dt.IdDetalleTransferencia = @IdDetalleTransferencia) < @Cantidad
        THROW 50012, 'La sucursal de origen no tiene esa cantidad en este lote.', 1;

    UPDATE DetalleTransferencia SET Cantidad = @Cantidad WHERE IdDetalleTransferencia = @IdDetalleTransferencia;

    EXEC sp_AnotarHistorial @IdUsuario, 'Transferencias', 'Modificación', @IdTransferencia, 'Se modificó la cantidad de un lote de la transferencia';
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_EliminarDetalleTransferencia
   Módulo:     Transferencias
   Qué hace:   Elimina un lote de una transferencia. Antes revisa el permiso, la contraseña (hash) y
               el motivo con sp_ValidarEliminacion, y que no tenga datos relacionados.
   Parámetros: @IdDetalleTransferencia INT, @IdUsuario INT
   Devuelve:   Nada; solo guarda los cambios
   Permiso:    Quien lo registró, o un Supervisor o el Administrador
   Errores:    50026, 50036, 50038
   Historial:  Sí, deja constancia de la acción
   ================================================================================================ */
CREATE PROCEDURE sp_EliminarDetalleTransferencia
    @IdDetalleTransferencia INT,
    @IdUsuario INT
AS
BEGIN
    DECLARE @IdTransferencia INT = (SELECT IdTransferencia FROM DetalleTransferencia WHERE IdDetalleTransferencia = @IdDetalleTransferencia);
    IF @IdTransferencia IS NULL
        THROW 50026, 'El registro que intenta eliminar no existe.', 1;
    IF (SELECT Estado FROM Transferencias WHERE IdTransferencia = @IdTransferencia) <> 'Solicitada'
        THROW 50038, 'Solo se puede modificar una transferencia que sigue en estado Solicitada.', 1;
    IF ISNULL(dbo.fn_NivelUsuario(@IdUsuario), 99) > 2
       AND (SELECT IdUsuarioSolicita FROM Transferencias WHERE IdTransferencia = @IdTransferencia) <> @IdUsuario
        THROW 50036, 'Solo puede modificar o eliminar lo que usted registró. Pida ayuda a un Supervisor.', 1;

    DELETE FROM DetalleTransferencia WHERE IdDetalleTransferencia = @IdDetalleTransferencia;

    EXEC sp_AnotarHistorial @IdUsuario, 'Transferencias', 'Eliminación', @IdTransferencia, 'Se quitó un lote de la transferencia';
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_LotesSucursal
   Módulo:     Inventario
   Qué hace:   Lista todos los lotes con existencia en una sucursal, vigentes y vencidos, con sus
               días para vencer. Lo usan los formularios para elegir un lote.
   Parámetros: @IdSucursal INT
   Devuelve:   Id Lote, Artículo, Cantidad Disponible, Unidad, Fecha de Vencimiento, Días para
               Vencer
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_LotesSucursal
    @IdSucursal INT
AS
BEGIN
    DECLARE @Hoy DATE = CAST(SYSDATETIME() AS DATE);

    SELECT l.IdLote AS 'Id Lote', a.NombreArticulo AS 'Artículo', s.Stock AS 'Cantidad Disponible',
           a.Unidad AS 'Unidad', l.FechaVencimiento AS 'Fecha de Vencimiento', DATEDIFF(DAY, @Hoy, l.FechaVencimiento) AS 'Días para Vencer'
    FROM dbo.fn_StockLotes() s
    INNER JOIN Lotes l ON l.IdLote = s.IdLote
    INNER JOIN Articulos a ON a.IdArticulo = l.IdArticulo
    WHERE s.IdSucursal = @IdSucursal
      AND s.Stock > 0
    ORDER BY a.NombreArticulo, ISNULL(l.FechaVencimiento, '9999-12-31');
END;
GO

/* ================================================================================================
   PROCEDIMIENTO: sp_ListarInstitucionesCompleto
   Módulo:     Instituciones
   Qué hace:   Lista las instituciones con su dirección detallada, de un departamento o de todo el
               país.
   Parámetros: @IdDepartamento INT
   Devuelve:   Id Institución, Institución, Tipo de Institución, Personas Atendidas, Comunidad,
               Dirección, Referencia y 1 columnas más
   Permiso:    Cualquier usuario con sesión
   Errores:    Ninguno propio
   Historial:  No
   ================================================================================================ */
CREATE PROCEDURE sp_ListarInstitucionesCompleto
    @IdDepartamento INT
AS
BEGIN
    SELECT i.IdInstitucion AS 'Id Institución', i.NombreInstitucion AS 'Institución', i.TipoInstitucion AS 'Tipo de Institución',
           i.PersonasAtendidas AS 'Personas Atendidas', c.NombreComunidad AS 'Comunidad',
           dbo.fn_DireccionCompleta(i.Zona, i.Calle, i.NumeroPuerta, i.TipoInmueble, i.NombreEdificio, i.Piso, i.NumeroDepartamento) AS 'Dirección', i.ReferenciaDireccion AS 'Referencia', i.Telefono AS 'Teléfono'
    FROM Instituciones i
    INNER JOIN Comunidades c ON c.IdComunidad = i.IdComunidad
    INNER JOIN Municipios m ON m.IdMunicipio = c.IdMunicipio
    WHERE @IdDepartamento IS NULL OR m.IdDepartamento = @IdDepartamento
    ORDER BY i.NombreInstitucion
    OPTION (RECOMPILE);
END;
GO

CREATE ROLE rol_aplicacion;
GO
GRANT EXECUTE ON SCHEMA::dbo TO rol_aplicacion;
GO
DENY SELECT, INSERT, UPDATE, DELETE ON SCHEMA::dbo TO rol_aplicacion;
GO
DENY VIEW DEFINITION ON SCHEMA::dbo TO rol_aplicacion;
GO

USE master;
GO

IF NOT EXISTS (SELECT 1 FROM sys.server_principals WHERE name = 'app_manos')
    CREATE LOGIN app_manos
    WITH PASSWORD = 'Cambie-Esta-Clave#2026-ManosSolidarias',
         DEFAULT_DATABASE = ManosSolidariasDB_V19,
         CHECK_POLICY = ON,
         CHECK_EXPIRATION = OFF;
GO

ALTER LOGIN app_manos WITH DEFAULT_DATABASE = ManosSolidariasDB_V19;
GO

USE ManosSolidariasDB_V19;
GO

IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = 'app_manos')
    CREATE USER app_manos FOR LOGIN app_manos;
GO
ALTER ROLE rol_aplicacion ADD MEMBER app_manos;
GO
