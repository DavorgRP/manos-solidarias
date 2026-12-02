# 07 · Casos de prueba

Pruebas incluidas en `base-de-datos/3_Consultas_ManosSolidariasDB_V13.sql`. Se ejecutan en SSMS después de los scripts 1 y 2. "Debe fallar" significa que la base **rechaza** la operación con el mensaje indicado, que es el resultado correcto.

| N.º | Caso | Instrucción | Resultado esperado |
|---|---|---|---|
| P1 | Inicio de sesión correcto | `EXEC sp_ObtenerSal 'Hector'` y `EXEC sp_IniciarSesion 'Hector', 0x51CF…` (hash de su contraseña) | Devuelve el usuario, su rol, su nivel y que debe cambiar la contraseña |
| P2 | Familias por atender | `EXEC sp_FamiliasPorAtender 1` | Lista ordenada por prioridad y días sin ayuda, con dirección |
| P3 | Lotes de la sucursal (V11) | `EXEC sp_LotesSucursal 1` | Lotes con stock, vencimiento y días para vencer |
| P4 | Empleado da de baja | `EXEC sp_DarDeBaja 19, 3, 5, 'Vencido', …` | Debe fallar: error 50022 |
| P5 | Departamento sin edificio | `EXEC sp_ModificarFamilia 5, …, 'Departamento', NULL, NULL, NULL, …` | Debe fallar: error 50053 (falta el nombre del edificio) |
| P6 | Departamento completo | `EXEC sp_ModificarFamilia 5, …, 'Edificio Illampu', '3', '3A', …` | Se guarda y queda en el historial como Modificación |
| P7 | Casa con datos de edificio | `EXEC sp_ModificarFamilia 1, …, 'Casa', 'Edificio Sol', '1', '1A', …` | Debe fallar: error 50051 |
| P8 | CRUD de categoría | `sp_RegistrarCategoria` y `sp_ModificarCategoria` | Registra y modifica "Material escolar" |
| P9 | Contraseña incorrecta al eliminar | `EXEC sp_EliminarCategoria 7, 2, '…', 0x00` | Debe fallar: error 50041 |
| P10 | Eliminar sin motivo | `EXEC sp_EliminarCategoria 7, 2, NULL, 0x51CF…` | Debe fallar: error 50042 |
| P11 | Eliminar con datos relacionados | `EXEC sp_EliminarCategoria 1, 2, …` | Debe fallar: error 50030 (la categoría Alimentos tiene artículos) |
| P12 | Empleado elimina familia | `EXEC sp_EliminarFamilia 8, 3, …` | Debe fallar: error 50022 |
| P13 | Eliminación correcta | `EXEC sp_EliminarCategoria 7, 2, '…', 0x51CF…` | Se elimina y queda en el historial con su motivo |
| P14 | Usuario con actividad | `EXEC sp_EliminarUsuario 3, 1, …` | No se borra: Cristhian queda desactivado |

> **V12:** los procedimientos ya no reciben contraseñas sino el hash PBKDF2 que calcula el programa. En el script aparece completo como número hexadecimal (`0x…`); aquí se abrevia.

## Pruebas de seguridad (V12)

| N.º | Caso | Instrucción | Resultado esperado |
|---|---|---|---|
| P15 | Sal de usuario inexistente | `EXEC sp_ObtenerSal 'UsuarioQueNoExiste'` | Devuelve una sal de 16 bytes igual en forma a la de un usuario real |
| P16 | Nombre prohibido | `EXEC sp_RegistrarUsuario 1, 3, 1, 'admin', …` | Debe fallar: error 50056 |
| P17 | Nombre prohibido directo en la tabla | `INSERT INTO Usuarios (…) VALUES (…, 'Administrador', …)` | Debe fallar: restricción `CK_Usuarios_NombreUsuarioPermitido` |
| P18 | Hash con formato inseguro | `EXEC sp_RegistrarUsuario …, 0x01, …, 1000` | Debe fallar: error 50001 |
| P19 | Cambiar su contraseña sin la actual | `EXEC sp_CambiarContrasena 1, …, 1, 0x00` | Debe fallar: error 50057 |
| P20 | Bloqueo | 5 veces `EXEC sp_IniciarSesion 'Samuel', 0x00` y luego con el hash correcto | Ninguno devuelve filas; Samuel queda bloqueado y el Historial muestra 5 `Intento fallido`, 1 `Bloqueo` y el intento bloqueado |
| P21 | Desbloqueo | `EXEC sp_DesbloquearUsuario 4, 1` y nuevo ingreso | Samuel ya puede ingresar |
| P22 | Borrar o cambiar el Historial | `DELETE FROM Historial …` / `UPDATE Historial …` | Debe fallar: error 50060 |
| P23 | Leer tablas con el rol del programa | `EXECUTE AS USER = 'prueba_programa'; SELECT … FROM Usuarios;` | Debe fallar: error 229 (permiso denegado); `sp_ObtenerSal` sí funciona |

## Pruebas de la aplicación (manuales)

| N.º | Pantalla | Pasos | Resultado esperado |
|---|---|---|---|
| A1 | Familias | Registrar familia → Departamento | Aparecen edificio, piso y N.º de departamento |
| A2 | Familias | Registrar familia → Casa | Esos tres campos desaparecen |
| A3 | Inventario | Pestaña Lotes → filtro "Por vencer" | Solo lotes con 0 a 30 días para vencer |
| A4 | Inventario | Elegir un lote no perecedero → Dar de baja "Dañado o defectuoso" sin observación | Pide escribir la observación |
| A5 | Mantenimiento | Eliminar sin marcar la casilla | El botón "Sí, eliminar" sigue desactivado |
| A6 | Notificaciones | Doble clic en "Lotes vencidos…" | Abre Inventario en la pestaña Vencidos |
| A7 | Inicio de sesión (V12) | Ingresar con `admin` / `admin12345` | Mensaje único "No se pudo iniciar sesión…" y espera de 1 segundo |
| A8 | Inicio de sesión (V12) | Primer ingreso de Hector con su contraseña temporal | Se abre *Cree su contraseña*; sin cambiarla no se entra |
| A9 | Cree su contraseña (V12) | Escribir `Password#2026` | Aviso en rojo: es de las más usadas; el botón Guardar sigue desactivado |
| A10 | Mantenimiento → Usuarios (V12) | Nuevo usuario con nombre `root` | Aviso: nombre no permitido |
| A11 | Menú (V12) | No tocar el programa 10 minutos | Vuelve a la ventana de inicio con el aviso de inactividad |
