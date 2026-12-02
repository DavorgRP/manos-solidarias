# 02 · Base de datos ManosSolidariasDB_V13

Base de datos relacional en SQL Server con 24 tablas, 17 funciones, 145 procedimientos almacenados y 1 trigger. Todas las restricciones tienen nombre explícito (PK_, FK_, UQ_, CK_, DF_). Las columnas marcadas con **(V10)** son las de la dirección detallada y las marcadas con **(V12)**, las de la seguridad de las contraseñas (ver [08 · Seguridad](08-seguridad.md)).

## 1. Modelo entidad-relación general

![Modelo entidad-relación general](img/er_general.png)

El diseño sigue el modelo entidad-relación de Chen (1976) y está normalizado hasta la tercera forma normal: el stock y la prioridad no se guardan, se calculan con funciones a partir de los movimientos (Elmasri y Navathe, 2007).

## 2. Módulos y diccionario de datos

### Módulo 1 · Territorio, seguridad e historial

![Módulo 1 · Territorio, seguridad e historial](img/er_modulo1.png)

#### Departamentos

Los 9 departamentos de Bolivia. Es el nivel más alto del territorio.

| Columna | Tipo | Nulo | Clave | Valor por defecto |
|---|---|---|---|---|
| IdDepartamento | INT IDENTITY | NOT NULL | PK |  |
| NombreDepartamento | VARCHAR(30) | NOT NULL | UQ |  |

#### Municipios

Municipios de cada departamento.

| Columna | Tipo | Nulo | Clave | Valor por defecto |
|---|---|---|---|---|
| IdMunicipio | INT IDENTITY | NOT NULL | PK |  |
| IdDepartamento | INT | NOT NULL | FK → Departamentos, UQ |  |
| NombreMunicipio | VARCHAR(60) | NOT NULL | UQ |  |

#### Comunidades

Comunidades, zonas o barrios de cada municipio donde viven las familias. EsRural suma puntaje de prioridad.

| Columna | Tipo | Nulo | Clave | Valor por defecto |
|---|---|---|---|---|
| IdComunidad | INT IDENTITY | NOT NULL | PK |  |
| IdMunicipio | INT | NOT NULL | FK → Municipios, UQ |  |
| NombreComunidad | VARCHAR(80) | NOT NULL | UQ |  |
| EsRural | BIT | NOT NULL |  | 0 |

#### Sucursales

Oficinas de Cáritas. La dirección va detallada: zona, calle, número de puerta, tipo de inmueble y, si es edificio, nombre, piso y departamento.

| Columna | Tipo | Nulo | Clave | Valor por defecto |
|---|---|---|---|---|
| IdSucursal | INT IDENTITY | NOT NULL | PK |  |
| IdMunicipio | INT | NOT NULL | FK → Municipios |  |
| NombreSucursal | VARCHAR(80) | NOT NULL | UQ |  |
| Zona **(V10)** | VARCHAR(60) | NOT NULL |  |  |
| Calle **(V10)** | VARCHAR(80) | NOT NULL |  |  |
| NumeroPuerta **(V10)** | VARCHAR(10) | NOT NULL |  |  |
| TipoInmueble **(V10)** | VARCHAR(15) | NOT NULL |  | 'Casa' |
| NombreEdificio **(V10)** | VARCHAR(60) | NULL |  |  |
| Piso **(V10)** | VARCHAR(10) | NULL |  |  |
| NumeroDepartamento **(V10)** | VARCHAR(10) | NULL |  |  |
| ReferenciaDireccion **(V10)** | VARCHAR(150) | NULL |  |  |
| Telefono | VARCHAR(8) | NULL |  |  |
| Activo | BIT | NOT NULL |  | 1 |
| FechaApertura | DATETIME | NOT NULL |  | SYSDATETIME() |

Reglas (CHECK): `CK_Sucursales_Direccion`, `CK_Sucursales_TipoInmueble`, `CK_Sucursales_Edificio`, `CK_Sucursales_Telefono`.

#### Roles

Roles del sistema. NivelJerarquico: 1 = Administrador, 2 = Supervisor, 3 = Empleado.

| Columna | Tipo | Nulo | Clave | Valor por defecto |
|---|---|---|---|---|
| IdRol | INT IDENTITY | NOT NULL | PK |  |
| NombreRol | VARCHAR(30) | NOT NULL | UQ |  |
| NivelJerarquico | INT | NOT NULL | UQ |  |
| Descripcion | VARCHAR(250) | NOT NULL |  |  |

Reglas (CHECK): `CK_Roles_NivelJerarquico`.

#### Usuarios

Personas que usan el sistema (V12).
   La contraseña NO se guarda: se guarda ContrasenaHash = SHA2_256(PBKDF2(contraseña, sal, Iteraciones)).
   ContrasenaSal: 16 bytes aleatorios propios de cada usuario, para que dos contraseñas iguales den hashes distintos.
   IntentosFallidos y BloqueadoHasta: bloqueo temporal después de varios intentos fallidos.
   DebeCambiarContrasena = 1: al ingresar, el programa le obliga a escribir una contraseña nueva.
   Activo = 0 significa usuario dado de baja.

| Columna | Tipo | Nulo | Clave | Valor por defecto |
|---|---|---|---|---|
| IdUsuario | INT IDENTITY | NOT NULL | PK |  |
| IdRol | INT | NOT NULL | FK → Roles |  |
| IdSucursal | INT | NOT NULL | FK → Sucursales |  |
| NombreUsuario | VARCHAR(30) | NOT NULL | UQ |  |
| Nombres | VARCHAR(60) | NOT NULL |  |  |
| Apellidos | VARCHAR(80) | NOT NULL |  |  |
| ContrasenaHash | VARBINARY(32) | NOT NULL |  |  |
| ContrasenaSal **(V12)** | VARBINARY(16) | NOT NULL |  |  |
| Iteraciones **(V12)** | INT | NOT NULL |  | 600000 |
| IntentosFallidos **(V12)** | INT | NOT NULL |  | 0 |
| BloqueadoHasta **(V12)** | DATETIME | NULL |  |  |
| DebeCambiarContrasena **(V12)** | BIT | NOT NULL |  | 1 |
| FechaCambioContrasena **(V12)** | DATETIME | NOT NULL |  | SYSDATETIME() |
| UltimoIngreso **(V12)** | DATETIME | NULL |  |  |
| Activo | BIT | NOT NULL |  | 1 |
| FechaCreacion | DATETIME | NOT NULL |  | SYSDATETIME() |

Reglas (CHECK): `CK_Usuarios_NombreUsuario`, `CK_Usuarios_ContrasenaHash`, `CK_Usuarios_ContrasenaSal`, `CK_Usuarios_Iteraciones`, `CK_Usuarios_IntentosFallidos`, `CK_Usuarios_NombreUsuarioPermitido` (V12, usa `fn_NombreUsuarioProhibido`).

#### ConfiguracionSeguridad

Parámetros de seguridad del sistema (V12). Tiene una sola fila (IdConfiguracion = 1).
   ClaveSalFalsa: secreto aleatorio que sirve para inventar una "sal" creíble cuando alguien
   escribe un usuario que no existe; así no se puede averiguar qué usuarios existen.

| Columna | Tipo | Nulo | Clave | Valor por defecto |
|---|---|---|---|---|
| IdConfiguracion **(V12)** | INT | NOT NULL | PK | 1 |
| MaximoIntentos **(V12)** | INT | NOT NULL |  | 5 |
| MinutosBloqueo **(V12)** | INT | NOT NULL |  | 15 |
| MinutosInactividad **(V12)** | INT | NOT NULL |  | 10 |
| IteracionesPorDefecto **(V12)** | INT | NOT NULL |  | 600000 |
| ClaveSalFalsa **(V12)** | VARBINARY(32) | NOT NULL |  | CRYPT_GEN_RANDOM(32) |

Reglas (CHECK): `CK_ConfiguracionSeguridad_IdConfiguracion`, `CK_ConfiguracionSeguridad_MaximoIntentos`, `CK_ConfiguracionSeguridad_MinutosBloqueo`, `CK_ConfiguracionSeguridad_MinutosInactividad`, `CK_ConfiguracionSeguridad_IteracionesPorDefecto`.

#### Historial

Bitácora de auditoría: quién hizo qué y cuándo. Incluye modificaciones y eliminaciones con su motivo. No se edita ni se borra.

| Columna | Tipo | Nulo | Clave | Valor por defecto |
|---|---|---|---|---|
| IdHistorial | INT IDENTITY | NOT NULL | PK |  |
| IdUsuario | INT | NOT NULL | FK → Usuarios |  |
| IdSucursal | INT | NOT NULL | FK → Sucursales |  |
| FechaHora | DATETIME | NOT NULL |  | SYSDATETIME() |
| Modulo | VARCHAR(20) | NOT NULL |  |  |
| Accion | VARCHAR(30) | NOT NULL |  |  |
| IdRegistro | INT | NULL |  |  |
| Descripcion | VARCHAR(400) | NOT NULL |  |  |

Reglas (CHECK): `CK_Historial_Modulo`, `CK_Historial_Accion`.

Trigger (V12): `TR_Historial_SoloAgregar` rechaza cualquier `UPDATE` o `DELETE` (error 50060).

### Módulo 2 · Beneficiarios y emergencias

![Módulo 2 · Beneficiarios y emergencias](img/er_modulo2.png)

#### NivelesPrioridad

Rangos de puntaje que definen la prioridad de una familia (Baja, Media, Alta, Crítica).

| Columna | Tipo | Nulo | Clave | Valor por defecto |
|---|---|---|---|---|
| IdNivel | INT IDENTITY | NOT NULL | PK |  |
| NombreNivel | VARCHAR(20) | NOT NULL | UQ |  |
| PuntajeMinimo | INT | NOT NULL |  |  |
| PuntajeMaximo | INT | NOT NULL |  |  |

Reglas (CHECK): `CK_NivelesPrioridad_Rango`.

#### Familias

Familias beneficiarias. La dirección va detallada para poder encontrarlas al entregar la ayuda. TipoInmueble tiene dos opciones: Casa (zona, calle y número de casa) o Departamento (además: nombre del edificio, piso y número de departamento).

| Columna | Tipo | Nulo | Clave | Valor por defecto |
|---|---|---|---|---|
| IdFamilia | INT IDENTITY | NOT NULL | PK |  |
| IdComunidad | INT | NOT NULL | FK → Comunidades |  |
| Zona **(V10)** | VARCHAR(60) | NOT NULL |  |  |
| Calle **(V10)** | VARCHAR(80) | NOT NULL |  |  |
| NumeroPuerta **(V10)** | VARCHAR(10) | NOT NULL |  |  |
| TipoInmueble **(V10)** | VARCHAR(15) | NOT NULL |  | 'Casa' |
| NombreEdificio **(V10)** | VARCHAR(60) | NULL |  |  |
| Piso **(V10)** | VARCHAR(10) | NULL |  |  |
| NumeroDepartamento **(V10)** | VARCHAR(10) | NULL |  |  |
| ReferenciaDireccion **(V10)** | VARCHAR(150) | NULL |  |  |
| Telefono | VARCHAR(8) | NULL |  |  |
| IdUsuarioRegistro | INT | NOT NULL | FK → Usuarios |  |
| FechaRegistro | DATETIME | NOT NULL |  | SYSDATETIME() |
| IdNivelAjustado | INT | NULL | FK → NivelesPrioridad |  |
| MotivoAjuste | VARCHAR(200) | NULL |  |  |

Reglas (CHECK): `CK_Familias_Direccion`, `CK_Familias_TipoInmueble`, `CK_Familias_Vivienda`, `CK_Familias_Telefono`, `CK_Familias_Ajuste`.

#### Integrantes

Personas que forman cada familia. De sus datos se calcula el puntaje de prioridad.

| Columna | Tipo | Nulo | Clave | Valor por defecto |
|---|---|---|---|---|
| IdIntegrante | INT IDENTITY | NOT NULL | PK |  |
| IdFamilia | INT | NOT NULL | FK → Familias |  |
| Nombres | VARCHAR(60) | NOT NULL |  |  |
| Apellidos | VARCHAR(80) | NOT NULL |  |  |
| Documento | VARCHAR(20) | NOT NULL | UQ |  |
| FechaNacimiento | DATE | NOT NULL |  |  |
| Sexo | CHAR(1) | NOT NULL |  |  |
| EsJefeHogar | BIT | NOT NULL |  | 0 |
| TieneEnfermedad | BIT | NOT NULL |  | 0 |
| TieneDiscapacidad | BIT | NOT NULL |  | 0 |

Reglas (CHECK): `CK_Integrantes_Documento`, `CK_Integrantes_FechaNacimiento`, `CK_Integrantes_Sexo`.

#### Instituciones

Hogares, comedores y otros centros que también reciben ayuda. Llevan la misma dirección detallada.

| Columna | Tipo | Nulo | Clave | Valor por defecto |
|---|---|---|---|---|
| IdInstitucion | INT IDENTITY | NOT NULL | PK |  |
| IdComunidad | INT | NOT NULL | FK → Comunidades |  |
| NombreInstitucion | VARCHAR(100) | NOT NULL | UQ |  |
| TipoInstitucion | VARCHAR(40) | NOT NULL |  |  |
| PersonasAtendidas | INT | NOT NULL |  |  |
| Zona **(V10)** | VARCHAR(60) | NOT NULL |  |  |
| Calle **(V10)** | VARCHAR(80) | NOT NULL |  |  |
| NumeroPuerta **(V10)** | VARCHAR(10) | NOT NULL |  |  |
| TipoInmueble **(V10)** | VARCHAR(15) | NOT NULL |  | 'Casa' |
| NombreEdificio **(V10)** | VARCHAR(60) | NULL |  |  |
| Piso **(V10)** | VARCHAR(10) | NULL |  |  |
| NumeroDepartamento **(V10)** | VARCHAR(10) | NULL |  |  |
| ReferenciaDireccion **(V10)** | VARCHAR(150) | NULL |  |  |
| Telefono | VARCHAR(8) | NULL |  |  |

Reglas (CHECK): `CK_Instituciones_Direccion`, `CK_Instituciones_TipoInmueble`, `CK_Instituciones_Edificio`, `CK_Instituciones_TipoInstitucion`, `CK_Instituciones_PersonasAtendidas`, `CK_Instituciones_Telefono`.

#### Emergencias

Desastres o situaciones de emergencia por municipio. FechaFin NULL = emergencia activa.

| Columna | Tipo | Nulo | Clave | Valor por defecto |
|---|---|---|---|---|
| IdEmergencia | INT IDENTITY | NOT NULL | PK |  |
| IdMunicipio | INT | NOT NULL | FK → Municipios |  |
| NombreEmergencia | VARCHAR(100) | NOT NULL | UQ |  |
| TipoEmergencia | VARCHAR(30) | NOT NULL |  |  |
| NivelAlerta | VARCHAR(10) | NOT NULL |  |  |
| FechaInicio | DATE | NOT NULL |  |  |
| FechaFin | DATE | NULL |  |  |

Reglas (CHECK): `CK_Emergencias_TipoEmergencia`, `CK_Emergencias_NivelAlerta`, `CK_Emergencias_Fechas`.

### Módulo 3 · Donaciones e inventario

![Módulo 3 · Donaciones e inventario](img/er_modulo3.png)

#### Campanas

Campañas de recolección de una sucursal, con o sin emergencia asociada.

| Columna | Tipo | Nulo | Clave | Valor por defecto |
|---|---|---|---|---|
| IdCampana | INT IDENTITY | NOT NULL | PK |  |
| IdSucursal | INT | NOT NULL | FK → Sucursales |  |
| IdEmergencia | INT | NULL | FK → Emergencias |  |
| NombreCampana | VARCHAR(100) | NOT NULL | UQ |  |
| FechaInicio | DATE | NOT NULL |  |  |
| FechaFin | DATE | NULL |  |  |

Reglas (CHECK): `CK_Campanas_Fechas`.

#### Categorias

Categorías de los artículos del inventario.

| Columna | Tipo | Nulo | Clave | Valor por defecto |
|---|---|---|---|---|
| IdCategoria | INT IDENTITY | NOT NULL | PK |  |
| NombreCategoria | VARCHAR(50) | NOT NULL | UQ |  |

#### Articulos

Catálogo de artículos que se reciben y entregan.

| Columna | Tipo | Nulo | Clave | Valor por defecto |
|---|---|---|---|---|
| IdArticulo | INT IDENTITY | NOT NULL | PK |  |
| IdCategoria | INT | NOT NULL | FK → Categorias |  |
| NombreArticulo | VARCHAR(80) | NOT NULL | UQ |  |
| Unidad | VARCHAR(10) | NOT NULL |  |  |
| EsPerecedero | BIT | NOT NULL |  | 0 |
| StockMinimo | DECIMAL(10,2) | NOT NULL |  | 0 |

Reglas (CHECK): `CK_Articulos_Unidad`, `CK_Articulos_StockMinimo`.

#### Donantes

Personas, empresas u organizaciones que donan.

| Columna | Tipo | Nulo | Clave | Valor por defecto |
|---|---|---|---|---|
| IdDonante | INT IDENTITY | NOT NULL | PK |  |
| NombreDonante | VARCHAR(120) | NOT NULL | UQ |  |
| TipoDonante | VARCHAR(30) | NOT NULL |  |  |
| Telefono | VARCHAR(8) | NULL |  |  |
| Correo | VARCHAR(100) | NULL |  |  |

Reglas (CHECK): `CK_Donantes_TipoDonante`, `CK_Donantes_Telefono`, `CK_Donantes_Correo`.

#### Donaciones

Cada donación recibida en una sucursal. IdDonante NULL = donación anónima.

| Columna | Tipo | Nulo | Clave | Valor por defecto |
|---|---|---|---|---|
| IdDonacion | INT IDENTITY | NOT NULL | PK |  |
| IdDonante | INT | NULL | FK → Donantes |  |
| IdSucursal | INT | NOT NULL | FK → Sucursales |  |
| IdUsuario | INT | NOT NULL | FK → Usuarios |  |
| IdCampana | INT | NULL | FK → Campanas |  |
| FechaDonacion | DATETIME | NOT NULL |  | SYSDATETIME() |
| MontoDinero | DECIMAL(10,2) | NOT NULL |  | 0 |
| Observacion | VARCHAR(200) | NULL |  |  |

Reglas (CHECK): `CK_Donaciones_MontoDinero`.

#### Lotes

Productos que entran al inventario con cada donación. El stock se calcula a partir de los lotes.

| Columna | Tipo | Nulo | Clave | Valor por defecto |
|---|---|---|---|---|
| IdLote | INT IDENTITY | NOT NULL | PK |  |
| IdDonacion | INT | NOT NULL | FK → Donaciones |  |
| IdArticulo | INT | NOT NULL | FK → Articulos |  |
| Cantidad | DECIMAL(10,2) | NOT NULL |  |  |
| FechaVencimiento | DATE | NULL |  |  |

Reglas (CHECK): `CK_Lotes_Cantidad`.

#### Bajas

Productos retirados del inventario por vencimiento, daño o pérdida.

| Columna | Tipo | Nulo | Clave | Valor por defecto |
|---|---|---|---|---|
| IdBaja | INT IDENTITY | NOT NULL | PK |  |
| IdLote | INT | NOT NULL | FK → Lotes |  |
| IdSucursal | INT | NOT NULL | FK → Sucursales |  |
| IdUsuario | INT | NOT NULL | FK → Usuarios |  |
| Cantidad | DECIMAL(10,2) | NOT NULL |  |  |
| Motivo | VARCHAR(20) | NOT NULL |  |  |
| FechaBaja | DATETIME | NOT NULL |  | SYSDATETIME() |
| Observacion | VARCHAR(200) | NULL |  |  |

Reglas (CHECK): `CK_Bajas_Cantidad`, `CK_Bajas_Motivo`.

### Módulo 4 · Entregas y transferencias

![Módulo 4 · Entregas y transferencias](img/er_modulo4.png)

#### Entregas

Entregas de ayuda a una familia o a una institución (una de las dos, nunca ambas).

| Columna | Tipo | Nulo | Clave | Valor por defecto |
|---|---|---|---|---|
| IdEntrega | INT IDENTITY | NOT NULL | PK |  |
| IdFamilia | INT | NULL | FK → Familias |  |
| IdInstitucion | INT | NULL | FK → Instituciones |  |
| IdSucursal | INT | NOT NULL | FK → Sucursales |  |
| IdUsuario | INT | NOT NULL | FK → Usuarios |  |
| IdEmergencia | INT | NULL | FK → Emergencias |  |
| FechaEntrega | DATETIME | NOT NULL |  | SYSDATETIME() |
| Observacion | VARCHAR(200) | NULL |  |  |

Reglas (CHECK): `CK_Entregas_Beneficiario`.

#### DetalleEntrega

Productos (lotes) y cantidades de cada entrega.

| Columna | Tipo | Nulo | Clave | Valor por defecto |
|---|---|---|---|---|
| IdDetalleEntrega | INT IDENTITY | NOT NULL | PK |  |
| IdEntrega | INT | NOT NULL | FK → Entregas, UQ |  |
| IdLote | INT | NOT NULL | FK → Lotes, UQ |  |
| Cantidad | DECIMAL(10,2) | NOT NULL |  |  |

Reglas (CHECK): `CK_DetalleEntrega_Cantidad`.

#### Transferencias

Pedidos de recursos entre sucursales. Estados: Solicitada, Enviada, Recibida, Rechazada.

| Columna | Tipo | Nulo | Clave | Valor por defecto |
|---|---|---|---|---|
| IdTransferencia | INT IDENTITY | NOT NULL | PK |  |
| IdSucursalOrigen | INT | NOT NULL | FK → Sucursales |  |
| IdSucursalDestino | INT | NOT NULL | FK → Sucursales |  |
| Motivo | VARCHAR(200) | NOT NULL |  |  |
| Estado | VARCHAR(15) | NOT NULL |  | 'Solicitada' |
| IdUsuarioSolicita | INT | NOT NULL | FK → Usuarios |  |
| FechaSolicitud | DATETIME | NOT NULL |  | SYSDATETIME() |
| IdUsuarioResponde | INT | NULL | FK → Usuarios |  |
| FechaRespuesta | DATETIME | NULL |  |  |
| IdUsuarioRecibe | INT | NULL | FK → Usuarios |  |
| FechaRecepcion | DATETIME | NULL |  |  |

Reglas (CHECK): `CK_Transferencias_Sucursales`, `CK_Transferencias_Estado`.

#### DetalleTransferencia

Lotes y cantidades de cada transferencia.

| Columna | Tipo | Nulo | Clave | Valor por defecto |
|---|---|---|---|---|
| IdDetalleTransferencia | INT IDENTITY | NOT NULL | PK |  |
| IdTransferencia | INT | NOT NULL | FK → Transferencias, UQ |  |
| IdLote | INT | NOT NULL | FK → Lotes, UQ |  |
| Cantidad | DECIMAL(10,2) | NOT NULL |  |  |

Reglas (CHECK): `CK_DetalleTransferencia_Cantidad`.

## 3. Funciones

| Función | Para qué sirve |
|---|---|
| `fn_Edad` | Edad en años a partir de la fecha de nacimiento |
| `fn_PuntajeFamilia` | Puntaje de vulnerabilidad P de una familia |
| `fn_NivelPrioridad` | Nivel (Baja, Media, Alta, Crítica) según el puntaje |
| `fn_NivelFamilia` | Nivel final: el ajustado por un Supervisor o el calculado |
| `fn_NivelUsuario` | Nivel jerárquico del usuario (1, 2 o 3) |
| `fn_DepartamentoSucursal` | Departamento al que pertenece una sucursal |
| `fn_DepartamentoComunidad` | Departamento al que pertenece una comunidad |
| `fn_DiasParaVencer` | Días que faltan para que venza un lote (negativo si ya venció) |
| `fn_StockLote` | Stock de un lote en una sucursal, calculado por movimientos |
| `fn_StockVigente` | Stock no vencido de un artículo en una sucursal |
| `fn_StockVencido` | Stock vencido de un artículo en una sucursal |
| `fn_DiasDesdeUltimaEntrega` | Días desde la última ayuda que recibió una familia |
| `fn_DireccionCompleta` | Arma la dirección en una sola línea (V10) |
| `fn_DireccionFamilia` | Dirección completa de una familia (V10) |
| `fn_DireccionSucursal` | Dirección completa de una sucursal (V10) |
| `fn_DireccionInstitucion` | Dirección completa de una institución (V10) |
| `fn_NombreUsuarioProhibido` | Devuelve 1 si el nombre de usuario es fácil de adivinar (admin, root, sa…) (V12) |

## 4. Procedimientos almacenados (145)

**Seguridad del ingreso (V12) (5):** `sp_ObtenerSal`, `sp_IniciarSesion`, `sp_CerrarSesion`, `sp_CambiarContrasena`, `sp_DesbloquearUsuario`.

**Validación y auditoría (V10) (4):** `sp_ValidarDireccion`, `sp_ValidarDireccionFamilia`, `sp_AnotarHistorial`, `sp_ValidarEliminacion`.

**Registrar (21):** `sp_RegistrarUsuario`, `sp_RegistrarMunicipio`, `sp_RegistrarComunidad`, `sp_RegistrarSucursal`, `sp_RegistrarFamilia`, `sp_RegistrarIntegrante`, `sp_RegistrarInstitucion`, `sp_RegistrarEmergencia`, `sp_RegistrarCampana`, `sp_RegistrarDonante`, `sp_RegistrarDonacion`, `sp_AgregarLote`, `sp_RegistrarEntregaFamilia`, `sp_RegistrarEntregaInstitucion`, `sp_AgregarArticuloEntrega`, `sp_AgregarLoteTransferencia`, `sp_RegistrarDepartamento`, `sp_RegistrarRol`, `sp_RegistrarNivelPrioridad`, `sp_RegistrarCategoria`, `sp_RegistrarArticulo`.

**Listar y consultar (64):** `sp_ListarDepartamentos`, `sp_ListarSucursales`, `sp_ListarComunidades`, `sp_ListarInstituciones`, `sp_ListarDonantes`, `sp_EmergenciasActivas`, `sp_StockSucursal`, `sp_LotesDisponibles`, `sp_ProductosPorVencer`, `sp_ProductosVencidos`, `sp_HistorialBajas`, `sp_ArticulosStockBajo`, `sp_ExcedentesDisponibles`, `sp_TransferenciasSucursal`, `sp_DetalleTransferencia`, `sp_BuscarFamilias`, `sp_FamiliasPorAtender`, `sp_HistorialFamilia`, `sp_EntregasPorEmergencia`, `sp_ReporteDonantes`, `sp_ResumenNacional`, `sp_ListarCampanas`, `sp_ListarArticulos`, `sp_ListarIntegrantes`, `sp_ListarNivelesPrioridad`, `sp_ListarRoles`, `sp_ListarHistorial`, `sp_NotificacionesUsuario`, `sp_ObtenerDepartamento`, `sp_ListarMunicipios`, `sp_ObtenerMunicipio`, `sp_ObtenerComunidad`, `sp_ListarTodasSucursales`, `sp_ObtenerSucursal`, `sp_ObtenerRol`, `sp_ListarUsuarios`, `sp_ObtenerUsuario`, `sp_ObtenerNivelPrioridad`, `sp_ListarFamilias`, `sp_ObtenerFamilia`, `sp_ObtenerIntegrante`, `sp_ObtenerInstitucion`, `sp_ListarEmergencias`, `sp_ObtenerEmergencia`, `sp_ListarTodasCampanas`, `sp_ObtenerCampana`, `sp_ListarCategorias`, `sp_ObtenerCategoria`, `sp_ObtenerArticulo`, `sp_ListarDonantesCompleto`, `sp_ObtenerDonante`, `sp_ListarDonaciones`, `sp_ObtenerDonacion`, `sp_ListarLotesDonacion`, `sp_ObtenerLote`, `sp_ListarBajas`, `sp_ObtenerBaja`, `sp_ListarEntregas`, `sp_ObtenerEntrega`, `sp_ListarDetalleEntrega`, `sp_ObtenerTransferencia`, `sp_ListarDetalleTransferencia`, `sp_LotesSucursal`, `sp_ListarInstitucionesCompleto`.

**Modificar (24):** `sp_CerrarEmergencia`, `sp_AjustarPrioridad`, `sp_ModificarDepartamento`, `sp_ModificarMunicipio`, `sp_ModificarComunidad`, `sp_ModificarSucursal`, `sp_ModificarRol`, `sp_ModificarUsuario`, `sp_ModificarNivelPrioridad`, `sp_ModificarFamilia`, `sp_ModificarIntegrante`, `sp_ModificarInstitucion`, `sp_ModificarEmergencia`, `sp_ModificarCampana`, `sp_ModificarCategoria`, `sp_ModificarArticulo`, `sp_ModificarDonante`, `sp_ModificarDonacion`, `sp_ModificarLote`, `sp_ModificarBaja`, `sp_ModificarEntrega`, `sp_ModificarDetalleEntrega`, `sp_ModificarTransferencia`, `sp_ModificarDetalleTransferencia`.

**Eliminar (con motivo y contraseña) (22):** `sp_EliminarDepartamento`, `sp_EliminarMunicipio`, `sp_EliminarComunidad`, `sp_EliminarSucursal`, `sp_EliminarRol`, `sp_EliminarUsuario`, `sp_EliminarNivelPrioridad`, `sp_EliminarFamilia`, `sp_EliminarIntegrante`, `sp_EliminarInstitucion`, `sp_EliminarEmergencia`, `sp_EliminarCampana`, `sp_EliminarCategoria`, `sp_EliminarArticulo`, `sp_EliminarDonante`, `sp_EliminarDonacion`, `sp_EliminarLote`, `sp_EliminarBaja`, `sp_EliminarEntrega`, `sp_EliminarDetalleEntrega`, `sp_EliminarTransferencia`, `sp_EliminarDetalleTransferencia`.

**Movimientos de inventario y transferencias (5):** `sp_DarDeBaja`, `sp_SolicitarTransferencia`, `sp_EnviarTransferencia`, `sp_RechazarTransferencia`, `sp_RecibirTransferencia`.

## 5. Mensajes de error de las reglas del negocio

Los procedimientos detienen la operación con `THROW` y un código propio; la aplicación muestra el mensaje tal cual.

| Código | Mensaje |
|---|---|
| 50001 | La contraseña no llegó en el formato seguro que exige el sistema. |
| 50002 | Esta familia ya tiene un jefe de hogar registrado. |
| 50003 | Este artículo es perecedero: debe registrar su fecha de vencimiento. |
| 50004 | No se puede registrar un producto que ya está vencido. |
| 50005 | La cantidad supera lo que queda de este lote en su sucursal. |
| 50006 | Esta familia ya recibió ayuda hace menos de 7 días. |
| 50007 | Este lote está vencido y no se puede entregar. Debe darse de baja. |
| 50008 | No hay suficiente cantidad en este lote. Elija otro lote o solicite una transferencia. |
| 50009 | Hay otro lote de este artículo que vence antes. Entregue primero ese lote. |
| 50010 | Solo se pueden agregar lotes a una transferencia solicitada. |
| 50011 | No se puede transferir un lote vencido. |
| 50012 | La sucursal de origen no tiene esa cantidad en este lote. |
| 50013 | Solo se puede enviar una transferencia que está en estado Solicitada. |
| 50014 | Solo un usuario de la sucursal de origen puede enviar esta transferencia. |
| 50015 | La transferencia no tiene lotes. |
| 50016 | Algún lote ya no tiene stock suficiente o se venció. |
| 50017 | Solo se puede rechazar una transferencia solicitada. |
| 50018 | Solo la sucursal de origen puede rechazar la transferencia. |
| 50019 | Solo se puede recibir una transferencia que ya fue enviada. |
| 50020 | Solo un usuario de la sucursal de destino puede confirmar la recepción. |
| 50021 | Solo el Administrador puede realizar esta acción. |
| 50022 | Esta acción solo la puede realizar un Supervisor o el Administrador. |
| 50023 | Un Supervisor solo puede ajustar la prioridad de familias de su departamento. |
| 50024 | Escriba un motivo de al menos 10 caracteres para justificar el ajuste. |
| 50025 | El registro que intenta modificar no existe. |
| 50026 | El registro que intenta eliminar no existe. |
| 50030 | No se puede eliminar el artículo porque tiene lotes registrados en el inventario. |
| 50031 | No puede desactivar la sucursal a la que usted pertenece. |
| 50032 | No puede cambiar el nivel jerárquico de su propio rol de Administrador. |
| 50033 | No puede desactivar su propio usuario ni cambiar su propio rol. |
| 50034 | El rango de puntaje se cruza con el de otro nivel de prioridad. |
| 50035 | No se puede marcar como perecedero: hay lotes de este artículo sin fecha de vencimiento. |
| 50036 | Solo puede modificar o eliminar lo que usted registró. Pida ayuda a un Supervisor. |
| 50037 | No se puede reducir tanto la cantidad: parte de este lote ya fue entregada, transferida o dada de baja. |
| 50038 | Solo se puede modificar una transferencia que sigue en estado Solicitada. |
| 50039 | Para cambiar la sucursal de origen primero quite los lotes de la transferencia. |
| 50040 | No se puede eliminar una transferencia que ya fue enviada o recibida. |
| 50041 | La contraseña de confirmación no es correcta. No se eliminó nada. |
| 50042 | Escriba el motivo de la eliminación (al menos 10 caracteres). No se eliminó nada. |
| 50043 | Debe indicar la zona y la calle de la dirección. |
| 50044 | Debe indicar el número de puerta. Si no tiene, escriba S/N. |
| 50045 | El tipo de inmueble debe ser Casa, Edificio, Condominio, Local o Lote. |
| 50046 | Para un edificio o condominio debe indicar su nombre. |
| 50047 | Para un edificio debe indicar el piso. |
| 50048 | El nombre del edificio, el piso y el departamento solo se llenan si el inmueble es Edificio o Condominio. |
| 50049 | Indique si la familia vive en Casa o en Departamento. |
| 50050 | Debe indicar el número de la casa. Si no tiene, escriba S/N. |
| 50051 | Si la familia vive en Casa no se llenan el edificio, el piso ni el número de departamento. |
| 50052 | Debe indicar el número de puerta del edificio sobre la calle. Si no tiene, escriba S/N. |
| 50053 | Si la familia vive en Departamento debe indicar el nombre del edificio. |
| 50054 | Si la familia vive en Departamento debe indicar el piso. |
| 50055 | Si la familia vive en Departamento debe indicar el número de departamento. |
| 50056 | Ese nombre de usuario no está permitido porque es muy fácil de adivinar (por ejemplo admin o root). |
| 50057 | La contraseña actual no es correcta. |
| 50060 | El historial no se puede modificar ni borrar. |

## Referencias

Chen, P. P.-S. (1976). The entity-relationship model: Toward a unified view of data. *ACM Transactions on Database Systems, 1*(1), 9–36. https://doi.org/10.1145/320434.320440

Elmasri, R., y Navathe, S. B. (2007). *Fundamentos de sistemas de bases de datos* (5.ª ed.). Pearson Educación.

Microsoft. (s. f.-a). *CREATE PROCEDURE (Transact-SQL)*. Microsoft Learn. https://learn.microsoft.com/es-es/sql/t-sql/statements/create-procedure-transact-sql

Microsoft. (s. f.-b). *THROW (Transact-SQL)*. Microsoft Learn. https://learn.microsoft.com/es-es/sql/t-sql/language-elements/throw-transact-sql
