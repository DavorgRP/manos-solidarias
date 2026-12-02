# 04 · Arquitectura

## 1. Arquitectura en tres capas

![Arquitectura en capas](img/arquitectura.png)

| Capa | Componentes | Responsabilidad |
|---|---|---|
| Presentación | Carpeta `Formularios` (15 pantallas), carpeta `Mantenimiento` (CRUD genérico) y carpeta `Estilos` (diseño) | Mostrar datos, capturar eventos y validar lo básico |
| Lógica y acceso a datos | `BaseDatos`, `Sesion`, `Mensaje` | Ejecutar procedimientos con parámetros y transacciones; guardar el usuario, rol y nivel |
| Datos | SQL Server Express: 23 tablas, 16 funciones, 142 procedimientos, `rol_aplicacion` | Guardar los datos y hacer cumplir todas las reglas |

## 2. Organización del código C# (versión 11)

```
aplicacion/ManosSolidarias/
├── Program.cs                 Punto de entrada: login y ventana principal
├── conexion.txt               Cadena de conexión editable sin compilar
├── Datos/
│   ├── BaseDatos.cs           Conexión, parámetros, consultas y transacciones (EnTransaccion)
│   ├── Sesion.cs              Usuario conectado, rol, nivel jerárquico y sucursal
│   └── Mensaje.cs             Mensajes de éxito, aviso, error y confirmación
├── Estilos/                   Tema (colores), botones redondeados, cajas de texto, pestañas, exportador a Excel
├── Mantenimiento/             CRUD de todas las tablas
│   ├── Modelo.cs              Describe cada tabla (campos, procedimientos, permisos)
│   ├── Catalogo.cs            Las 23 entidades y sus listas desplegables
│   ├── Operaciones.cs         Nuevo, Modificar y Eliminar con sus procedimientos
│   ├── FormEditar.cs          Formulario de alta y edición que se arma solo
│   ├── FormConfirmarEliminar.cs  Motivo + contraseña + casilla de confirmación
│   └── ControlTabla.cs, FormTablaHija.cs, SelectorOpciones.cs
└── Formularios/               Una clase por pantalla (FormBase es la base común)
```

## 3. Algoritmo de control de eventos: "Eliminar un registro" (V10/V11)

```
EVENTO btnEliminar.Click
   SI no hay fila elegida → avisar y SALIR
   SI el nivel del usuario no alcanza → avisar y SALIR        // la base también lo verifica
   mostrar FormConfirmarEliminar (resumen de datos relacionados)
   SI el usuario cancela → SALIR
   INTENTAR
      sp_EliminarX(Id, IdUsuario, Motivo, HashDeContraseña)
         sp_ValidarEliminacion  → error 50041 (contraseña) o 50042 (motivo)
         revisar datos relacionados → borrar o desactivar
         sp_AnotarHistorial('Eliminación', motivo)
      recargar la tabla y avisar "Eliminado"
   SI OCURRE UN ERROR
      mostrar el mensaje de la base de datos (no se eliminó nada)
```

## 4. Eventos principales de la interfaz

| Formulario | Evento | Acción |
|---|---|---|
| FormLogin | `btnIngresar.Click` | `sp_IniciarSesion`; guarda usuario, rol y nivel en `Sesion` |
| FormPrincipal | `Shown` | `sp_NotificacionesUsuario`; doble clic lleva a la tarea exacta |
| FormFamilias | Registrar familia nueva | `FormEditar` con Casa/Departamento → `sp_RegistrarFamilia` |
| FormEntregas | `btnRegistrar.Click` | Transacción con `sp_RegistrarEntregaFamilia` y `sp_AgregarArticuloEntrega` |
| FormInventario | Pestaña Lotes | `sp_LotesSucursal` + clasificación T(l) con colores |
| FormInventario | `DarDeBaja` | `sp_DarDeBaja` con motivo Vencido, Dañado o Perdido |
| FormMantenimiento | Nuevo / Modificar / Eliminar | `sp_Registrar…`, `sp_Modificar…`, `sp_Eliminar…` de la tabla elegida |
| FormHistorial | `btnBuscar.Click` | `sp_ListarHistorial` con filtros |

## 5. Seguridad

- **Contra inyección SQL:** todas las llamadas usan `CommandType.StoredProcedure` y `SqlParameter`.
- **Mínimo privilegio:** el rol `rol_aplicacion` solo tiene `EXECUTE` y tiene prohibido (`DENY`) leer o cambiar las tablas (V12).
- **Contraseñas (V12):** el programa calcula PBKDF2-SHA256 con una sal por usuario (`Datos/Seguridad.cs`) y solo envía ese hash; la base guarda `SHA2_256` del hash. Para eliminar se vuelve a pedir la contraseña.
- **Ingreso (V12):** bloqueo después de 5 intentos, nombres como `admin` prohibidos, contraseña temporal obligatoria de cambiar y cierre de sesión por inactividad (`Datos/Inactividad.cs`).
- **Conexión (V12):** `Encrypt=True` y `conexion.txt` cifrado con DPAPI; los errores técnicos se guardan en un archivo y no se muestran en pantalla.
- El detalle completo está en [08 · Seguridad](08-seguridad.md).
- **Permisos en dos lugares:** la interfaz oculta lo que no corresponde y la base rechaza la acción.
- **Atomicidad:** donaciones y entregas con varios productos se guardan en una sola transacción.
- **Trazabilidad:** toda modificación o eliminación queda en `Historial` con su motivo.

## Referencias

Microsoft. (s. f.). *Guía de escritorio (Windows Forms .NET)*. Microsoft Learn. https://learn.microsoft.com/es-es/dotnet/desktop/winforms/

Sommerville, I. (2011). *Ingeniería de software* (9.ª ed.). Pearson Educación.
