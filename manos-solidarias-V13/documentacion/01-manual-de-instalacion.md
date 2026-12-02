# 01 · Manual de instalación

Guía para dejar funcionando Manos Solidarias (aplicación V13 y base de datos ManosSolidariasDB_V13) en una computadora con Windows.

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
2. Abra `base-de-datos/1_Creacion_ManosSolidariasDB_V13.sql` y presione **Ejecutar** (F5).
   - Crea la base `ManosSolidariasDB_V13` con 24 tablas, 17 funciones, 145 procedimientos, el trigger del Historial y el rol `rol_aplicacion`.
3. Abra `base-de-datos/2_Datos_ManosSolidariasDB_V13.sql` y ejecútelo.
4. (Opcional) Abra `base-de-datos/3_Consultas_ManosSolidariasDB_V13.sql` y ejecútelo por partes. Los bloques "Debe fallar" muestran a propósito los mensajes de error de las reglas y de la seguridad.
> **Antes del paso 2:** al final del script 1 se crea la cuenta `app_manos`, que el programa puede usar y que solo tiene permiso para ejecutar procedimientos (ver [08 · Seguridad](08-seguridad.md)). Cambie en el script la contraseña de ejemplo `Cambie-Esta-Clave#2026-ManosSolidarias` por una propia.

> **Importante:** si la base `ManosSolidariasDB_V13` ya existe y quiere crearla de nuevo, bórrela antes (clic derecho → Eliminar en SSMS).

## 3. Abrir y configurar la aplicación

1. Abra `aplicacion/ManosSolidarias.sln` con Visual Studio 2022.
2. Espere a que se restauren los paquetes **Microsoft.Data.SqlClient** y **System.Security.Cryptography.ProtectedData** (se descargan solos la primera vez).
3. Si su servidor no es `localhost` con Autenticación de Windows, abra `aplicacion/ManosSolidarias/conexion.txt` y escriba su conexión en una línea **sin** `#`, por ejemplo:

   ```
   Server=localhost\SQLEXPRESS;Database=ManosSolidariasDB_V13;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;
   ```

   Si la línea lleva `Password=`, el programa la cifra sola con DPAPI de Windows la primera vez que se abre.

4. Presione **F5** para compilar y ejecutar.

## 4. Primer ingreso

Use un usuario de prueba del [README](../README.md#usuarios-de-prueba). Las contraseñas temporales **no** están en GitHub: vienen en `CREDENCIALES_DE_PRUEBA.md`, dentro del zip de la entrega. En el primer ingreso el sistema pide crear una contraseña propia (al menos 10 caracteres con mayúscula, minúscula, número y símbolo, o una frase de 15 o más). Al ingresar se abre la ventana de **notificaciones**; con doble clic en un aviso se va directamente a la tarea.

## 5. Problemas comunes

| Problema | Causa probable | Solución |
|---|---|---|
| "No se puede conectar al servidor" | El nombre del servidor no coincide | Escriba en `conexion.txt` el mismo nombre que usa en SSMS |
| "No se pudo conectar… ManosSolidariasDB_V13" | No se ejecutaron los scripts 1 y 2 | Ejecútelos en SSMS |
| "Could not find stored procedure sp_ObtenerSal" | El programa V13 está conectado a una base anterior | Cree la base V13 o corrija `conexion.txt` |
| "No se pudo iniciar sesión…" | Contraseña incorrecta, Bloq Mayús o cuenta bloqueada | Revise el aviso de Bloq Mayús; después de 5 fallos espere 15 minutos o pida al Administrador que presione **Desbloquear** |
| "Código para soporte: …" | Error técnico | El detalle está en `%LOCALAPPDATA%\ManosSolidarias\errores.log` |
| Error al restaurar paquetes | Sin conexión a internet | Conéctese y vuelva a compilar |

## Referencias

Microsoft. (s. f.). *Instalación de SQL Server Management Studio (SSMS)*. Microsoft Learn. https://learn.microsoft.com/es-es/ssms/install/install

Microsoft. (s. f.). *Cadenas de conexión de SqlClient*. Microsoft Learn. https://learn.microsoft.com/es-es/sql/connect/ado-net/connection-string-syntax
