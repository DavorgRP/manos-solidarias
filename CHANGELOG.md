# Registro de cambios

Todas las versiones de la base de datos `ManosSolidariasDB` y de la aplicación Manos Solidarias. El formato sigue la propuesta de *Keep a Changelog* (Lacan, s. f.): la versión más reciente va primero.

## V19 de la aplicación y de la base de datos · diciembre de 2026 (versión actual)

Usa la base **ManosSolidariasDB_V19**.

### Base de datos
- La tabla `ConfiguracionSeguridad` ya no está suelta: tiene `IdUsuarioModifica` y `FechaModificacion`, con la clave foránea `FK_ConfiguracionSeguridad_Usuarios` y su índice. Las 24 tablas quedan unidas por 40 claves foráneas.
- Procedimientos nuevos: `sp_ListarConfiguracionSeguridad`, `sp_ObtenerConfiguracionSeguridad` y `sp_ModificarConfiguracionSeguridad` (solo el Administrador; rangos válidos, errores 50064 a 50066, y anota en el Historial).
- `sp_RegistrarArticulo` acepta a cualquier usuario activo para registrar un producto nuevo al recibir una donación (errores 50061 a 50063 para nombre repetido, usuario inactivo o categoría inválida).
- El script 3 agrega pruebas de lo nuevo y la consulta de claves foráneas por tabla.
- Totales: 24 tablas, 39 índices, 20 funciones, 148 procedimientos, 1 trigger y 61 mensajes de error propios.

### Aplicación C#
- **Donaciones:** botón **+ Nuevo** junto a Artículo (`FormArticuloNuevo`) y botones **Donaciones registradas**, **Donantes** y **Artículos**.
- **Exportar a Excel en todo el sistema:** `Exportador` crea un libro `.xlsx` real con encabezado de color, filtros, primera fila fija y fechas con formato (también CSV).
- `FormListado` (nuevo): listados con buscador, contador y detalle del registro elegido (familias con integrantes, donaciones con productos, entregas con productos).
- **Mantenimiento → Configuración de seguridad** (solo el Administrador).
- Corregido: el aviso de cierre por inactividad decía "1 minutos".
- Versión 19.0.0; 41 archivos de código.

## V15 a V18 de la aplicación · diciembre de 2026

Rediseño de la interfaz, sin cambiar las reglas del negocio:
- Identidad verde petróleo y jade con contraste revisado.
- Ventana de acceso renovada, cabecera adaptable y menú con marcador del módulo activo.
- Panel de inicio con seis indicadores reales que llevan directamente a la tarea.
- Tarjetas, tablas y ventanas de mensaje propias (`FormMensaje`) en lugar de los cuadros de Windows.
- El restablecimiento de los usuarios de prueba pasa al final del script 3; la base sigue con tres scripts.

## V14 de la aplicación y de la base de datos · diciembre de 2026

Versión de rendimiento:
- **Índices** con nombre `IX_Tabla_Columna` en las claves foráneas y en las columnas más filtradas.
- Tres funciones que devuelven una tabla calculan todo de una sola vez: `fn_StockLotes`, `fn_StockArticulos` y `fn_PrioridadFamilias`.
- Filtros de fecha por rangos para aprovechar los índices.
- Los avisos se cargan en segundo plano, sin congelar la ventana.
- La base se crea completa con sus tres scripts y ya no depende de versiones anteriores.
- Los resultados son los mismos que en la V13: la comparación de ambas versiones dio 0 diferencias.

## V13 de la aplicación y de la base de datos · diciembre de 2026

Versión de orden: usa la base **ManosSolidariasDB_V13**, con la misma estructura y las mismas reglas que la V12.

### Base de datos
- Los scripts pasan de cinco a **tres**: `1_Creacion` (todo lo que crea estructura, incluida la cuenta `app_manos` que antes estaba en `4_Seguridad_Servidor`), `2_Datos` (todas las inserciones) y `3_Consultas` (todas las consultas y pruebas, incluidas la revisión de permisos y la revisión de una base V10 que antes estaba en `5_Revisar_Base_Anterior`).
- Cada uno de los 145 procedimientos, las 17 funciones y el trigger lleva un **encabezado** con su nombre, módulo, qué hace, parámetros, qué devuelve, quién puede usarlo, sus códigos de error y si anota en el Historial.

### Aplicación C#
- Se conecta a `ManosSolidariasDB_V13` y su versión es 13.0.0. El código C# sigue sin comentarios.
- El verde de la interfaz es más oscuro (15, 118, 70) para cumplir el contraste mínimo de 4,5:1 de las pautas WCAG.

## V12 de la aplicación y de la base de datos · diciembre de 2026

Versión dedicada a la **seguridad del ingreso y de las contraseñas**, a pedido del docente de Programación. Usa la base **ManosSolidariasDB_V12**.

### Base de datos
- **Contraseñas con sal y PBKDF2**: `Usuarios` tiene `ContrasenaSal` (16 bytes aleatorios por usuario) e `Iteraciones` (600 000). La base guarda `SHA2_256` del hash PBKDF2 que calcula el programa; la contraseña escrita nunca llega a la base.
- `sp_ObtenerSal` (nuevo): entrega la sal del usuario, o una sal inventada si el usuario no existe, para no revelar qué usuarios existen.
- **Bloqueo**: `IntentosFallidos` y `BloqueadoHasta`; después de 5 intentos fallidos la cuenta se bloquea 15 minutos. `sp_DesbloquearUsuario` (nuevo) quita el bloqueo.
- **Contraseña temporal**: `DebeCambiarContrasena` obliga a cambiarla en el primer ingreso. `sp_CambiarContrasena` pide el hash de la contraseña actual cuando el usuario cambia la suya (error 50057).
- **Nombres prohibidos**: `fn_NombreUsuarioProhibido` y `CK_Usuarios_NombreUsuarioPermitido` (admin, root, sa, etc.; error 50056).
- Tabla nueva **`ConfiguracionSeguridad`**: intentos, minutos de bloqueo, minutos de inactividad y repeticiones.
- **Historial inalterable**: trigger `TR_Historial_SoloAgregar` (error 50060). Acciones nuevas: `Intento fallido`, `Bloqueo`, `Desbloqueo` y `Cierre de sesión` (`sp_CerrarSesion`, nuevo).
- `rol_aplicacion` con **DENY** sobre las tablas: solo ejecuta procedimientos.
- Los 20 procedimientos `sp_Eliminar…` y `sp_ValidarEliminacion` reciben `@ContrasenaHash` en lugar de la contraseña.
- `2_Datos` ya no contiene contraseñas escritas: solo sal y hash en hexadecimal.
- Scripts nuevos: `4_Seguridad_Servidor` (cuenta `app_manos` solo con permiso de ejecutar) y `5_Revisar_Base_Anterior` (busca usuarios como `admin` / `admin12345` en una base V10).
- Se retiró `4_Actualizar_ManosSolidariasDB_V10.sql`: el script 1 de la V12 ya trae esos procedimientos.

### Código
- Los scripts SQL y el código C# ya no llevan comentarios; las explicaciones están en `documentacion/` y en los README.

### Aplicación C#
- `Datos/Seguridad.cs` (nuevo): sal aleatoria, PBKDF2-SHA256 y reglas de contraseña (10 caracteres con mayúscula, minúscula, número y símbolo, o frase de 15 o más; sin el nombre de usuario, sin secuencias y sin palabras débiles).
- **Inicio de sesión**: envía solo el hash, mensaje único para cualquier error, espera creciente después de cada fallo y aviso de Bloq Mayús.
- `FormCambiarContrasena` (nuevo): cambio obligatorio de la contraseña temporal y botón **Mi contraseña** en el menú.
- **Cierre por inactividad** después de 10 minutos (`Datos/Inactividad.cs`).
- Mantenimiento → Usuarios: botón **Desbloquear**; el Administrador solo asigna contraseñas temporales.
- Conexión con `Encrypt=True`; si `conexion.txt` tiene `Password=`, se cifra sola con DPAPI de Windows.
- Los errores técnicos ya no muestran detalles en pantalla: se guardan en `%LOCALAPPDATA%\ManosSolidarias\errores.log` con un código para soporte.

## V11 de la aplicación · noviembre de 2026

Usa la base de datos **ManosSolidariasDB_V10** (la V11 solo cambió el programa).

### Aplicación C#
- **Módulo Mantenimiento**: CRUD de las 23 tablas desde una sola pantalla (Nuevo, Modificar, Eliminar, Buscar).
- **Familias**: la ventana de registro pregunta si la familia vive en **Casa** o en **Departamento** y muestra solo los campos que corresponden. Botones para modificar y eliminar familias e integrantes.
- **Inventario**: pestaña **Lotes** con el N.º de lote y su **tipo** (Vigente, Por vencer, Vencido, No perecedero) con colores; se puede dar de baja **cualquier** lote con el motivo "Dañado o defectuoso".
- **Eliminación segura**: ventana de confirmación con motivo, contraseña y casilla "Entiendo que el registro se eliminará".
- **Notificaciones** que llevan directamente a la tarea (doble clic) y botón de alerta en la barra superior.
- **Autocompletado** de zonas, calles y edificios ya registrados.
- **Diseño renovado** blanco y rojo, con colores de acento.
- La conexión se cambia en `conexion.txt`, sin volver a compilar.

### Base de datos (ajuste de esta entrega)
- Se unió en un solo `1_Creacion` la versión con columna `Dirección` en `sp_ListarSucursales`, `sp_ListarInstituciones` y `sp_FamiliasPorAtender` con los procedimientos `sp_LotesSucursal` y `sp_ListarInstitucionesCompleto`.
- `3_Consultas` prueba también `sp_LotesSucursal`.
- `4_Actualizar` agrega los dos procedimientos a una base V10 ya creada, sin borrar datos.

## V10 de la base de datos · noviembre de 2026
- **Dirección detallada** en `Familias`, `Sucursales` e `Instituciones`: `Zona`, `Calle`, `NumeroPuerta`, `TipoInmueble`, `NombreEdificio`, `Piso`, `NumeroDepartamento` y `ReferenciaDireccion`.
- **Familias: Casa o Departamento** (`CK_Familias_Vivienda`): si es Departamento exige edificio, piso y número; si es Casa no deja llenarlos.
- Funciones nuevas: `fn_DireccionCompleta`, `fn_DireccionFamilia`, `fn_DireccionSucursal` y `fn_DireccionInstitucion`.
- **CRUD completo**: procedimientos `sp_Registrar…`, `sp_Listar…`, `sp_Obtener…`, `sp_Modificar…` y `sp_Eliminar…` para cada tabla.
- **Eliminación protegida** (`sp_ValidarEliminacion`): permiso según el rol, contraseña (error 50041), motivo de al menos 10 caracteres (error 50042) y revisión de datos relacionados. Usuarios y sucursales con movimientos se **desactivan** en lugar de borrarse.
- El `Historial` registra también `Modificación` y `Eliminación` (`sp_AnotarHistorial`) y no se puede editar ni borrar.
- Totales: 23 tablas, 16 funciones, 142 procedimientos y 52 mensajes de error propios.

## V8
- Primera versión con CRUD de todas las tablas (base para la V10).

## V6
- **Todas las tablas quedan relacionadas.** `NivelesPrioridad` se conecta con `Familias` mediante `IdNivelAjustado` y `MotivoAjuste`.
- **Nueva tabla `Historial`** y **roles jerárquicos** (`Roles.NivelJerarquico`; errores 50021 y 50022).
- Notificaciones según el rol y corrección de controles encimados (escalado por DPI).

## V5
- Usuarios definitivos del equipo con contraseñas cifradas.

## V4
- Inventario por **lotes con fecha de vencimiento**, registro de bajas y regla FEFO.
- Instituciones beneficiarias, emergencias y campañas.

## V3
- Base de datos **escalable a toda Bolivia** y **transferencias entre sucursales**.

## V2
- Simplificada en tres scripts (creación, datos y consultas).

## V1
- Primera versión de la base de datos para la ONG.

## Referencias

Lacan, O. (s. f.). *Mantenga un registro de cambios* (versión 1.1.0). Keep a Changelog. https://keepachangelog.com/es-ES/1.1.0/
