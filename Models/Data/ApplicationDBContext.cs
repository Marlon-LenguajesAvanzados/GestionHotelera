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
        }
    }
}