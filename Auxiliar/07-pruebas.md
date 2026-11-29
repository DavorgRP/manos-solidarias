# 07 · Casos de prueba

Pruebas incluidas en `base-de-datos/3_Consultas_ManosSolidariasDB_V10.sql`. Se ejecutan en SSMS después de los scripts 1 y 2. "Debe fallar" significa que la base **rechaza** la operación con el mensaje indicado, que es el resultado correcto.

| N.º | Caso | Instrucción | Resultado esperado |
|---|---|---|---|
| P1 | Inicio de sesión correcto | `EXEC sp_IniciarSesion 'Hector', 'Hector#2026'` | Devuelve el usuario, su rol y su nivel |
| P2 | Familias por atender | `EXEC sp_FamiliasPorAtender 1` | Lista ordenada por prioridad y días sin ayuda, con dirección |
| P3 | Lotes de la sucursal (V11) | `EXEC sp_LotesSucursal 1` | Lotes con stock, vencimiento y días para vencer |
| P4 | Empleado da de baja | `EXEC sp_DarDeBaja 19, 3, 5, 'Vencido', …` | Debe fallar: error 50022 |
| P5 | Departamento sin edificio | `EXEC sp_ModificarFamilia 5, …, 'Departamento', NULL, NULL, NULL, …` | Debe fallar: error 50053 (falta el nombre del edificio) |
| P6 | Departamento completo | `EXEC sp_ModificarFamilia 5, …, 'Edificio Illampu', '3', '3A', …` | Se guarda y queda en el historial como Modificación |
| P7 | Casa con datos de edificio | `EXEC sp_ModificarFamilia 1, …, 'Casa', 'Edificio Sol', '1', '1A', …` | Debe fallar: error 50051 |
| P8 | CRUD de categoría | `sp_RegistrarCategoria` y `sp_ModificarCategoria` | Registra y modifica "Material escolar" |
| P9 | Contraseña incorrecta al eliminar | `EXEC sp_EliminarCategoria 7, 2, '…', 'ClaveIncorrecta'` | Debe fallar: error 50041 |
| P10 | Eliminar sin motivo | `EXEC sp_EliminarCategoria 7, 2, NULL, 'Hector#2026'` | Debe fallar: error 50042 |
| P11 | Eliminar con datos relacionados | `EXEC sp_EliminarCategoria 1, 2, …` | Debe fallar: error 50030 (la categoría Alimentos tiene artículos) |
| P12 | Empleado elimina familia | `EXEC sp_EliminarFamilia 8, 3, …` | Debe fallar: error 50022 |
| P13 | Eliminación correcta | `EXEC sp_EliminarCategoria 7, 2, '…', 'Hector#2026'` | Se elimina y queda en el historial con su motivo |
| P14 | Usuario con actividad | `EXEC sp_EliminarUsuario 3, 1, …` | No se borra: Cristhian queda desactivado |

## Pruebas de la aplicación (manuales)

| N.º | Pantalla | Pasos | Resultado esperado |
|---|---|---|---|
| A1 | Familias | Registrar familia → Departamento | Aparecen edificio, piso y N.º de departamento |
| A2 | Familias | Registrar familia → Casa | Esos tres campos desaparecen |
| A3 | Inventario | Pestaña Lotes → filtro "Por vencer" | Solo lotes con 0 a 30 días para vencer |
| A4 | Inventario | Elegir un lote no perecedero → Dar de baja "Dañado o defectuoso" sin observación | Pide escribir la observación |
| A5 | Mantenimiento | Eliminar sin marcar la casilla | El botón "Sí, eliminar" sigue desactivado |
| A6 | Notificaciones | Doble clic en "Lotes vencidos…" | Abre Inventario en la pestaña Vencidos |
