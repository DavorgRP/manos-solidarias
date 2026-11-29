# Registro de cambios

Todas las versiones de la base de datos `ManosSolidariasDB` y de la aplicación Manos Solidarias. El formato sigue la propuesta de *Keep a Changelog* (Lacan, s. f.): la versión más reciente va primero.

## V11 de la aplicación · noviembre de 2026 (versión actual)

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
