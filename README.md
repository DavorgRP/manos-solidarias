# Manos Solidarias

**Sistema de Información para la Gestión, Priorización y Trazabilidad de la Ayuda Humanitaria de la Pastoral Social Cáritas Bolivia.**

Proyecto Integrador I (PIN-111) · Ingeniería de Sistemas e Innovación Digital · Universidad Privada Franz Tamayo (UNIFRANZ), sede El Alto
Grupo **ImpactoIA** · Versión actual: **aplicación V19 + base de datos ManosSolidariasDB_V19** · Docente: Ing. Jaime Diego Martínez Arancibia

![Pantalla de inicio de la versión 19](documentacion/img/v19_inicio.png)

---

## ¿Qué problema resuelve?

La institución registraba a mano, en cuadernos, planillas de Excel personales y mensajes de WhatsApp, a las familias, las donaciones y las entregas. Los mismos datos se anotaban varias veces y no coincidían entre sí, por lo que no se sabía con certeza quién ya había recibido ayuda, qué había en el depósito ni qué estaba por vencer.

Manos Solidarias reúne esa información en **un solo registro, sin datos repetidos**, y:

- Calcula la **prioridad de cada familia** según niños, adultos mayores, personas enfermas, discapacidad y zona rural.
- Controla el inventario **por lote y fecha de vencimiento** y entrega primero lo que vence antes (regla **FEFO**).
- **Bloquea entregas duplicadas**: una familia no puede recibir ayuda dos veces en menos de 7 días.
- Permite **registrar productos nuevos** desde la pantalla de donaciones, sin salir de ella.
- **Exporta a Excel (.xlsx)** cualquier lista del sistema, con encabezado, filtros y fechas con formato.
- Permite **transferir recursos entre sucursales** de distintos departamentos.
- Protege el ingreso: contraseñas con sal y PBKDF2, bloqueo tras 5 intentos fallidos, cambio obligatorio de la contraseña temporal y cierre de sesión por inactividad.
- Guarda un **historial inalterable** de quién hizo cada acción.
- Funciona **sin internet** y **sin costo de licencias**.

## Tecnologías

| Parte | Tecnología |
|---|---|
| Base de datos | SQL Server Express (T-SQL): tablas en 3FN, restricciones con nombre, índices, funciones y procedimientos almacenados |
| Aplicación | C# .NET 8 · Windows Forms, arquitectura en capas |
| Conexión | Microsoft.Data.SqlClient, siempre con parámetros (sin consultas concatenadas) |
| Seguridad | PBKDF2-SHA256 con sal (600 000 repeticiones), roles, `rol_aplicacion` sin acceso directo a las tablas, historial inalterable. Detalle en [08 · Seguridad](documentacion/08-seguridad.md) |

## Estructura del repositorio

```
manos-solidarias/
├── base-de-datos/          Tres scripts de SQL Server: creación, datos y consultas (V19)
├── aplicacion/             Solución de Visual Studio (C# Windows Forms, versión 19)
├── documentacion/          Documentación técnica, capturas y entregas
│   ├── img/
│   └── entregas/           Sub productos, informe final y manual de usuario
├── CHANGELOG.md            Cambios de cada versión (V1 a V19)
└── README.md
```

## Cómo ejecutarlo

1. Abra **SQL Server Management Studio** y ejecute, en este orden:
   1. `base-de-datos/1_Creacion_ManosSolidariasDB_V19.sql`
   2. `base-de-datos/2_Datos_ManosSolidariasDB_V19.sql`
   3. `base-de-datos/3_Consultas_ManosSolidariasDB_V19.sql` (opcional: consultas y pruebas; al final restablece los usuarios de prueba)
2. Abra `aplicacion/ManosSolidarias.sln` con **Visual Studio 2022** (carga de trabajo *Desarrollo de escritorio de .NET*).
3. Si su servidor no se llama `localhost`, escriba su conexión en `aplicacion/ManosSolidarias/conexion.txt` (no hace falta volver a programar).
4. Presione **F5** e ingrese con un usuario de prueba. La primera vez el sistema le pedirá crear su propia contraseña.

Más detalles de los scripts en [base-de-datos/README.md](base-de-datos/README.md). El uso de cada pantalla está en el [manual de usuario](documentacion/entregas/Manual%20de%20Usuario%20-%20Manos%20Solidarias%20V19.pdf).

## Usuarios de prueba

| Usuario | Rol | Sucursal |
|---|---|---|
| Davorg | Administrador | Cáritas Arquidiocesana La Paz |
| Hector | Supervisor | Cáritas Diócesis de El Alto |
| Javier | Supervisor | Cáritas Tarija |
| Cristhian | Empleado | Cáritas Diócesis de El Alto |
| Samuel | Empleado | Cáritas Arquidiocesana La Paz |

> **Seguridad:** las contraseñas de prueba **no se publican** en este repositorio. Se entregan aparte al docente y al equipo. Son temporales: el primer ingreso obliga a cambiarlas.

## La base de datos en números (V19)

| Elemento | Cantidad |
|---|---|
| Tablas | 24, todas relacionadas (sin tablas sueltas) |
| Claves | 24 PK · 40 FK · 17 UNIQUE · 51 CHECK · 31 DEFAULT |
| Índices | 39 |
| Funciones | 20 (17 escalares y 3 que devuelven una tabla) |
| Procedimientos almacenados | 148 |
| Trigger | 1 (`TR_Historial_SoloAgregar`) |
| Mensajes de error propios | 61 (códigos 50001 a 50066) |

## Documentación

| Documento | Contenido |
|---|---|
| [Informe final](documentacion/entregas/Informe%20Final%20-%20Manos%20Solidarias.pdf) | Diagnóstico, objetivos, desarrollo por asignatura, resultados y trazabilidad (APA 7) |
| [Manual de usuario V19](documentacion/entregas/Manual%20de%20Usuario%20-%20Manos%20Solidarias%20V19.pdf) | Uso de cada pantalla paso a paso, con glosario |
| [Sub producto 4](documentacion/entregas/Sub%20producto%204%20-%20Manos%20Solidarias.pdf) | Prototipo final, informe de pruebas y manual (documento acumulado, versión 19) |
| [08 · Seguridad](documentacion/08-seguridad.md) | Medidas de seguridad del ingreso y cómo comprobarlas |
| [CHANGELOG](CHANGELOG.md) | Cambios de cada versión |

## Equipo ImpactoIA

| Integrante | Rol en el proyecto |
|---|---|
| Davorg Alejandro Rodriguez Paredes | Coordinación / Líder |
| Samuel Rojas Laura | Documentación / Analista |
| Pavel Mariano Laura Lovera | Diseño / UX |
| Héctor Alejandro Paredes Ramírez | Desarrollo y base de datos |
| Javier Jhonny Medrano Viscarra | Comunicación con la institución |

## Alineación con los ODS

ODS 2 Hambre cero (principal) · ODS 12 Producción y consumo responsables · ODS 10 Reducción de las desigualdades · ODS 17 Alianzas para lograr los objetivos.
