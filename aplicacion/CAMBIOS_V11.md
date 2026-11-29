# Manos Solidarias – versión 11 (C# + base de datos)

## Cómo ponerlo a funcionar

1. En SQL Server Management Studio ejecute, en este orden, `SQL/1_Creacion_ManosSolidariasDB_V10.sql`
   y `SQL/2_Datos_ManosSolidariasDB_V10.sql`. (El script 3 son consultas y pruebas: cambia algunos datos de
   ejemplo y deja desactivado al usuario Cristhian; ejecútelo solo si quiere ver las pruebas.)
2. Si su SQL Server pide usuario y contraseña, abra `ManosSolidarias/conexion.txt` y escriba la conexión en una
   línea sin `#`, por ejemplo:
   `Server=localhost;Database=ManosSolidariasDB_V10;User Id=sa;Password=SuClave;TrustServerCertificate=True;`
3. Abra `ManosSolidarias.sln` en Visual Studio y presione F5.

Usuarios de ejemplo: `Davorg` / `Caritas#2026` (Administrador), `Hector` / `Hector#2026` (Supervisor),
`Samuel` / `Samuel#2026` (Empleado).

## Novedades de la versión 11

### Base de datos: ManosSolidariasDB_V10

El programa (versión 11) se conecta a la base **ManosSolidariasDB_V10**. La versión 11 solo cambió el diseño de las
ventanas, así que usa la misma base que la versión 10: si ya la tiene creada, no hace falta volver a ejecutar los scripts.

- **Dirección detallada** en Familias, Sucursales e Instituciones: zona, calle, número de puerta, tipo de inmueble,
  nombre del edificio, piso, número de departamento y referencia.
- **Familias: Casa o Departamento.** Si vive en Departamento la base exige edificio, piso y número de departamento;
  si vive en Casa no deja llenarlos.
- **CRUD completo**: cada tabla tiene sus procedimientos para registrar, listar, obtener, modificar y eliminar.
- **Eliminar con seguridad**: permiso según el rol, contraseña, motivo y revisión de datos relacionados.
  Los usuarios y sucursales con movimientos no se borran: quedan desactivados.
- El **Historial** guarda también las modificaciones y las eliminaciones, con su motivo. No se puede editar ni borrar.
- Los procedimientos que el programa ya usaba **no cambiaron**, salvo `sp_RegistrarFamilia`,
  `sp_RegistrarInstitucion` y `sp_RegistrarSucursal`, que ahora reciben la dirección detallada.

### Familias

- **Registrar familia nueva** abre una ventana que pregunta si la familia vive en **Casa** o en **Departamento**.
  Al elegir Departamento se despliegan el nombre del edificio, el piso y el número de departamento;
  al elegir Casa desaparecen.
- La tarjeta "1. Familia" muestra la dirección completa, la referencia y el teléfono de la familia elegida.
- Botones nuevos: **Modificar datos** y **Eliminar familia**; y en el detalle, **Modificar integrante**
  y **Eliminar integrante**.

### Inventario: números de lote, tipos de lote y bajas por daño o defecto

- **Pestaña nueva "Lotes"**: todos los lotes con existencia en la sucursal, con su **N.º de lote**, artículo,
  categoría, cantidad disponible y vencimiento.
- **Tipos de lote**, cada uno con su color: **Vigente** (verde), **Por vencer** en 30 días (ámbar), **Vencido** (rojo)
  y **No perecedero** (azul). Se puede filtrar por tipo y por categoría.
- El **N.º de lote** ahora es la primera columna en Lotes, Por vencer, Vencidos y Bajas registradas.
- **Dar de baja cualquier lote**: antes solo se podía desde Por vencer o Vencidos, así que los productos sin
  vencimiento (frazadas, colchones, ropa) no se podían dar de baja. Ahora se elige el lote en la pestaña Lotes.
- **El panel de baja siempre dice qué producto es**: al elegir un producto en "Stock disponible" (o un lote en las
  otras pestañas) el panel muestra en rojo el producto, el lote y cuánto queda. Si el producto tiene varios lotes,
  se elige cuál en la lista "Lote". Los mensajes de confirmación también nombran el producto.
- Motivo **"Dañado o defectuoso"**: en la base se guarda como "Dañado" (la base V10 acepta Vencido, Dañado y Perdido)
  y el detalle del daño o defecto se escribe en la observación, que es obligatoria.

### Diseño renovado: blanco y rojo, con colores de acento

- **Fondo casi blanco** en todas las pantallas, para que las tarjetas blancas y el rojo resalten.
- **Menú lateral rojo con degradado**: letras blancas, logotipo en un cuadro blanco con la cruz roja y la opción
  abierta como una pastilla blanca con letra roja.
- **Botones**: el principal tiene un degradado rojo; el secundario es blanco y, al pasar el ratón, se tiñe de rosado
  con borde y letra rojos. Esquinas más redondeadas.
- **Cajas de texto** con borde gris suave que se vuelve **rojo al escribir** (antes el borde era negro).
- **Tarjetas** con esquinas más redondeadas y sombra más marcada.
- **Listas**: encabezado rosado con letra roja y filas más altas.
- **Pestañas**: la elegida va sobre una pastilla rosada, con la línea roja debajo.
- **Título de cada módulo** con una barra roja de acento debajo.
- **Colores de acento** además del rojo: azul (información y solicitudes), turquesa, morado, verde (todo en orden)
  y ámbar (avisos).

Todo el estilo sigue en la carpeta `Estilos`; los colores están al inicio de `Tema.cs`, por si quiere ajustarlos.

### Notificaciones que llevan directamente a la tarea

Al hacer doble clic en una notificación (o clic en una tarjeta de Inicio) el sistema ya no abre solo el módulo:
lo deja en la tarea exacta.

| Notificación | A dónde lleva |
|---|---|
| Familias sin ayuda hace 15 días o más | Familias, con la lista "Por atender" ya cargada |
| Lotes que vencen en los próximos 15 días | Inventario, pestaña "Por vencer" filtrada a 15 días |
| Lotes vencidos pendientes de baja | Inventario, pestaña "Vencidos" |
| Artículos por debajo del stock mínimo | Inventario, pestaña "Stock disponible" |
| Solicitudes que esperan su respuesta | Transferencias, con la primera solicitud pendiente ya marcada |
| Transferencias que debe confirmar | Transferencias, con el primer envío por recibir ya marcado |
| Entregas o acciones registradas hoy | Historial, filtrado al día de hoy |
| Emergencias activas / familias críticas del país | Reportes, con el reporte ya generado |

### Alertas más visibles

- El botón de notificaciones del encabezado ahora es una **campana con el número de avisos en un círculo**.
  Si hay alguna alerta de importancia **Alta** se pone **rojo y parpadea**; con avisos menores queda ámbar;
  sin pendientes, blanco con un visto verde.
- La ventana de notificaciones muestra una **franja roja** con la cantidad de alertas urgentes, ordena la lista
  con lo más importante arriba y resalta esas filas con fondo rosado y negrita.

### Autocompletado con lo que ya está en la base

Lo que la base ya conoce no se vuelve a escribir; lo que cambia cada vez (cantidades, montos, fechas de
vencimiento, observaciones) lo sigue escribiendo el encargado.

- **Carnet ya registrado**: al escribir el carnet de un integrante, si esa persona ya existe el sistema avisa
  quién es y de qué familia, y ofrece abrir esa familia en vez de registrarla otra vez.
- **Donante ya registrado**: la caja "Nombre" del donante nuevo sugiere los donantes existentes mientras se escribe;
  si el nombre coincide con uno, lo deja seleccionado y no pide sus datos de nuevo.
- **Dirección**: al elegir la comunidad, la zona se rellena sola con ese nombre (se puede cambiar). Las cajas de
  zona, calle y edificio sugieren los valores que ya usan otras familias.

### Diseño de las ventanas de registro y modificación

- **Encabezado** con un icono (un "+" al registrar, un lápiz al modificar), el título y el aviso de los datos obligatorios.
- Los datos van en una **tarjeta blanca agrupados por secciones** (Dirección, Datos del departamento, Contacto).
- **Cajas redondeadas** que se marcan en rojo al escribir, igual que en el inicio de sesión.
- La etiqueta va **encima** de cada caja y el asterisco de obligatorio se ve en rojo.
- **Casa o Departamento se elige con dos botones grandes**; la opción elegida queda en rojo y la ventana
  crece o se achica sola según los datos que correspondan.
- Los datos cortos (zona y calle, piso y número de departamento, nombres y apellidos) van **de a dos por fila**.
- Las ayudas ("S/N si no tiene número", "Opcional, 8 dígitos") se ven **dentro de la caja** mientras está vacía.
- Los combos obligatorios empiezan en "Seleccione..." en lugar de quedar en blanco.
- Los botones **Guardar** y **Cancelar** quedan abajo a la derecha.

### Advertencia al eliminar (en todo el sistema)

Antes de eliminar aparece una ventana roja que muestra el registro y pide tres cosas: escribir el **motivo**,
volver a escribir la **contraseña** y marcar que se entiende que **no se puede deshacer**. Recién entonces se habilita
"Sí, eliminar", y todavía hay una última pregunta de "¿Está seguro?" cuya respuesta por defecto es **No**.
Quitar una línea de una entrega o de una transferencia solo pide la confirmación.

### Módulo nuevo: Mantenimiento

Todas las tablas en un solo lugar, cada una con **Nuevo, Modificar y Eliminar**, un buscador y botones según el rol:
Familias (con sus integrantes), Instituciones, Donantes, Donaciones (con sus productos), Entregas (con sus productos),
Transferencias (con sus lotes), Bajas, Artículos, Categorías, Campañas, Emergencias, Departamentos, Municipios,
Comunidades, Sucursales, Usuarios, Roles y Niveles de prioridad.

- Con esto se resuelve lo que antes quedó pendiente: ya se pueden registrar **emergencias, comunidades,
  sucursales y municipios** (la base ahora tiene `sp_ListarMunicipios`).
- Donaciones, entregas, transferencias y bajas se siguen **registrando en su propio módulo** (con sus validaciones);
  en Mantenimiento se corrigen o se eliminan.

### Administración

- La pestaña **Instituciones** registra con la dirección detallada y permite **modificar** y **eliminar**
  la institución elegida en la lista.

### Código nuevo

Carpeta `Mantenimiento`: `Catalogo.cs` (describe cada tabla y los campos de su formulario), `FormEditar.cs`
(ventana de registro y modificación), `SelectorOpciones.cs` (los botones de opción), `FormConfirmarEliminar.cs` (la advertencia), `ControlTabla.cs` (lista con
botones), `Operaciones.cs` y `Modelo.cs`. Y `Formularios/FormMantenimiento.cs`. El aspecto usa el mismo `Tema`. La campana de alertas está en `Estilos/BotonAlerta.cs`.

---

# Mejoras anteriores (versión sobre la base V6)

Esta sección describe lo que ya tenía el sistema antes de la versión 11.

## Módulo nuevo: Administración (Supervisor y Administrador)

La base ya tenía estos procedimientos, pero el programa no tenía pantalla para usarlos:

| Pestaña | Quién | Procedimiento |
|---|---|---|
| Instituciones | Supervisor / Administrador | `sp_RegistrarInstitucion` |
| Campañas | Supervisor / Administrador | `sp_RegistrarCampana` |
| Cerrar emergencias | Supervisor / Administrador | `sp_CerrarEmergencia` |
| Usuarios | Solo Administrador | `sp_RegistrarUsuario` |

## Entregas

- **Reparto automático por vencimiento**: se escribe la cantidad total y el sistema la reparte entre los lotes,
  empezando por el que vence antes. Ya no aparece el error "Hay otro lote que vence antes".
- **Aviso anticipado de la regla de 7 días**: al elegir la familia se muestra cuándo recibió ayuda por última vez
  y, si aún no puede recibir, desde qué fecha podrá.
- Confirmación antes de registrar (una entrega no se puede anular).
- "Quitar" retira el artículo completo, para no dejar lotes en un orden que la base rechazaría.

## Familias

- La lista ya no "salta" a otra familia después de agregar un integrante o ajustar la prioridad.
- Se indica cuántos integrantes tiene la familia y si le falta el jefe de hogar.
- La comunidad se muestra con su municipio (hay comunidades con el mismo nombre).
- Teléfono: solo números y exactamente 8 dígitos. Avisos si la fecha de nacimiento quedó en "hoy".

## Donaciones

- Mismo artículo con el mismo vencimiento se suma en una sola fila.
- Validación de teléfono y correo del donante. Confirmación con el resumen antes de registrar.
- La fecha de vencimiento mínima es mañana (la base rechaza productos que vencen hoy).

## Inventario

- Botones **Actualizar** y **Exportar a Excel** (exporta la pestaña visible).
- No deja dar de baja más de lo que queda en el lote, ni marcar "Vencido" un lote que aún no venció.
- Para bajas por daño o pérdida se pide escribir la observación.

## Transferencias

- Pedir dos veces el mismo lote ahora suma la cantidad (antes daba un error confuso de la base).
- Al vaciar la solicitud se puede elegir otra sucursal de origen.
- Mensajes más claros: qué pasó con la transferencia y qué debe hacer cada rol.

## General

- **Inicio**: las tarjetas llevan al módulo con un clic, se pintan de verde cuando no hay pendientes y hay botón Actualizar.
- **Notificaciones**: el contador se actualiza solo cada 2 minutos.
- **Aviso antes de perder una lista sin registrar** al cambiar de módulo, cerrar sesión o cerrar la ventana.
- **Exportar a Excel** corregido (textos con punto y coma o comillas, fechas, decimales) y disponible también en Historial e Inventario.
- **Corregido**: "Quitar" borraba la fila equivocada si la grilla estaba ordenada por una columna.
- **Conexión configurable**: archivo `conexion.txt` junto al programa para cambiar de servidor sin recompilar.
- Mensajes claros cuando no hay conexión con SQL Server; ningún error inesperado cierra el programa.
- Inicio de sesión: casilla "Mostrar contraseña".
- Fechas y números con formato de Bolivia en cualquier computadora.

## Diseño visual

- **Inicio de sesión a dos paneles**: a la izquierda la presentación con degradado rojo y el logotipo;
  a la derecha el formulario, con cajas redondeadas que se marcan en rojo al escribir.
- **Menú lateral oscuro con iconos** y logotipo dibujado; el módulo abierto se ve como una pastilla roja.
- **Encabezado limpio**: fecha del día, círculo con las iniciales del usuario, rol y sucursal.
- **Inicio**: banner de bienvenida con degradado e indicadores con icono, que pasan a verde cuando no hay pendientes.
- **Tarjetas** con esquinas redondeadas, borde fino, sombra suave y una marca roja junto al título.
- **Botones redondeados** con dos jerarquías: principal (rojo) y secundario (blanco con borde gris). Muestran el foco del teclado.
- **Pestañas planas**: solo texto, con una línea roja bajo la pestaña elegida.
- **Grillas** con encabezado claro, filas más altas y **etiquetas de color** para estados, prioridades,
  importancia y nivel de alerta (Crítica, Alta, Solicitada, Enviada, Recibida...).
- **Paleta sobria**: el rojo de Cáritas queda para lo importante; el resto usa grises cálidos.
- **Contenido centrado** en pantallas anchas.

El estilo vive en la carpeta `Estilos` (`Tema.cs`, `BotonRedondo.cs`, `OpcionMenu.cs`, `PestanasPlanas.cs`).
Los iconos usan la fuente "Segoe MDL2 Assets", que viene con Windows 10 y 11.

## Lo que había quedado pendiente

Registrar emergencias, comunidades y sucursales necesitaba un procedimiento que listara los municipios.
Quedó resuelto en la versión 11 (módulo Mantenimiento).
