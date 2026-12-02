# 08 · Seguridad (versión 12)

Este documento explica cómo protege Manos Solidarias V12 el ingreso al sistema y las contraseñas, por qué se tomó cada medida y cómo comprobarla.

## 1. Punto de partida: qué se encontró en la V11

El docente de Programación pidió que nadie pueda entrar al sistema adivinando o robando contraseñas (por ejemplo, con un usuario `admin` y la contraseña `admin12345`). Al revisar la V10/V11 se encontró lo siguiente:

| N.º | Debilidad de la V10/V11 | Riesgo |
|---|---|---|
| 1 | Las contraseñas de prueba (`Caritas#2026`, `Hector#2026`, …) estaban escritas en el README y en el script 2, publicados en GitHub | Cualquiera que leyera el repositorio podía entrar como Administrador a una base creada con esos scripts |
| 2 | La contraseña se guardaba como `HASHBYTES('SHA2_256', contraseña)`, **sin sal** | Dos contraseñas iguales daban el mismo hash, y un SHA-256 se puede probar miles de millones de veces por segundo con tablas precalculadas |
| 3 | La contraseña escrita viajaba hasta SQL Server dentro del procedimiento | Quedaba expuesta en la conexión y en las herramientas de monitoreo del servidor |
| 4 | No había límite de intentos | Se podían probar contraseñas sin fin |
| 5 | Reglas débiles: solo 8 caracteres | Se aceptaban contraseñas como `admin123` o `12345678` |
| 6 | El programa entraba con la cuenta de Windows del usuario, que suele ser administradora del servidor | Desde SSMS se podía leer o cambiar la tabla `Usuarios` directamente |
| 7 | Los mensajes de error mostraban detalles técnicos | Revelaban nombres del servidor, de tablas y de columnas |
| 8 | La sesión quedaba abierta sin límite | Cualquiera podía usar una computadora que quedó sola |

> **Sobre `admin` / `admin12345`:** los scripts del grupo nunca crearon ese usuario. Si en alguna computadora funcionó, fue porque se agregó a mano en esa base. El último bloque del script `3_Consultas` permite encontrarlo en una base V10, y la V12 ya no permite ni ese nombre de usuario ni esa contraseña.

## 2. Medidas de la V12

### 2.1 Contraseñas con sal y PBKDF2 (nunca se guardan ni se envían)

Se sigue la recomendación de OWASP Foundation (s. f.) para guardar contraseñas: una función lenta de derivación de claves con una sal aleatoria por usuario. Se usa PBKDF2 con HMAC-SHA256 (Moriarty et al., 2017) y **600 000 repeticiones**, que es la cantidad mínima que esa guía indica para PBKDF2-HMAC-SHA256.

```
Programa (computadora del usuario)                         SQL Server
──────────────────────────────────                         ──────────
1. EXEC sp_ObtenerSal 'Hector'          ───────────────►   devuelve Sal (16 bytes) e Iteraciones
2. hash = PBKDF2-SHA256(contraseña, Sal, 600 000)
3. EXEC sp_IniciarSesion 'Hector', hash ───────────────►   compara SHA2_256(hash) con Usuarios.ContrasenaHash
```

- La **sal** son 16 bytes aleatorios distintos para cada usuario (`Seguridad.NuevaSal`, con `RandomNumberGenerator`).
- El cálculo se hace con la clase `Rfc2898DeriveBytes` de .NET (Microsoft, s. f.-b), en `Datos/Seguridad.cs`.
- La base aplica otra vez `SHA2_256` al hash recibido antes de guardarlo o compararlo. Así, aunque alguien copie la tabla `Usuarios`, el valor guardado no sirve para iniciar sesión.
- Si alguien escribe un usuario que no existe, `sp_ObtenerSal` devuelve una sal inventada (pero siempre la misma para ese nombre) y el cálculo tarda lo mismo. Así no se puede averiguar qué usuarios existen.
- El número de repeticiones se guarda por usuario (`Usuarios.Iteraciones`), para poder aumentarlo en el futuro.

### 2.2 Bloqueo por intentos fallidos

| Regla | Valor | Dónde se cambia |
|---|---|---|
| Intentos fallidos permitidos | 5 | `ConfiguracionSeguridad.MaximoIntentos` |
| Tiempo de bloqueo | 15 minutos | `ConfiguracionSeguridad.MinutosBloqueo` |
| Espera en la ventana de inicio después de cada fallo | 1, 2, 4, 8, 16 y luego 30 segundos | `FormLogin.EmpezarEspera` |

Cada intento fallido y cada bloqueo quedan en el **Historial** (acciones `Intento fallido` y `Bloqueo`). El Administrador puede quitar el bloqueo antes de tiempo con el botón **Desbloquear** (Mantenimiento → Usuarios), que llama a `sp_DesbloquearUsuario`.

La ventana de inicio muestra **el mismo mensaje** para usuario inexistente, contraseña incorrecta o cuenta bloqueada, para no dar pistas.

### 2.3 Reglas para las contraseñas

`Seguridad.RevisarContrasena` acepta una contraseña solo si cumple **todas** estas reglas:

1. Tiene **al menos 10 caracteres** con mayúscula, minúscula, número y símbolo, **o** es una frase de **15 caracteres o más** (por ejemplo `mi perro come pan con queso`). Las frases largas se aceptan porque NIST recomienda dar más peso al largo que a la mezcla de símbolos (Temoshok et al., 2025).
2. No contiene el nombre de usuario.
3. No tiene secuencias como `1234`, `abcd` o `qwer`, ni el mismo carácter cuatro veces seguidas.
4. No está formada por palabras de las contraseñas más usadas (`admin`, `password`, `caritas`, `bolivia`, …). Por eso se rechazan `Admin12345!` y `Password#2026`.

### 2.4 Nombres de usuario prohibidos

La función `fn_NombreUsuarioProhibido` y la restricción `CK_Usuarios_NombreUsuarioPermitido` impiden crear usuarios llamados `admin`, `administrador`, `administrator`, `root`, `sa`, `sysadmin`, `superusuario`, `superuser`, `usuario`, `user`, `test`, `prueba`, `demo`, `invitado`, `guest`, `soporte` o `sistema`. La regla está en la tabla, así que se cumple aunque alguien intente insertar el usuario directamente desde SSMS.

### 2.5 Contraseñas temporales y cambio obligatorio

- Los usuarios de prueba y los que crea el Administrador tienen `DebeCambiarContrasena = 1`. La primera vez que ingresan, el programa abre **Cree su contraseña** y no los deja continuar hasta que escriban una propia.
- Si el Administrador asigna una contraseña a otra persona, esa persona deberá cambiarla al ingresar. Así el Administrador nunca conoce la contraseña definitiva de nadie.
- Cada usuario puede cambiar su contraseña desde **Mi contraseña** (menú izquierdo). Para hacerlo debe escribir la actual (`sp_CambiarContrasena` revisa el hash; error 50057 si no coincide).
- Las contraseñas de prueba **ya no están en GitHub**: se entregan aparte, en `CREDENCIALES_DE_PRUEBA.md`, dentro del zip.

### 2.6 Cierre de sesión por inactividad

Si pasan **10 minutos** (`ConfiguracionSeguridad.MinutosInactividad`) sin mover el mouse ni usar el teclado, el programa cierra las ventanas abiertas, anota `Cierre de sesión` en el Historial y vuelve a la ventana de inicio con el aviso correspondiente. La clase `Datos/Inactividad.cs` anota la hora de la última actividad.

### 2.7 La base de datos se protege a sí misma

- **Rol del programa:** `rol_aplicacion` solo puede ejecutar procedimientos. Con `DENY SELECT, INSERT, UPDATE, DELETE` y `DENY VIEW DEFINITION` no puede leer ni cambiar las tablas directamente. Los procedimientos siguen funcionando porque pertenecen al mismo dueño que las tablas.
- **Cuenta propia del programa (opcional):** el final del script `1_Creacion` crea la cuenta `app_manos` dentro de ese rol. Así el programa ya no entra con una cuenta de administrador.
- **Historial inalterable:** el trigger `TR_Historial_SoloAgregar` rechaza cualquier `UPDATE` o `DELETE` sobre `Historial` (error 50060).

### 2.8 Conexión cifrada y archivo de conexión protegido

- La cadena de conexión usa `Encrypt=True`: todo lo que viaja entre el programa y SQL Server va cifrado (Microsoft, s. f.-a). `TrustServerCertificate=True` acepta el certificado que SQL Server genera solo; en la institución conviene instalar un certificado propio y cambiarlo a `False`.
- Si `conexion.txt` tiene una contraseña (`Password=`), el programa la cifra la primera vez con **DPAPI** de Windows (`ProtectedData`, Microsoft, s. f.-c) y la línea queda como `cifrado:…`. Solo se puede descifrar en esa misma computadora.

### 2.9 Errores sin detalles técnicos

Los errores de SQL Server que no son mensajes propios del sistema se muestran como "No se pudo trabajar con la base de datos" con un **código para soporte** (fecha y hora). El detalle se guarda en `%LOCALAPPDATA%\ManosSolidarias\errores.log`. En ese archivo nunca hay contraseñas, porque los procedimientos ya no las reciben.

### 2.10 Otros cuidados

- Aviso de **Bloq Mayús** activado en la ventana de inicio.
- Las copias de la contraseña en memoria (bytes y hashes) se borran con `Array.Clear` en cuanto se usan, y las casillas de contraseña se vacían al cerrar cada ventana.
- Todo sigue usando **procedimientos con parámetros**, que impiden la inyección SQL.

## 3. Cómo comprobarlo

| N.º | Prueba | Resultado esperado |
|---|---|---|
| S1 | Ingresar con `admin` / `admin12345` | No entra; mismo mensaje que con cualquier error |
| S2 | Crear un usuario llamado `admin` o `Root` | Lo impide el programa y también la base (error 50056 o restricción CHECK) |
| S3 | Escribir mal la contraseña 5 veces | La cuenta se bloquea 15 minutos; queda en el Historial |
| S4 | Ingresar por primera vez con un usuario de prueba | Pide crear una contraseña propia antes de continuar |
| S5 | Crear la contraseña `Admin12345!` o `Password#2026` | La rechaza: la primera por la secuencia 1234 y la segunda por ser de las más usadas |
| S6 | `SELECT * FROM Usuarios` con el rol del programa (script 3) | Error 229: permiso denegado |
| S7 | `DELETE FROM Historial` | Error 50060 |
| S8 | Dejar el programa 10 minutos sin tocar | Vuelve a la ventana de inicio con el aviso de inactividad |
| S9 | Buscar `#2026` en el script 2 | No aparece: solo hay sal y hash en hexadecimal |

## 4. Límites conocidos

- La revisión de las reglas de la contraseña la hace el programa; la base solo puede comprobar que recibió una sal de 16 bytes, un hash de 32 bytes y al menos 100 000 repeticiones, porque nunca ve la contraseña.
- Quien tenga acceso de **administrador de SQL Server** (`sysadmin`) puede saltarse los permisos de la base. Por eso esas cuentas deben ser pocas y con contraseñas fuertes, y conviene desactivar `sa` (los comandos están en el README de `base-de-datos`).
- El bloqueo por intentos permite que alguien bloquee a propósito la cuenta de otra persona por 15 minutos. Es el costo aceptado para impedir que se adivinen contraseñas.

## Referencias

Microsoft. (s. f.-a). *Configuración del motor de base de datos de SQL Server para cifrar conexiones*. Microsoft Learn. https://learn.microsoft.com/es-es/sql/database-engine/configure-windows/configure-sql-server-encryption

Microsoft. (s. f.-b). *Rfc2898DeriveBytes Clase*. Microsoft Learn. https://learn.microsoft.com/es-es/dotnet/api/system.security.cryptography.rfc2898derivebytes

Microsoft. (s. f.-c). *ProtectedData Clase*. Microsoft Learn. https://learn.microsoft.com/es-es/dotnet/api/system.security.cryptography.protecteddata

Moriarty, K., Kaliski, B., & Rusch, A. (2017). *PKCS #5: Password-based cryptography specification version 2.1* (RFC 8018). Internet Engineering Task Force. https://doi.org/10.17487/RFC8018

OWASP Foundation. (s. f.). *Password storage cheat sheet*. OWASP Cheat Sheet Series. https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html

Temoshok, D., Fenton, J. L., Choong, Y.-Y., Lefkovitz, N., Regenscheid, A., Galluzzo, R., & Richer, J. P. (2025). *Digital identity guidelines: Authentication and authenticator management* (NIST Special Publication 800-63B-4). National Institute of Standards and Technology. https://doi.org/10.6028/NIST.SP.800-63B-4
