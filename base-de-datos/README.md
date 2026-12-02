# Scripts de la base de datos ManosSolidariasDB_V13

Desde la V13 la base se arma con **solo tres scripts**. Ejecútelos en SQL Server Management Studio (SSMS) **en este orden**:

| Orden | Archivo | Qué contiene | ¿Obligatorio? |
|---|---|---|---|
| 1 | `1_Creacion_ManosSolidariasDB_V13.sql` | Todo lo que **crea** la estructura: la base, las 24 tablas, las 17 funciones, los 145 procedimientos, el trigger que protege el Historial, el rol `rol_aplicacion` y, al final, la cuenta `app_manos` para el programa | Sí |
| 2 | `2_Datos_ManosSolidariasDB_V13.sql` | Todo lo que **inserta** datos de prueba. Los usuarios se guardan con su sal y su hash; no hay ninguna contraseña escrita | Sí |
| 3 | `3_Consultas_ManosSolidariasDB_V13.sql` | Todas las **consultas** y pruebas: JOIN, agregados y fechas, reglas del negocio, pruebas de seguridad, revisión de permisos y, al final, la revisión de una base V10 antigua | No |

## Comentarios en procedimientos y funciones

Cada procedimiento almacenado, cada función y el trigger llevan encima un encabezado para identificarlos rápido. Por ejemplo:

```sql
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
```

Para buscar uno en SSMS use **Ctrl + F** con su nombre (por ejemplo `PROCEDIMIENTO: sp_EliminarFamilia`) o con su módulo (por ejemplo `Módulo:     Inventario`).

## Antes de ejecutar el script 1

Al final del script 1 se crea la cuenta `app_manos`, que solo puede ejecutar procedimientos (no puede leer ni cambiar las tablas directamente).

1. Cambie en el script la contraseña de ejemplo `Cambie-Esta-Clave#2026-ManosSolidarias` por una larga y única. No la suba a GitHub.
2. Para usar esa cuenta, SQL Server debe aceptar usuarios de SQL Server: en SSMS, clic derecho en el servidor → **Propiedades** → **Seguridad** → **Modo de autenticación de SQL Server y Windows**, y reinicie el servicio. Si no la usa, el programa sigue entrando con la cuenta de Windows.
3. Para que el programa use `app_manos`, escriba en `conexion.txt` (junto al programa):

   ```
   Server=localhost;Database=ManosSolidariasDB_V13;User Id=app_manos;Password=SU_CONTRASEÑA;Encrypt=True;TrustServerCertificate=True;
   ```

   La primera vez que se abra el programa, la línea se cifra sola con DPAPI de Windows.
4. Recomendado: si nadie usa la cuenta `sa`, desactívela con `ALTER LOGIN sa DISABLE;`.

## Sobre el script 3

- Varios bloques **fallan a propósito** para mostrar que las reglas funcionan (los casos P4, P5, P7, P9 a P12 y P15 a P23 de `documentacion/07-pruebas.md`).
- Cambia algunos datos de ejemplo y deja desactivado al usuario Cristhian; ejecútelo solo si quiere ver las pruebas.
- El **último bloque** revisa una base **ManosSolidariasDB_V10** antigua y muestra los usuarios con nombres o contraseñas fáciles de adivinar (por ejemplo `admin` / `admin12345`). Si esa base no existe en su computadora, ese bloque muestra un error y no afecta nada.

## Seguridad de las contraseñas

1. El programa pide al servidor la **sal** del usuario (`sp_ObtenerSal`): 16 bytes aleatorios propios de cada persona.
2. El programa calcula, en la computadora del usuario, `PBKDF2-SHA256(contraseña, sal, 600 000 repeticiones)`.
3. Solo ese resultado viaja a la base (`sp_IniciarSesion`), por una conexión cifrada.
4. La base le vuelve a aplicar `SHA2_256` y lo compara con `Usuarios.ContrasenaHash`.

Además: bloqueo de 15 minutos después de 5 intentos fallidos, nombres como `admin` prohibidos, cambio obligatorio de la contraseña temporal y un Historial que no se puede modificar ni borrar. El detalle está en `documentacion/08-seguridad.md`.

> Las contraseñas de los usuarios de prueba **no** están en GitHub. Vienen en `CREDENCIALES_DE_PRUEBA.md`, dentro del zip de la entrega.
