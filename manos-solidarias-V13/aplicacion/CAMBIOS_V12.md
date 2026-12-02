# Manos Solidarias – versión 12 (seguridad reforzada)

## Cómo ponerlo a funcionar

1. En SQL Server Management Studio ejecute, en este orden:
   1. `1_Creacion_ManosSolidariasDB_V12.sql`
   2. `2_Datos_ManosSolidariasDB_V12.sql`
   3. (Opcional) `3_Consultas_ManosSolidariasDB_V12.sql`: consultas y pruebas, incluidas las de seguridad. Cambia algunos datos de ejemplo y deja desactivado al usuario Cristhian.
   4. (Opcional, recomendado en la institución) `4_Seguridad_Servidor_ManosSolidariasDB_V12.sql`: crea la cuenta `app_manos` que solo puede ejecutar procedimientos. Antes cambie la contraseña de ejemplo que trae el script.
2. Si su servidor no es `localhost` con Autenticación de Windows, abra `ManosSolidarias/conexion.txt` y escriba la conexión en una línea sin `#`. Si la línea tiene `Password=`, el programa la cifrará sola la primera vez que se abra.
3. Abra `ManosSolidarias.sln` en Visual Studio 2022 y presione F5. La primera vez se descargan los paquetes `Microsoft.Data.SqlClient` y `System.Security.Cryptography.ProtectedData`.
4. Ingrese con un usuario de prueba (las contraseñas están en `CREDENCIALES_DE_PRUEBA.md`, que **no** se sube a GitHub). El sistema le pedirá crear su propia contraseña antes de continuar.

> La V12 usa una base nueva, **ManosSolidariasDB_V12**. La base V10 no se modifica. Si todavía la usa, el script `5_Revisar_Base_Anterior.sql` muestra los usuarios con nombres o contraseñas fáciles de adivinar (por ejemplo `admin` / `admin12345`).

## Novedades de la versión 12

El docente de Programación pidió que nadie pueda entrar al sistema ni conseguir las contraseñas. Estos son los cambios:

### 1. La contraseña nunca viaja ni se guarda

| Antes (V10/V11) | Ahora (V12) |
|---|---|
| El programa enviaba la contraseña escrita a `sp_IniciarSesion` | El programa pide la sal (`sp_ObtenerSal`), calcula **PBKDF2-SHA256** con 600 000 repeticiones y envía solo ese hash |
| La base guardaba `SHA2_256(contraseña)`, igual para todos los que usaban la misma contraseña | La base guarda `SHA2_256(hash PBKDF2)` con una **sal aleatoria distinta** para cada usuario |
| Las contraseñas de prueba estaban escritas en el README y en el script 2 (GitHub público) | En los scripts solo hay sal y hash en hexadecimal; las contraseñas de prueba se entregan aparte y son temporales |

### 2. No se puede adivinar la contraseña

- **Bloqueo**: 5 intentos fallidos bloquean la cuenta 15 minutos. Queda anotado en el Historial.
- **Espera creciente** en la ventana de inicio después de cada fallo (1, 2, 4, 8, 16 y 30 segundos).
- **Mismo mensaje** para usuario inexistente, contraseña incorrecta o cuenta bloqueada.
- **Reglas de contraseña**: 10 caracteres con mayúscula, minúscula, número y símbolo, o una frase de 15 caracteres o más; sin el nombre de usuario, sin `1234` ni `abcd`, y sin palabras como `admin`, `password` o `caritas`. Se rechazan `admin12345`, `Admin12345!` y `Password#2026`.
- **Nombres prohibidos**: no se pueden crear usuarios `admin`, `administrador`, `root`, `sa`, `test`, `invitado`, etc. Lo impide el programa y también la tabla (`CHECK`).

### 3. Contraseñas temporales

- Los usuarios nuevos y los de prueba deben **crear su propia contraseña** la primera vez que ingresan (ventana *Cree su contraseña*).
- El Administrador solo puede asignar contraseñas **temporales** a otros usuarios; nunca conoce la definitiva.
- Cada usuario cambia la suya desde **Mi contraseña** (menú izquierdo), escribiendo primero la actual.
- Mantenimiento → Usuarios tiene el botón **Desbloquear** y muestra *Último ingreso* y *Bloqueado hasta*.

### 4. Sesión y conexión

- **Cierre automático** después de 10 minutos sin usar el mouse ni el teclado.
- **Conexión cifrada** (`Encrypt=True`) y `conexion.txt` cifrado con **DPAPI** de Windows cuando tiene contraseña.
- Los errores técnicos ya no se muestran en pantalla: se guardan en `%LOCALAPPDATA%\ManosSolidarias\errores.log` y el usuario ve un **código para soporte**.

### 5. La base se protege sola

- `rol_aplicacion` solo puede **ejecutar procedimientos**: tiene prohibido (`DENY`) leer o cambiar las tablas.
- El **Historial no se puede modificar ni borrar** (trigger `TR_Historial_SoloAgregar`).
- Tabla `ConfiguracionSeguridad` para ajustar intentos, minutos de bloqueo y minutos de inactividad sin volver a programar.

## Archivos nuevos o modificados

| Archivo | Cambio |
|---|---|
| `Datos/Seguridad.cs` | **Nuevo.** Sal, PBKDF2-SHA256, reglas de contraseña y nombres prohibidos |
| `Datos/Inactividad.cs` | **Nuevo.** Anota la última vez que se usó el mouse o el teclado |
| `Formularios/FormCambiarContrasena.cs` | **Nuevo.** Cambio obligatorio y voluntario de la contraseña |
| `Formularios/FormLogin.cs` | Inicio de sesión con hash, espera creciente, aviso de Bloq Mayús y cambio obligatorio |
| `Formularios/FormPrincipal.cs` | Cierre por inactividad, botón *Mi contraseña* y registro del cierre de sesión |
| `Formularios/FormAdministracion.cs` | Crear usuario con sal y hash, y reglas nuevas |
| `Mantenimiento/Catalogo.cs` | Usuarios: registro con hash, contraseña temporal y botón *Desbloquear* |
| `Mantenimiento/Operaciones.cs` | La confirmación para eliminar envía el hash de la contraseña |
| `Datos/BaseDatos.cs` | Base V12, `Encrypt=True`, DPAPI para `conexion.txt` y parámetro binario |
| `Datos/Mensaje.cs` | Errores sin detalles técnicos y registro en `errores.log` |
| `Datos/Sesion.cs` | Nombre de usuario, minutos de inactividad y motivo de cierre |
| `ManosSolidarias.csproj` | Paquete `System.Security.Cryptography.ProtectedData` y versión 12.0.0 |

La explicación completa, con las pruebas para comprobar cada medida, está en `documentacion/08-seguridad.md` del repositorio.
