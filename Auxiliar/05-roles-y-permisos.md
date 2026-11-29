# 05 · Roles, permisos, eliminación protegida, notificaciones e historial

## 1. Jerarquía de roles

| Nivel | Rol | Alcance | Qué puede hacer |
|---|---|---|---|
| 1 | Administrador | Nacional | Todo lo del Supervisor; además administra departamentos, municipios, comunidades, sucursales, roles, usuarios y niveles de prioridad |
| 2 | Supervisor | Su sucursal | Dar de baja productos, enviar o rechazar transferencias, ajustar prioridades, administrar familias, instituciones, emergencias, campañas, categorías, artículos y donantes |
| 3 | Empleado | Operativo | Registrar familias, integrantes, donaciones y entregas; pedir y recibir transferencias; modificar o eliminar solo lo que él registró |

## 2. Eliminación protegida (V10)

Toda eliminación pide **motivo** (mínimo 10 caracteres) y la **contraseña** del usuario (`sp_ValidarEliminacion`), revisa datos relacionados y queda en el historial.

| Quién puede eliminar | Tablas |
|---|---|
| Solo Administrador (error 50021) | Departamentos, Municipios, Comunidades, Sucursales*, Roles, Usuarios*, NivelesPrioridad |
| Supervisor o Administrador (error 50022) | Familias, Integrantes, Instituciones, Emergencias, Campañas, Categorías, Artículos, Donantes, Bajas |
| Quien lo registró, o un Supervisor (error 50036) | Donaciones, Lotes, Entregas, DetalleEntrega, Transferencias, DetalleTransferencia |
| Nadie | Historial (no se edita ni se borra) |

\* Si tienen movimientos, no se borran: quedan **desactivados**.

![Ventana de confirmación para eliminar](img/v11_confirmar_eliminar.png)

## 3. Notificaciones al iniciar sesión

`sp_NotificacionesUsuario` devuelve avisos distintos según el nivel. En la V11, al hacer doble clic en un aviso, el sistema abre el módulo y la pestaña exacta de la tarea.

![Notificaciones del Administrador](img/v11_notificaciones.png)

## 4. Historial de actividades

`Historial` guarda inicios de sesión, registros, entregas, bajas, transferencias, ajustes, **modificaciones** y **eliminaciones** (con su motivo). Por privacidad, la descripción no incluye nombres de integrantes.

| Rol | Ve en la pantalla Historial |
|---|---|
| Administrador | Las acciones de todos los usuarios de todas las sucursales |
| Supervisor | Sus acciones y las de los empleados de su sucursal |
| Empleado | Solo sus propias acciones |
