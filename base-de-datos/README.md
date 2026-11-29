# Scripts de la base de datos ManosSolidariasDB_V10

| Orden | Script | Qué hace | ¿Obligatorio? |
|---|---|---|---|
| 1 | `1_Creacion_ManosSolidariasDB_V10.sql` | Crea la base, las 23 tablas, 16 funciones, 142 procedimientos y el rol `rol_aplicacion` | Sí |
| 2 | `2_Datos_ManosSolidariasDB_V10.sql` | Carga los datos de prueba (departamentos, sucursales, usuarios, familias, lotes, entregas, transferencias e historial) | Sí |
| 3 | `3_Consultas_ManosSolidariasDB_V10.sql` | Consultas con JOIN, agregados y fechas, y pruebas de las reglas (varias deben fallar a propósito) | No |
| 4 | `4_Actualizar_ManosSolidariasDB_V10.sql` | Solo para quien ya creó la base con una copia anterior del script 1: agrega `sp_LotesSucursal` y `sp_ListarInstitucionesCompleto` sin borrar datos | Solo si hace falta |

**Importante:**

- Ejecute los scripts en SQL Server Management Studio con **F5**, en orden.
- El script 3 cambia algunos datos de ejemplo (por ejemplo, desactiva al usuario Cristhian). Si quiere volver al estado inicial, borre la base y ejecute otra vez los scripts 1 y 2.
- Los bloques del script 3 marcados con "Debe fallar" muestran a propósito los mensajes de error de las reglas del negocio.
