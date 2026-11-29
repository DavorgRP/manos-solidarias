# 01 · Manual de instalación

Guía para dejar funcionando Manos Solidarias (aplicación V11 y base de datos ManosSolidariasDB_V10) en una computadora con Windows.

## 1. Requisitos

| Requisito | Versión | Costo |
|---|---|---|
| Windows | 10 u 11 | Ya existe en la oficina |
| SQL Server Express | 2019 o superior | Gratuito |
| SQL Server Management Studio (SSMS) | Cualquier versión reciente | Gratuito |
| Visual Studio Community | 2022, con la carga de trabajo **Desarrollo de escritorio de .NET** | Gratuito |
| .NET | 8 | Se instala con Visual Studio |

## 2. Crear la base de datos

1. Abra **SSMS** y conéctese a su servidor (normalmente `localhost` o `localhost\SQLEXPRESS`) con **Autenticación de Windows**.
2. Abra `base-de-datos/1_Creacion_ManosSolidariasDB_V10.sql` y presione **Ejecutar** (F5).
   - Crea la base `ManosSolidariasDB_V10` con 23 tablas, 16 funciones, 142 procedimientos y el rol `rol_aplicacion`.
3. Abra `base-de-datos/2_Datos_ManosSolidariasDB_V10.sql` y ejecútelo.
4. (Opcional) Abra `base-de-datos/3_Consultas_ManosSolidariasDB_V10.sql` y ejecútelo por partes. Los bloques "Debe fallar" muestran a propósito los mensajes de error de las reglas.
5. (Solo si ya tenía la base creada con una copia anterior del script 1) ejecute `4_Actualizar_ManosSolidariasDB_V10.sql`.

> **Importante:** si la base `ManosSolidariasDB_V10` ya existe y quiere crearla de nuevo, bórrela antes (clic derecho → Eliminar en SSMS).

## 3. Abrir y configurar la aplicación

1. Abra `aplicacion/ManosSolidarias.sln` con Visual Studio 2022.
2. Espere a que se restaure el paquete **Microsoft.Data.SqlClient** (se descarga solo la primera vez).
3. Si su servidor no es `localhost` con Autenticación de Windows, abra `aplicacion/ManosSolidarias/conexion.txt` y escriba su conexión en una línea **sin** `#`, por ejemplo:

   ```
   Server=localhost\SQLEXPRESS;Database=ManosSolidariasDB_V10;Integrated Security=True;TrustServerCertificate=True;
   ```

4. Presione **F5** para compilar y ejecutar.

## 4. Primer ingreso

Use un usuario de prueba del [README](../README.md#usuarios-de-prueba), por ejemplo `Davorg` / `Caritas#2026` (Administrador). Al ingresar se abre la ventana de **notificaciones**; con doble clic en un aviso se va directamente a la tarea.

## 5. Problemas comunes

| Problema | Causa probable | Solución |
|---|---|---|
| "No se puede conectar al servidor" | El nombre del servidor no coincide | Escriba en `conexion.txt` el mismo nombre que usa en SSMS |
| "Cannot open database ManosSolidariasDB_V10" | No se ejecutaron los scripts 1 y 2 | Ejecútelos en SSMS |
| "Could not find stored procedure sp_LotesSucursal" | La base se creó con una copia anterior del script 1 | Ejecute `4_Actualizar_ManosSolidariasDB_V10.sql` |
| "Usuario o contraseña incorrectos" | Mayúsculas o el carácter `#` | Escriba la contraseña exacta, por ejemplo `Caritas#2026` |
| Error al restaurar paquetes | Sin conexión a internet | Conéctese y vuelva a compilar |

## Referencias

Microsoft. (s. f.). *Instalación de SQL Server Management Studio (SSMS)*. Microsoft Learn. https://learn.microsoft.com/es-es/ssms/install/install

Microsoft. (s. f.). *Cadenas de conexión de SqlClient*. Microsoft Learn. https://learn.microsoft.com/es-es/sql/connect/ado-net/connection-string-syntax
