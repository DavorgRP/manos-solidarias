# Manos Solidarias

**Sistema de registro de familias, donaciones, inventario por lotes y entregas de ayuda para la Pastoral Social Cáritas Bolivia.**

Proyecto Integrador I · Ingeniería de Sistemas · Universidad Privada Franz Tamayo (UNIFRANZ), sede El Alto
Grupo **ImpactoIA** · Versión actual: **aplicación V11 + base de datos ManosSolidariasDB_V10** · Docente: Ing. Jaime Diego Martínez Arancibia

![Pantalla de inicio de la versión 11](documentacion/img/v11_inicio.png)

---

## ¿Qué problema resuelve?

La institución registraba a mano, en cuadernos y planillas separadas, a las familias, las donaciones y las entregas. Por eso no sabía con certeza quién ya recibió ayuda, qué había en el depósito ni qué estaba por vencer.

Manos Solidarias reúne esa información en un solo sistema que:

- Calcula la **prioridad de cada familia** según niños, adultos mayores, personas enfermas, discapacidad y zona rural.
- Guarda la **dirección detallada** de familias, sucursales e instituciones (zona, calle, número, Casa o Departamento, edificio, piso y referencia) para encontrarlas al entregar la ayuda.
- Controla el inventario **por lote y fecha de vencimiento**, clasifica cada lote (Vigente, Por vencer, Vencido, No perecedero) y obliga a entregar primero lo que vence antes (regla FEFO).
- **Bloquea entregas duplicadas**: una familia no puede recibir dos veces en menos de 7 días.
- Permite **transferir recursos entre sucursales** de distintos departamentos.
- Ofrece **CRUD completo** (registrar, listar, modificar y eliminar) de las 23 tablas, con **eliminación protegida** por rol, contraseña y motivo.
- Guarda un **historial** de quién hizo cada acción, incluidas las modificaciones y eliminaciones.
- Muestra **notificaciones según el rol** que llevan directamente a la tarea pendiente.

## Tecnologías

| Parte | Tecnología |
|---|---|
| Base de datos | SQL Server Express (T-SQL): tablas, restricciones con nombre, funciones y procedimientos almacenados |
| Aplicación | C# .NET 8 · Windows Forms |
| Conexión | Microsoft.Data.SqlClient, siempre con parámetros (protección contra inyección SQL) |
| Seguridad | Contraseñas cifradas con `HASHBYTES('SHA2_256')`, rol de base de datos `rol_aplicacion`, roles jerárquicos y confirmación con contraseña para eliminar |

## Estructura del repositorio

```
manos-solidarias/
├── base-de-datos/          Scripts de SQL Server (ejecutar en orden 1, 2 y 3; el 4 solo actualiza)
├── aplicacion/             Solución de Visual Studio (C# Windows Forms, versión 11)
├── documentacion/          Documentación técnica, diagramas y capturas
│   ├── img/
│   └── entregas/           Documentos entregados en cada etapa
├── CHANGELOG.md            Cambios de cada versión (V1 a V11)
└── README.md
```

## Cómo ejecutarlo (resumen)

1. Abra **SQL Server Management Studio** y ejecute, en este orden:
   1. `base-de-datos/1_Creacion_ManosSolidariasDB_V10.sql`
   2. `base-de-datos/2_Datos_ManosSolidariasDB_V10.sql`
   3. `base-de-datos/3_Consultas_ManosSolidariasDB_V10.sql` (opcional: consultas y pruebas)
2. Abra `aplicacion/ManosSolidarias.sln` con **Visual Studio 2022**.
3. Si su servidor no se llama `localhost`, escriba su conexión en `aplicacion/ManosSolidarias/conexion.txt` (no hace falta volver a programar).
4. Presione **F5** e ingrese con un usuario de prueba.

La guía completa está en [documentacion/01-manual-de-instalacion.md](documentacion/01-manual-de-instalacion.md).

## Usuarios de prueba

> Son datos de ejemplo para la demostración. En un uso real deben cambiarse.

| Usuario | Contraseña | Rol | Nivel | Sucursal |
|---|---|---|---|---|
| Davorg | Caritas#2026 | Administrador | 1 · Nacional | Cáritas Arquidiocesana La Paz |
| Hector | Hector#2026 | Supervisor | 2 · Sucursal | Cáritas Diócesis de El Alto |
| Javier | Javier#2026 | Supervisor | 2 · Sucursal | Cáritas Tarija |
| Cristhian | Cristhian#2026 | Empleado | 3 · Operativo | Cáritas Diócesis de El Alto |
| Samuel | Samuel#2026 | Empleado | 3 · Operativo | Cáritas Arquidiocesana La Paz |

## La base de datos en números (V10)

| Elemento | Cantidad |
|---|---|
| Tablas | 23 (todas relacionadas) |
| Funciones | 16 |
| Procedimientos almacenados | 142 |
| Restricciones con nombre | 23 PK · 39 FK · 17 UNIQUE · 41 CHECK · 21 DEFAULT |
| Mensajes de error propios | 52 (códigos 50001 a 50055) |

## Documentación técnica

| Documento | Contenido |
|---|---|
| [01 · Manual de instalación](documentacion/01-manual-de-instalacion.md) | Requisitos, ejecución de scripts, conexión y problemas comunes |
| [02 · Base de datos](documentacion/02-base-de-datos.md) | Modelo ER, diccionario de datos, funciones, procedimientos y reglas |
| [03 · Modelo matemático](documentacion/03-modelo-matematico.md) | Prioridad, stock por lote, FEFO, tipos de lote, regla de 7 días y consumo con derivadas |
| [04 · Arquitectura](documentacion/04-arquitectura.md) | Capas, organización del código, eventos y seguridad |
| [05 · Roles y permisos](documentacion/05-roles-y-permisos.md) | Jerarquía de roles, eliminación protegida, notificaciones e historial |
| [06 · Manual de usuario](documentacion/06-manual-de-usuario.md) | Uso de cada pantalla con capturas |
| [07 · Pruebas](documentacion/07-pruebas.md) | Casos de prueba de las reglas del negocio y resultado esperado |

## Equipo ImpactoIA

| Integrante | Rol en el proyecto |
|---|---|
| Davorg Alejandro Rodriguez Paredes | Coordinación / Líder |
| Samuel Rojas | Documentación / Analista |
| Pavel Laura | Diseño / UX |
| Hector Paredes | Desarrollo y base de datos |
| Javier Medrano | Comunicación con la institución |

## Alineación con los ODS

ODS 2 Hambre cero (principal) · ODS 12 Producción y consumo responsables · ODS 1 Fin de la pobreza · ODS 10 Reducción de las desigualdades · ODS 17 Alianzas para lograr los objetivos · ODS 6 Agua limpia.

## Referencias

Chen, P. P.-S. (1976). The entity-relationship model: Toward a unified view of data. *ACM Transactions on Database Systems, 1*(1), 9–36. https://doi.org/10.1145/320434.320440

Microsoft. (s. f.). *Documentación de SQL Server*. Microsoft Learn. https://learn.microsoft.com/es-es/sql/sql-server/

Microsoft. (s. f.). *Guía de escritorio (Windows Forms .NET)*. Microsoft Learn. https://learn.microsoft.com/es-es/dotnet/desktop/winforms/

Naciones Unidas. (2015). *Transformar nuestro mundo: La Agenda 2030 para el Desarrollo Sostenible* (A/RES/70/1). https://www.un.org/sustainabledevelopment/es/

Pastoral Social Cáritas Bolivia. (s. f.). *Pastoral Social Cáritas Bolivia*. https://www.caritasbolivia.org
