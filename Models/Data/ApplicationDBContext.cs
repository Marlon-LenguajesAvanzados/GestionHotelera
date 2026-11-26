using GestionHotelera.Helpers;
using Microsoft.EntityFrameworkCore;

namespace GestionHotelera.Models.Data
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options) : base(options)
        {
        }

        public DbSet<Rol> Roles { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<UsuarioRol> UsuarioRoles { get; set; }
        public DbSet<OpcionMenu> OpcionesMenu { get; set; }
        public DbSet<RolOpcionMenu> RolOpcionesMenu { get; set; }
        public DbSet<TipoHabitacion> TiposHabitacion { get; set; }
        public DbSet<Habitacion> Habitaciones { get; set; }
        public DbSet<Huesped> Huespedes { get; set; }
        public DbSet<Reserva> Reservas { get; set; }
        public DbSet<Estadia> Estadias { get; set; }
        public DbSet<Servicio> Servicios { get; set; }
        public DbSet<Consumo> Consumos { get; set; }
        public DbSet<Factura> Facturas { get; set; }
        public DbSet<Pago> Pagos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Rol>().ToTable("Rol");
            modelBuilder.Entity<Rol>().HasIndex(r => r.Nombre).IsUnique();

            modelBuilder.Entity<Usuario>().ToTable("Usuario");
            modelBuilder.Entity<Usuario>().HasIndex(u => u.NombreUsuario).IsUnique();

            modelBuilder.Entity<UsuarioRol>().ToTable("UsuarioRol");
            modelBuilder.Entity<UsuarioRol>().HasKey(ur => new { ur.IdUsuario, ur.IdRol });

            modelBuilder.Entity<UsuarioRol>()
                .HasOne(ur => ur.Usuario)
                .WithMany(u => u.UsuarioRoles)
                .HasForeignKey(ur => ur.IdUsuario);

            modelBuilder.Entity<UsuarioRol>()
                .HasOne(ur => ur.Rol)
                .WithMany(r => r.UsuarioRoles)
                .HasForeignKey(ur => ur.IdRol);

            modelBuilder.Entity<OpcionMenu>().ToTable("OpcionMenu");
            modelBuilder.Entity<OpcionMenu>().HasIndex(o => new { o.Controlador, o.Accion }).IsUnique();

            modelBuilder.Entity<RolOpcionMenu>().ToTable("RolOpcionMenu");
            modelBuilder.Entity<RolOpcionMenu>().HasKey(ro => new { ro.IdRol, ro.IdOpcionMenu });

            modelBuilder.Entity<RolOpcionMenu>()
                .HasOne(ro => ro.Rol)
                .WithMany(r => r.RolOpciones)
                .HasForeignKey(ro => ro.IdRol);

            modelBuilder.Entity<RolOpcionMenu>()
                .HasOne(ro => ro.OpcionMenu)
                .WithMany(o => o.RolOpciones)
                .HasForeignKey(ro => ro.IdOpcionMenu);

            modelBuilder.Entity<TipoHabitacion>().ToTable("TipoHabitacion");
            modelBuilder.Entity<TipoHabitacion>().HasIndex(t => t.Nombre).IsUnique();

            modelBuilder.Entity<Habitacion>().ToTable("Habitacion", t =>
                t.HasCheckConstraint("CK_Habitacion_Estado", "[Estado] IN ('Disponible', 'Ocupada', 'Limpieza', 'Mantenimiento')"));
            modelBuilder.Entity<Habitacion>().HasIndex(h => h.Numero).IsUnique();

            modelBuilder.Entity<Habitacion>()
                .HasOne(h => h.TipoHabitacion)
                .WithMany(t => t.Habitaciones)
                .HasForeignKey(h => h.IdTipoHabitacion)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Huesped>().ToTable("Huesped", t =>
                t.HasCheckConstraint("CK_Huesped_TipoIdentificacion", "[TipoIdentificacion] IN (N'Cédula', N'Pasaporte', N'DIMEX')"));
            modelBuilder.Entity<Huesped>().HasIndex(h => h.Identificacion).IsUnique();

            modelBuilder.Entity<Reserva>().ToTable("Reserva", t =>
            {
                t.HasCheckConstraint("CK_Reserva_Estado", "[Estado] IN ('Confirmada', 'EnCurso', 'Finalizada', 'Cancelada')");
                t.HasCheckConstraint("CK_Reserva_Fechas", "[FechaSalida] > [FechaEntrada]");
            });
            modelBuilder.Entity<Reserva>().HasIndex(r => new { r.IdHabitacion, r.FechaEntrada, r.FechaSalida });

            modelBuilder.Entity<Reserva>()
                .HasOne(r => r.Huesped)
                .WithMany()
                .HasForeignKey(r => r.IdHuesped)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Reserva>()
                .HasOne(r => r.Habitacion)
                .WithMany()
                .HasForeignKey(r => r.IdHabitacion)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Reserva>()
                .HasOne(r => r.UsuarioRegistro)
                .WithMany()
                .HasForeignKey(r => r.IdUsuarioRegistro)
                .OnDelete(DeleteBehavior.Restrict);

            // Additional services catalog (RF-10)
            modelBuilder.Entity<Servicio>().ToTable("Servicio", t =>
                t.HasCheckConstraint("CK_Servicio_Categoria", "[Categoria] IN (N'Restaurante', N'Bar', N'Lavandería', N'Spa', N'Transporte', N'Tours', N'Otro')"));
            modelBuilder.Entity<Servicio>().HasIndex(s => s.Nombre).IsUnique();
            modelBuilder.Entity<Servicio>().HasData(
                new Servicio { IdServicio = 1, Nombre = "Desayuno buffet", Categoria = "Restaurante", Descripcion = "Desayuno típico e internacional", Precio = 8500, Activo = true },
                new Servicio { IdServicio = 2, Nombre = "Lavado y planchado", Categoria = "Lavandería", Descripcion = "Por bolsa de ropa", Precio = 6000, Activo = true },
                new Servicio { IdServicio = 3, Nombre = "Masaje relajante 60 min", Categoria = "Spa", Precio = 35000, Activo = true },
                new Servicio { IdServicio = 4, Nombre = "Traslado al aeropuerto", Categoria = "Transporte", Precio = 25000, Activo = true },
                new Servicio { IdServicio = 5, Nombre = "Tour a la catarata", Categoria = "Tours", Descripcion = "Guiado, medio día", Precio = 30000, Activo = true });

            // Charges of services to a stay (RF-11)
            modelBuilder.Entity<Consumo>().ToTable("Consumo", t =>
                t.HasCheckConstraint("CK_Consumo_Cantidad", "[Cantidad] > 0"));

            modelBuilder.Entity<Consumo>()
                .HasOne(c => c.Estadia)
                .WithMany()
                .HasForeignKey(c => c.IdEstadia)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Consumo>()
                .HasOne(c => c.Servicio)
                .WithMany()
                .HasForeignKey(c => c.IdServicio)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Consumo>()
                .HasOne(c => c.UsuarioRegistro)
                .WithMany()
                .HasForeignKey(c => c.IdUsuarioRegistro)
                .OnDelete(DeleteBehavior.Restrict);

            // Invoices (RF-12): one invoice per stay, unique number.
            modelBuilder.Entity<Factura>().ToTable("Factura", t =>
                t.HasCheckConstraint("CK_Factura_Estado", "[Estado] IN ('Pendiente', 'Pagada')"));
            modelBuilder.Entity<Factura>().HasIndex(f => f.IdEstadia).IsUnique();
            modelBuilder.Entity<Factura>().HasIndex(f => f.NumeroFactura).IsUnique();

            modelBuilder.Entity<Factura>()
                .HasOne(f => f.Estadia)
                .WithMany()
                .HasForeignKey(f => f.IdEstadia)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Factura>()
                .HasOne(f => f.UsuarioEmision)
                .WithMany()
                .HasForeignKey(f => f.IdUsuarioEmision)
                .OnDelete(DeleteBehavior.Restrict);

            // Payments (RF-13)
            modelBuilder.Entity<Pago>().ToTable("Pago", t =>
                t.HasCheckConstraint("CK_Pago_Monto", "[Monto] > 0"));

            modelBuilder.Entity<Pago>()
                .HasOne(p => p.Factura)
                .WithMany(f => f.Pagos)
                .HasForeignKey(p => p.IdFactura)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Pago>()
                .HasOne(p => p.UsuarioRegistro)
                .WithMany()
                .HasForeignKey(p => p.IdUsuarioRegistro)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Estadia>().ToTable("Estadia", t =>
                t.HasCheckConstraint("CK_Estadia_Fechas", "[FechaCheckOut] IS NULL OR [FechaCheckOut] >= [FechaCheckIn]"));
            modelBuilder.Entity<Estadia>().HasIndex(e => e.IdReserva).IsUnique();

            modelBuilder.Entity<Estadia>()
                .HasOne(e => e.Reserva)
                .WithOne()
                .HasForeignKey<Estadia>(e => e.IdReserva)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Estadia>()
                .HasOne(e => e.UsuarioCheckIn)
                .WithMany()
                .HasForeignKey(e => e.IdUsuarioCheckIn)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Estadia>()
                .HasOne(e => e.UsuarioCheckOut)
                .WithMany()
                .HasForeignKey(e => e.IdUsuarioCheckOut)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Rol>().HasData(
                new Rol { IdRol = 1, Nombre = "Administrador", Descripcion = "Acceso total al sistema", Activo = true },
                new Rol { IdRol = 2, Nombre = "Recepcionista", Descripcion = "Reservas, check-in, check-out y huéspedes", Activo = true },
                new Rol { IdRol = 3, Nombre = "Contabilidad", Descripcion = "Facturación, pagos y reportes", Activo = true }
            );

            modelBuilder.Entity<Usuario>().HasData(
                new Usuario
                {
                    IdUsuario = 1,
                    NombreUsuario = "admin",
                    NombreCompleto = "Administrador del Sistema",
                    ContrasenaHash = "PBKDF2$100000$dtKXFaheklvnvP1dBgLsdw==$8cNuQD/N1OJVQDZ/obJ/O76xY7g3ykVaDd8UTwVmFy0=",
                    Activo = true,
                    FechaCreacion = new DateTime(2026, 11, 9)
                }
            );

            modelBuilder.Entity<UsuarioRol>().HasData(
                new UsuarioRol { IdUsuario = 1, IdRol = 1 }
            );

            modelBuilder.Entity<OpcionMenu>().HasData(
                new OpcionMenu { IdOpcionMenu = 1, Modulo = "Seguridad", Nombre = "Usuarios", Controlador = "Usuarios", Accion = "Index", Orden = 1, Activo = true },
                new OpcionMenu { IdOpcionMenu = 2, Modulo = "Seguridad", Nombre = "Roles", Controlador = "Roles", Accion = "Index", Orden = 2, Activo = true },
                new OpcionMenu { IdOpcionMenu = 3, Modulo = "Habitaciones", Nombre = "Tipos de habitación", Controlador = "TiposHabitacion", Accion = "Index", Orden = 3, Activo = true },
                new OpcionMenu { IdOpcionMenu = 4, Modulo = "Habitaciones", Nombre = "Habitaciones", Controlador = "Habitaciones", Accion = "Index", Orden = 4, Activo = true },
                new OpcionMenu { IdOpcionMenu = 5, Modulo = "Reservas", Nombre = "Disponibilidad", Controlador = "Reservas", Accion = "Disponibilidad", Orden = 5, Activo = true },
                new OpcionMenu { IdOpcionMenu = 6, Modulo = "Reservas", Nombre = "Reservas", Controlador = "Reservas", Accion = "Index", Orden = 6, Activo = true },
                new OpcionMenu { IdOpcionMenu = 7, Modulo = "Reservas", Nombre = "Check-in / Check-out", Controlador = "Estadias", Accion = "Index", Orden = 7, Activo = true },
                new OpcionMenu { IdOpcionMenu = 8, Modulo = "Huéspedes", Nombre = "Huéspedes", Controlador = "Huespedes", Accion = "Index", Orden = 8, Activo = true },
                new OpcionMenu { IdOpcionMenu = 9, Modulo = "Huéspedes", Nombre = "Consumos", Controlador = "Consumos", Accion = "Index", Orden = 9, Activo = true },
                new OpcionMenu { IdOpcionMenu = 10, Modulo = "Facturación", Nombre = "Servicios", Controlador = "Servicios", Accion = "Index", Orden = 10, Activo = true },
                new OpcionMenu { IdOpcionMenu = 11, Modulo = "Facturación", Nombre = "Facturas", Controlador = "Facturas", Accion = "Index", Orden = 11, Activo = true },
                new OpcionMenu { IdOpcionMenu = 12, Modulo = "Facturación", Nombre = "Pagos", Controlador = "Pagos", Accion = "Index", Orden = 12, Activo = true },
                new OpcionMenu { IdOpcionMenu = 13, Modulo = "Reportes", Nombre = "Reportes", Controlador = "Reportes", Accion = "Index", Orden = 13, Activo = true },
                new OpcionMenu { IdOpcionMenu = 14, Modulo = "Reportes", Nombre = "Dashboard", Controlador = "Dashboard", Accion = "Index", Orden = 14, Activo = true }
            );

            modelBuilder.Entity<RolOpcionMenu>().HasData(
                new RolOpcionMenu { IdRol = 2, IdOpcionMenu = 4 },
                new RolOpcionMenu { IdRol = 2, IdOpcionMenu = 5 },
                new RolOpcionMenu { IdRol = 2, IdOpcionMenu = 6 },
                new RolOpcionMenu { IdRol = 2, IdOpcionMenu = 7 },
                new RolOpcionMenu { IdRol = 2, IdOpcionMenu = 8 },
                new RolOpcionMenu { IdRol = 2, IdOpcionMenu = 9 },
                new RolOpcionMenu { IdRol = 2, IdOpcionMenu = 14 },
                new RolOpcionMenu { IdRol = 3, IdOpcionMenu = 11 },
                new RolOpcionMenu { IdRol = 3, IdOpcionMenu = 12 },
                new RolOpcionMenu { IdRol = 3, IdOpcionMenu = 13 },
                new RolOpcionMenu { IdRol = 3, IdOpcionMenu = 14 }
            );

            modelBuilder.Entity<TipoHabitacion>().HasData(
                new TipoHabitacion { IdTipoHabitacion = 1, Nombre = "Sencilla", Descripcion = "Una cama individual, ideal para viajeros solos", Capacidad = 1, TarifaNoche = 35000m },
                new TipoHabitacion { IdTipoHabitacion = 2, Nombre = "Doble", Descripcion = "Dos camas individuales o una cama queen", Capacidad = 2, TarifaNoche = 55000m },
                new TipoHabitacion { IdTipoHabitacion = 3, Nombre = "Familiar", Descripcion = "Dos camas queen y sofá cama", Capacidad = 4, TarifaNoche = 85000m },
                new TipoHabitacion { IdTipoHabitacion = 4, Nombre = "Suite", Descripcion = "Cama king, sala y jacuzzi con vista a la montaña", Capacidad = 2, TarifaNoche = 120000m }
            );

            modelBuilder.Entity<Habitacion>().HasData(
                new Habitacion { IdHabitacion = 1, Numero = "101", Piso = 1, IdTipoHabitacion = 1, Estado = EstadosHabitacion.Disponible, Activo = true },
                new Habitacion { IdHabitacion = 2, Numero = "102", Piso = 1, IdTipoHabitacion = 1, Estado = EstadosHabitacion.Disponible, Activo = true },
                new Habitacion { IdHabitacion = 3, Numero = "103", Piso = 1, IdTipoHabitacion = 2, Estado = EstadosHabitacion.Disponible, Activo = true },
                new Habitacion { IdHabitacion = 4, Numero = "104", Piso = 1, IdTipoHabitacion = 2, Estado = EstadosHabitacion.Limpieza, Activo = true },
                new Habitacion { IdHabitacion = 5, Numero = "201", Piso = 2, IdTipoHabitacion = 2, Estado = EstadosHabitacion.Disponible, Activo = true },
                new Habitacion { IdHabitacion = 6, Numero = "202", Piso = 2, IdTipoHabitacion = 2, Estado = EstadosHabitacion.Mantenimiento, Observaciones = "Reparación del aire acondicionado", Activo = true },
                new Habitacion { IdHabitacion = 7, Numero = "203", Piso = 2, IdTipoHabitacion = 3, Estado = EstadosHabitacion.Disponible, Activo = true },
                new Habitacion { IdHabitacion = 8, Numero = "204", Piso = 2, IdTipoHabitacion = 3, Estado = EstadosHabitacion.Disponible, Activo = true },
                new Habitacion { IdHabitacion = 9, Numero = "301", Piso = 3, IdTipoHabitacion = 4, Estado = EstadosHabitacion.Disponible, Activo = true },
                new Habitacion { IdHabitacion = 10, Numero = "302", Piso = 3, IdTipoHabitacion = 4, Estado = EstadosHabitacion.Disponible, Activo = true },
                new Habitacion { IdHabitacion = 11, Numero = "303", Piso = 3, IdTipoHabitacion = 3, Estado = EstadosHabitacion.Disponible, Activo = true }
            );

            modelBuilder.Entity<Huesped>().HasData(
                new Huesped { IdHuesped = 1, TipoIdentificacion = TiposIdentificacion.Cedula, Identificacion = "112340567", Nombre = "Ana Lucía", Apellidos = "Mora Solís", Telefono = "8888-1234", Correo = "ana.mora@correo.com", Nacionalidad = "Costarricense", FechaRegistro = new DateTime(2026, 11, 10), Activo = true },
                new Huesped { IdHuesped = 2, TipoIdentificacion = TiposIdentificacion.Pasaporte, Identificacion = "X1234567", Nombre = "John", Apellidos = "Carter", Telefono = "+1 305 555 0142", Correo = "john.carter@correo.com", Nacionalidad = "Estadounidense", FechaRegistro = new DateTime(2026, 11, 10), Activo = true },
                new Huesped { IdHuesped = 3, TipoIdentificacion = TiposIdentificacion.Dimex, Identificacion = "155812345678", Nombre = "Valentina", Apellidos = "Rojas Pérez", Telefono = "7012-3456", Correo = "valentina.rojas@correo.com", Nacionalidad = "Colombiana", FechaRegistro = new DateTime(2026, 11, 10), Activo = true }
            );
        }
    }
}