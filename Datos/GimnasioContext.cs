using System;
using System.Collections.Generic;
using GimnasioApi.Entidades;
using Microsoft.EntityFrameworkCore;

namespace GimnasioApi.Datos;

public partial class GimnasioContext : DbContext
{
    public GimnasioContext(DbContextOptions<GimnasioContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Asistencia> Asistencias { get; set; }

    public virtual DbSet<Ejercicio> Ejercicios { get; set; }

    public virtual DbSet<Entrenadore> Entrenadores { get; set; }

    public virtual DbSet<Membresia> Membresias { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Rutina> Rutinas { get; set; }

    public virtual DbSet<RutinaEjercicio> RutinaEjercicios { get; set; }

    public virtual DbSet<Socio> Socios { get; set; }

    public virtual DbSet<SocioEntrenador> SocioEntrenadors { get; set; }

    public virtual DbSet<SocioMembresium> SocioMembresia { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<UserRole> UserRoles { get; set; }

    public virtual DbSet<VSocioUltimaMembresium> VSocioUltimaMembresia { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Asistencia>(entity =>
        {
            entity.HasKey(e => e.AsistenciaId).HasName("PK__Asistenc__72710FA520C332FA");

            entity.HasOne(d => d.RegistradaPorUser).WithMany(p => p.Asistencia).HasConstraintName("FK_Asistencias_UsuarioReg");

            entity.HasOne(d => d.Socio).WithMany(p => p.Asistencia).HasConstraintName("FK_Asistencias_Socio");
        });

        modelBuilder.Entity<Ejercicio>(entity =>
        {
            entity.HasKey(e => e.EjercicioId).HasName("PK__Ejercici__81222641EAD06060");

            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Entrenadore>(entity =>
        {
            entity.HasKey(e => e.EntrenadorId).HasName("PK__Entrenad__D0EE8565EFC109AD");

            entity.Property(e => e.FechaIngreso).HasDefaultValueSql("(CONVERT([date],sysdatetime()))");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.User).WithOne(p => p.Entrenadore).HasConstraintName("FK_Entrenadores_User");
        });

        modelBuilder.Entity<Membresia>(entity =>
        {
            entity.HasKey(e => e.MembresiaId).HasName("PK__Membresi__5AE9309721A7E29C");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.EsRenovable).HasDefaultValue(true);
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__Roles__8AFACE1AF0B9B0D8");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<Rutina>(entity =>
        {
            entity.HasKey(e => e.RutinaId).HasName("PK__Rutinas__E76E167ACAC956A2");

            entity.Property(e => e.Activa).HasDefaultValue(true);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.FechaInicio).HasDefaultValueSql("(CONVERT([date],sysdatetime()))");

            entity.HasOne(d => d.Entrenador).WithMany(p => p.Rutinas).HasConstraintName("FK_Rutinas_Entr");

            entity.HasOne(d => d.Socio).WithMany(p => p.Rutinas).HasConstraintName("FK_Rutinas_Socio");
        });

        modelBuilder.Entity<RutinaEjercicio>(entity =>
        {
            entity.HasKey(e => new { e.RutinaId, e.EjercicioId }).HasName("PK__RutinaEj__EF7C341E2E0648F8");

            entity.HasOne(d => d.Ejercicio).WithMany(p => p.RutinaEjercicios).HasConstraintName("FK_RutinaEj_Ejercicio");

            entity.HasOne(d => d.Rutina).WithMany(p => p.RutinaEjercicios).HasConstraintName("FK_RutinaEj_Rutina");
        });

        modelBuilder.Entity<Socio>(entity =>
        {
            entity.HasKey(e => e.SocioId).HasName("PK__Socios__165D08BAC49C0E1E");

            entity.Property(e => e.FechaRegistro).HasDefaultValueSql("(CONVERT([date],sysdatetime()))");
            entity.Property(e => e.Genero).IsFixedLength();
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.User).WithOne(p => p.Socio).HasConstraintName("FK_Socios_User");
        });

        modelBuilder.Entity<SocioEntrenador>(entity =>
        {
            entity.HasKey(e => new { e.SocioId, e.EntrenadorId }).HasName("PK__SocioEnt__5B53E0EC685AD84F");

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.FechaAsignacion).HasDefaultValueSql("(CONVERT([date],sysdatetime()))");

            entity.HasOne(d => d.Entrenador).WithMany(p => p.SocioEntrenadors)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SocioEntrenador_Entr");

            entity.HasOne(d => d.Socio).WithMany(p => p.SocioEntrenadors).HasConstraintName("FK_SocioEntrenador_Socio");
        });

        modelBuilder.Entity<SocioMembresium>(entity =>
        {
            entity.HasKey(e => e.SocioMembresiaId).HasName("PK__SocioMem__F467686AE0D654F4");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");

            entity.HasOne(d => d.Membresia).WithMany(p => p.SocioMembresia)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SocioMembresia_Membresia");

            entity.HasOne(d => d.Socio).WithMany(p => p.SocioMembresia).HasConstraintName("FK_SocioMembresia_Socio");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CC4C5A66C48B");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysdatetime())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.RoleId }).HasName("PK__UserRole__AF2760AD466F259A");

            entity.Property(e => e.AssignedAt).HasDefaultValueSql("(sysdatetime())");

            entity.HasOne(d => d.Role).WithMany(p => p.UserRoles).HasConstraintName("FK_UserRoles_Role");

            entity.HasOne(d => d.User).WithMany(p => p.UserRoles).HasConstraintName("FK_UserRoles_User");
        });

        modelBuilder.Entity<VSocioUltimaMembresium>(entity =>
        {
            entity.ToView("vSocioUltimaMembresia");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
