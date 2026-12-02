# Manos Solidarias – versión 13

## Cómo ponerlo a funcionar

1. Abra `1_Creacion_ManosSolidariasDB_V13.sql` en SQL Server Management Studio y, al final del script, cambie la contraseña de ejemplo de la cuenta `app_manos` por una propia. Luego ejecútelo.
2. Ejecute `2_Datos_ManosSolidariasDB_V13.sql`.
3. (Opcional) Ejecute `3_Consultas_ManosSolidariasDB_V13.sql` por partes para ver las consultas y las pruebas. Varios bloques fallan a propósito.
4. Abra `ManosSolidarias.sln` en Visual Studio 2022 y presione F5.
5. Ingrese con un usuario de prueba (contraseñas en `CREDENCIALES_DE_PRUEBA.md`). La primera vez el sistema le pedirá crear su propia contraseña.

> La V13 usa una base nueva, **ManosSolidariasDB_V13**, con la misma estructura que la V12. Si ya tiene creada la V12, ejecute los scripts de la V13 para crear la nueva.

## Novedades de la versión 13

### Solo tres scripts SQL

| Script | Qué tiene ahora |
|---|---|
| `1_Creacion` | Base, tablas, funciones, procedimientos, trigger, rol `rol_aplicacion` y cuenta `app_manos` (antes en el script 4) |
| `2_Datos` | Todas las inserciones de datos de prueba |
| `3_Consultas` | Consultas, pruebas de reglas y de seguridad, revisión de permisos (antes en el script 4) y revisión de una base V10 (antes en el script 5) |

### Encabezados en procedimientos, funciones y trigger

Cada objeto programable tiene encima un bloque que dice su nombre, módulo, qué hace, parámetros, qué devuelve, quién puede usarlo, sus códigos de error y si anota en el Historial. Las tablas y los scripts 2 y 3 siguen sin comentarios, y el código C# también.

### Aplicación

- Se conecta a `ManosSolidariasDB_V13` y su versión es 13.0.0.
- Verde de la interfaz más oscuro para cumplir el contraste de las pautas WCAG.

Todo lo de la V12 se mantiene: contraseñas con PBKDF2 y sal, bloqueo por intentos, contraseña temporal, cierre por inactividad, conexión cifrada y errores con código para soporte.
