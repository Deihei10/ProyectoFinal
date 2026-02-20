using Effica.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Effica.Api.Data
{
    public class EfficaContext : DbContext
    {
        public EfficaContext(DbContextOptions<EfficaContext> options) : base(options) { }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<GrupoTrabajo> GruposTrabajo { get; set; }
        public DbSet<UsuarioGrupoTrabajo> UsuarioGruposTrabajo { get; set; }
        public DbSet<UsuarioGrupoTrabajo> UsuarioGrupoTrabajo => UsuarioGruposTrabajo;
        public DbSet<Tarea> Tareas { get; set; }
        public DbSet<Comentario> Comentarios { get; set; }
        public DbSet<ActivityLog> ActivityLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.ToTable("usuarios");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("Id");
                entity.Property(e => e.Nombre).HasColumnName("Nombre").HasMaxLength(120);
                entity.Property(e => e.Correo).HasColumnName("Correo").HasMaxLength(180);
                entity.Property(e => e.Contrasena).HasColumnName("Contrasena");
                entity.Property(e => e.Rol).HasColumnName("Rol").HasMaxLength(40);

                entity.Property(e => e.IsActive).HasColumnName("IsActive");
                entity.Property(e => e.MustChangePassword).HasColumnName("MustChangePassword");
                entity.Property(e => e.PasswordChangedAt).HasColumnName("PasswordChangedAt");
                entity.Property(e => e.CreatedAt).HasColumnName("CreatedAt");

                entity.HasIndex(e => e.Correo).IsUnique();
            });

            modelBuilder.Entity<GrupoTrabajo>(entity =>
            {
                entity.ToTable("grupos_trabajo");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("Id");
                entity.Property(e => e.Nombre).HasColumnName("Nombre").HasMaxLength(120);
                entity.Property(e => e.Descripcion).HasColumnName("Descripcion").HasMaxLength(255);
                entity.Property(e => e.UsuarioId).HasColumnName("UsuarioId");
                entity.Property(e => e.IsActive).HasColumnName("IsActive");
                entity.Property(e => e.CreatedAt).HasColumnName("CreatedAt");

                entity.HasIndex(e => e.Nombre);
            });

            modelBuilder.Entity<UsuarioGrupoTrabajo>(entity =>
            {
                entity.ToTable("usuario_grupo_trabajo");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("Id");
                entity.Property(e => e.UsuarioId).HasColumnName("UsuarioId");
                entity.Property(e => e.GrupoTrabajoId).HasColumnName("GrupoTrabajoId");
                entity.Property(e => e.CreatedAt).HasColumnName("CreatedAt");

                entity.HasOne(ug => ug.Usuario)
                      .WithMany(u => u.UsuarioGruposTrabajo)
                      .HasForeignKey(ug => ug.UsuarioId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(ug => ug.GrupoTrabajo)
                      .WithMany(g => g.Usuarios)
                      .HasForeignKey(ug => ug.GrupoTrabajoId)
                      .OnDelete(DeleteBehavior.Cascade);
            });


            modelBuilder.Entity<Tarea>(entity =>
            {
                entity.ToTable("tareas");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("Id");
                entity.Property(e => e.Titulo).HasColumnName("Titulo").HasMaxLength(180);
                entity.Property(e => e.Descripcion).HasColumnName("Descripcion");
                entity.Property(e => e.Prioridad).HasColumnName("Prioridad").HasMaxLength(40);
                entity.Property(e => e.Estado).HasColumnName("Estado").HasMaxLength(40);

                entity.Property(e => e.GrupoTrabajoId).HasColumnName("GrupoTrabajoId");
                entity.Property(e => e.AsignadoA).HasColumnName("AsignadoA");
                entity.Property(e => e.CreadoPor).HasColumnName("CreadoPor");

                entity.Property(e => e.FechaInicio).HasColumnName("FechaInicio");
                entity.Property(e => e.FechaLimite).HasColumnName("FechaLimite");

                entity.Property(e => e.FechaCreacion).HasColumnName("FechaCreacion");
                entity.Property(e => e.FechaActualizacion).HasColumnName("FechaActualizacion");
                entity.Property(e => e.FechaFinalizacion).HasColumnName("FechaFinalizacion");

                entity.Property(e => e.IsDeleted).HasColumnName("IsDeleted");
                entity.Property(e => e.DeletedAt).HasColumnName("DeletedAt");

                entity.HasOne(t => t.GrupoTrabajo)
                      .WithMany(g => g.Tareas)
                      .HasForeignKey(t => t.GrupoTrabajoId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(t => t.UsuarioAsignado)
                      .WithMany(u => u.TareasAsignadas)
                      .HasForeignKey(t => t.AsignadoA)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasOne(t => t.UsuarioCreador)
                      .WithMany(u => u.TareasCreadas)
                      .HasForeignKey(t => t.CreadoPor)
                      .OnDelete(DeleteBehavior.SetNull);

                entity.HasMany(t => t.Comentarios)
                      .WithOne(c => c.Tarea)
                      .HasForeignKey(c => c.IdTarea)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(e => e.Estado);
                entity.HasIndex(e => e.GrupoTrabajoId);
                entity.HasIndex(e => e.AsignadoA);
            });

            modelBuilder.Entity<Comentario>(entity =>
            {
                entity.ToTable("comentarios");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("Id");
                entity.Property(e => e.IdTarea).HasColumnName("IdTarea");
                entity.Property(e => e.Texto).HasColumnName("Texto");
                entity.Property(e => e.AutorId).HasColumnName("AutorId");

                entity.Property(e => e.AutorNombre).HasColumnName("AutorNombre").HasMaxLength(120);

                entity.Property(e => e.AutorRol).HasColumnName("AutorRol").HasMaxLength(40);

                entity.Property(e => e.CreatedAt).HasColumnName("CreatedAt");

                entity.HasIndex(e => e.IdTarea);
            });

            modelBuilder.Entity<ActivityLog>(entity =>
            {
                entity.ToTable("activity_logs");
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("Id");
                entity.Property(e => e.Tipo).HasColumnName("Tipo").HasMaxLength(60);
                entity.Property(e => e.Detalle).HasColumnName("Detalle").HasMaxLength(255);

                entity.Property(e => e.ActorUserId).HasColumnName("ActorUserId");
                entity.Property(e => e.TargetUserId).HasColumnName("TargetUserId");
                entity.Property(e => e.GrupoTrabajoId).HasColumnName("GrupoTrabajoId");
                entity.Property(e => e.TaskId).HasColumnName("TaskId");

                entity.Property(e => e.CreatedAt).HasColumnName("CreatedAt");

                entity.Property(e => e.ActorCorreo).HasColumnName("ActorCorreo").HasMaxLength(180);
                entity.Property(e => e.ActorRol).HasColumnName("ActorRol").HasMaxLength(40);
                entity.Property(e => e.TargetCorreo).HasColumnName("TargetCorreo").HasMaxLength(180);

                entity.Property(e => e.GrupoNombre).HasColumnName("GrupoNombre").HasMaxLength(120);
                entity.Property(e => e.TaskTitulo).HasColumnName("TaskTitulo").HasMaxLength(180);

                entity.Property(e => e.OldEstado).HasColumnName("OldEstado").HasMaxLength(40);
                entity.Property(e => e.NewEstado).HasColumnName("NewEstado").HasMaxLength(40);

                entity.Property(e => e.Resultado).HasColumnName("Resultado").HasMaxLength(40);

                entity.HasIndex(e => e.CreatedAt);
            });
        }
    }
}