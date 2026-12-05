# Manos Solidarias V19

## Base de datos (ManosSolidariasDB_V19)
- La tabla `ConfiguracionSeguridad` ya no está suelta: se relaciona con `Usuarios` y guarda qué Administrador la modificó y cuándo.
- Nuevos procedimientos para ver y cambiar la configuración de seguridad (intentos, bloqueo e inactividad).
- Cualquier usuario puede registrar un producto nuevo al recibir una donación; el Historial guarda quién lo hizo.
- 24 tablas, 39 índices, 20 funciones, 148 procedimientos y 1 trigger.

## Aplicación
- **Donaciones:** botón **+ Nuevo** junto a Artículo para registrar productos que no están en la lista (un Supervisor también puede crear una categoría nueva). Botones **Donaciones registradas** (con sus productos), **Donantes** y **Artículos**.
- **Exportar a Excel en todo el sistema:** Familias (lista y lista completa con integrantes), Donaciones, Donantes, Artículos, Entregas registradas (con sus productos), Inventario, Transferencias, Administración, Reportes, Historial y las 20 tablas de Mantenimiento.
- La exportación ahora crea un **libro de Excel real (.xlsx)** con encabezado de color, filtros, primera fila fija, fechas y números con formato. También se puede elegir CSV.
- Ventana de listados reutilizable con buscador, contador de registros y detalle del registro elegido.
- **Mantenimiento → Configuración de seguridad** (solo el Administrador).
- Corregido: el aviso de cierre decía "1 minutos".
