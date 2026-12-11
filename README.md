# Hotel Vista Real · Sistema de Gestión Hotelera (SGH)

Proyecto final de **Programación V (ISB 6-1)**, Universidad Tecnológica Costarricense.
**Entregable 3:** proyecto final completo, aplicación de escritorio en WinForms.

**Profesor:** Leonardo Tomas Matamora

**Integrantes:**
- Joshua Gabriel Quesada Molina
- Bryan José Alvarado Hidalgo
- Gustavo Alonso Aguilar

## Descripción

Sistema para administrar las operaciones del Hotel Vista Real (empresa simulada): clientes, habitaciones, reservaciones, hospedaje (check-in, servicios y check-out), facturación con PDF, reportes con exportación a PDF y Excel, respaldo JSON y dashboard con gráficos. El acceso se controla con inicio de sesión y cuatro roles.

## Contenido del repositorio

| Carpeta | Contenido |
|---|---|
| `Proyecto/` | Código fuente: solución de Visual Studio, script SQL de la base de datos y `config.json` |
| `Documentacion/` | Documento final del proyecto en PDF |
| `Presentacion/` | Presentación de la exposición |
| `Capturas/` | Capturas de pantalla del sistema funcionando |
| `Entregables_anteriores/` | Entregable 1 y Entregable 2 |

## Tecnologías

C# (.NET 10) · Windows Forms · Microsoft SQL Server · ADO.NET (`Microsoft.Data.SqlClient`) · QuestPDF · ClosedXML · System.Text.Json

## Arquitectura (4 capas)

- **Entidades:** `Habitacion` (abstracta) con `HabitacionEstandar` y `HabitacionSuite`, `HabitacionFactory` (patrón Factory), `Cliente`, `Reservacion`, `Hospedaje`, `Servicio`, `DetalleServicio`, `Factura`, `Usuario`, `Rol`.
- **Datos:** una interfaz y una clase por tabla (`iClienteDatos` / `ClienteDatos`, etc.), patrón Repository, consultas con parámetros y transacciones. `Configuracion` lee `config.json`.
- **Negocio:** reglas y validaciones, permisos por rol (`Sesion`), contraseñas con SHA-256 (`Seguridad`), cálculo de facturas y `GeneradorReportes`.
- **Presentación:** formularios WinForms con diseño en `.Designer.cs`: Login, Principal, Clientes, Habitaciones, Reservaciones, Hospedaje, Facturación, Reportes y Dashboard.

## Cómo ejecutarlo

1. Abrir SQL Server Management Studio y conectarse a `localhost\SQLEXPRESS`.
2. Abrir `Proyecto/HotelVistaRealDB.sql` y ejecutarlo completo (crea la base `HotelVistaRealDB`, las 9 tablas y los datos de prueba).
3. Abrir `Proyecto/HotelVistaReal.slnx` en Visual Studio. Los paquetes NuGet se descargan solos.
4. Si el servidor tiene otro nombre, cambiar `CadenaConexion` en `Proyecto/HotelVistaReal/config.json`.
5. Presionar F5.

## Usuarios de prueba (contraseña de todos: `Hotel2026`)

| Rol | Usuario | Módulos |
|---|---|---|
| Administrador | `admin` | Todos |
| Recepcionista | `recepcion` | Clientes, Habitaciones (consulta y marcar disponible), Reservaciones, Hospedaje |
| Facturación | `facturacion` | Clientes (consulta), Facturación, Reportes |
| Gerente | `gerente` | Habitaciones (consulta), Reportes, Dashboard |
