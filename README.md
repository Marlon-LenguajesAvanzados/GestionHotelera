# Sistema de Gestión Hotelera – Hotel Colibrí Dorado

Aplicación web para administrar la operación diaria del Hotel Colibrí Dorado: usuarios y permisos, habitaciones, huéspedes, reservas, check-in y check-out, consumos, facturación, pagos y reportes.

Proyecto programado del curso **IS092 Lenguajes Avanzados**, Universidad Católica de Costa Rica.

**Integrantes:** Marlon Walberto Delgado Camacho y Brayan Araya Rojas
**Profesor:** MSc. Allam Mauricio Fernández Rivera

## Tecnologías

- C# con ASP.NET Core MVC (.NET 10)
- Entity Framework Core 10 (Code First) con SQL Server
- LINQ para consultas y reportes
- Ajax con jQuery
- Servicio WCF con CoreWCF 1.9.2
- Bootstrap, Bootstrap Icons y Chart.js

## Requisitos

- Visual Studio 2026 con la carga de trabajo **ASP.NET y desarrollo web**
- SDK de .NET 10
- SQL Server Express (o cualquier edición de SQL Server)
- SQL Server Management Studio (opcional, para revisar la base de datos)

## Cómo ejecutar el proyecto

1. Clonar el repositorio y abrir `GestionHotelera.slnx` en Visual Studio.
2. Cambiarse a la rama `develop` (o `master` en la versión final).
3. En `appsettings.json`, ajustar el nombre del servidor en la cadena de conexión:

   ```json
   "DefaultConnection": "Server=NOMBRE-DEL-EQUIPO\\SQLEXPRESS;Database=HotelDB;Trusted_Connection=True;TrustServerCertificate=True"
   ```

   Este cambio es local y no se debe subir al repositorio.
4. Compilar con **Ctrl + Shift + B** para restaurar los paquetes NuGet.
5. En **Herramientas → Administrador de paquetes NuGet → Consola del Administrador de paquetes**, ejecutar:

   ```
   Update-Database
   ```

   Esto crea la base de datos `HotelDB` con todas las tablas y los datos iniciales.
6. Ejecutar con **F5**.

## Usuario de prueba

| Usuario | Contraseña | Rol |
|---|---|---|
| admin | Admin123* | Administrador |

Los demás usuarios y roles se crean desde el módulo de Seguridad.

## Datos iniciales

Las migraciones cargan:

- 3 roles: Administrador, Recepcionista y Contabilidad, con sus permisos de menú.
- 4 tipos de habitación: Sencilla, Doble, Familiar y Suite.
- 11 habitaciones en 3 pisos, con una en Limpieza y otra en Mantenimiento.
- 3 huéspedes de prueba, uno con cada tipo de identificación (cédula, pasaporte y DIMEX).
- El catálogo inicial de servicios adicionales.

## Estructura de carpetas

```
GestionHotelera/
├── Controllers/       Controladores MVC de cada módulo
├── Helpers/           Constantes de estados, formato de colones, cifrado y filtro de permisos
├── Migrations/        Migraciones de Entity Framework Core
├── Models/            Entidades, contexto de datos (Models/Data) y ViewModels
├── Services/          Lógica de reservas, permisos y servicio WCF de facturación
├── ViewComponents/    Menú lateral según el rol del usuario
├── Views/             Vistas Razor de cada módulo
└── wwwroot/           CSS, JavaScript, imágenes y librerías
```

## Ramas del repositorio

- `master`: versión final de la entrega.
- `develop`: integración de todos los módulos.
- `feature/...`: una rama por módulo, unida a `develop` mediante Pull Request.

## Módulos de Marlon Delgado Camacho (Seguridad y RF-01 a RF-07)

### Seguridad

- CuentaController: inicio y cierre de sesión con autenticación por cookies. Las contraseñas se cifran con PBKDF2 (SHA-256, 100 000 iteraciones y sal aleatoria). La sesión vence después de 8 horas sin actividad.
- Tablas: Rol, Usuario, UsuarioRol, OpcionMenu, RolOpcionMenu.
- Permisos guardados en la base de datos. MenuViewComponent arma el menú lateral según el rol y el atributo `[ValidarPermiso]` (con PermisoService) revisa el permiso en cada solicitud.
- UsuariosController y RolesController: mantenimiento de usuarios, roles y permisos del menú.

### Tipos de habitación y habitaciones (RF-01, RF-02)

- Tablas: TipoHabitacion, Habitacion.
- TiposHabitacionController: CRUD con nombre único, capacidad y tarifa por noche. No permite eliminar un tipo con habitaciones asociadas.
- HabitacionesController: CRUD con número único, piso, tipo y estado (Disponible, Ocupada, Limpieza o Mantenimiento), filtros, resumen por estado y mapa visual por pisos.

### Reservas (RF-03, RF-04, RF-05)

- Tabla: Reserva.
- ReservaService: lógica de disponibilidad y traslape de fechas, reutilizada en la búsqueda, la creación y la modificación.
- ReservasController:
  - Disponibilidad: búsqueda por fechas, personas y tipo, cargada por Ajax (vista parcial _ResultadosDisponibilidad).
  - Crear: transacción serializable para evitar reservas dobles, tarifa fija y comprobante imprimible.
  - Editar y cancelar: solo reservas confirmadas. La cancelación exige un motivo y queda en el historial.

### Check-in y check-out (RF-06, RF-07)

- Tabla: Estadia (1 a 1 con Reserva). Es el punto de unión con el módulo de facturación por medio de IdEstadia.
- EstadiasController:
  - CheckIn: crea la estadía, pasa la reserva a "En curso" y la habitación a "Ocupada" en una sola transacción.
  - CheckOut: cierra la estadía, pasa la reserva a "Finalizada" y la habitación a "Limpieza". Exige que la factura de la estadía esté pagada.

### Migraciones agregadas

InicialSeguridad, UsuarioAdmin, PermisosPorRol, TiposHabitacion, Habitaciones, Huespedes, Reservas, Estadias.

## Módulos de Brayan Araya Rojas (RF-08 a RF-16)

### Huéspedes (RF-08, RF-09)

- HuespedesController: CRUD con validación de cédula (9 dígitos), DIMEX y pasaporte, identificación única y campos solo letras.
- Historial: reservas y estadías de cada huésped con su total.

### Servicios y consumos (RF-10, RF-11)

- Tablas: Servicio, Consumo.
- ServiciosController: catálogo con categorías, precio y estado.
- ConsumosController: carga servicios a una estadía abierta (FechaCheckOut nulo) mediante Ajax (jQuery `$.post` y vista parcial _ListaConsumos).

### Facturación y pagos (RF-12, RF-13)

- Tablas: Factura, Pago.
- Servicio WCF (CoreWCF 1.9.2): IFacturacionService / FacturacionService.
  - Endpoint: `/Services/FacturacionService.svc` (BasicHttpBinding sobre HTTPS)
  - WSDL: `/Services/FacturacionService.svc?wsdl`
  - Operación CalcularFactura(idEstadia): hospedaje (noches x tarifa) + consumos + IVA 13 %.
- FacturasController usa el servicio para la vista previa y la emisión (número F-000001).
- PagosController: pagos parciales (efectivo, tarjeta, transferencia, SINPE Móvil). Al llegar el saldo a cero, la factura pasa a Pagada.
- Regla: EstadiasController.ConfirmarCheckOut exige factura pagada.

### Reportes y dashboard (RF-14, RF-15, RF-16)

- ReportesController: ocupación e ingresos por rango de fechas con consultas LINQ (GroupBy, Sum).
- DashboardController: indicadores del día (ocupación, llegadas, salidas e ingresos). El gráfico de 7 días se carga por Ajax desde la acción Datos (JSON) con Chart.js.

### Migraciones agregadas

Servicios, Consumos, Facturacion.
