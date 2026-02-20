DROP DATABASE IF EXISTS EfficaDB;
CREATE DATABASE EfficaDB CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE EfficaDB;

-- =======================
-- usuarios
-- =======================
DROP TABLE IF EXISTS usuarios;
CREATE TABLE usuarios (
  Id INT NOT NULL AUTO_INCREMENT,
  Nombre VARCHAR(120) NOT NULL,
  Correo VARCHAR(180) NOT NULL,
  Contrasena VARCHAR(255) NOT NULL,
  Rol VARCHAR(40) NOT NULL DEFAULT 'Colaborador',
  Cargo VARCHAR(120) NOT NULL DEFAULT '',
  IsActive TINYINT(1) NOT NULL DEFAULT 1,
  MustChangePassword TINYINT(1) NOT NULL DEFAULT 1,
  PasswordChangedAt DATETIME NULL,
  CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (Id),
  UNIQUE KEY UQ_usuarios_correo (Correo)
) ENGINE=InnoDB;

-- =======================
-- grupos_trabajo
-- =======================
DROP TABLE IF EXISTS grupos_trabajo;
CREATE TABLE grupos_trabajo (
  Id INT NOT NULL AUTO_INCREMENT,
  Nombre VARCHAR(120) NOT NULL,
  Descripcion VARCHAR(255) NULL,

  UsuarioId INT NULL,
  IsActive TINYINT(1) NOT NULL DEFAULT 1,

  CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,

  PRIMARY KEY (Id),
  INDEX IDX_grupos_nombre (Nombre),
  CONSTRAINT FK_Grupo_Usuario
    FOREIGN KEY (UsuarioId) REFERENCES usuarios(Id)
    ON DELETE SET NULL
) ENGINE=InnoDB;

-- =======================
-- usuario_grupo_trabajo
-- =======================
DROP TABLE IF EXISTS usuario_grupo_trabajo;
CREATE TABLE usuario_grupo_trabajo (
  Id INT NOT NULL AUTO_INCREMENT,
  UsuarioId INT NOT NULL,
  GrupoTrabajoId INT NOT NULL,
  CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (Id),
  UNIQUE KEY UQ_UGT_UserGroup (UsuarioId, GrupoTrabajoId),
  INDEX IDX_UGT_User (UsuarioId),
  INDEX IDX_UGT_Group (GrupoTrabajoId),
  CONSTRAINT FK_UGT_Usuario
    FOREIGN KEY (UsuarioId) REFERENCES usuarios(Id)
    ON DELETE CASCADE,
  CONSTRAINT FK_UGT_Grupo
    FOREIGN KEY (GrupoTrabajoId) REFERENCES grupos_trabajo(Id)
    ON DELETE CASCADE
) ENGINE=InnoDB;

-- =======================
-- tareas
-- =======================
DROP TABLE IF EXISTS tareas;
CREATE TABLE tareas (
  Id INT NOT NULL AUTO_INCREMENT,
  Titulo VARCHAR(180) NOT NULL,
  Descripcion TEXT NULL,
  Prioridad VARCHAR(30) NOT NULL DEFAULT 'Media',
  Estado VARCHAR(40) NOT NULL DEFAULT 'Asignado',

  GrupoTrabajoId INT NOT NULL,
  AsignadoA INT NULL,
  CreadoPor INT NULL,

  FechaInicio DATETIME NULL,
  FechaLimite DATETIME NULL,

  FechaCreacion DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  FechaActualizacion DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  FechaFinalizacion DATETIME NULL,

  IsDeleted TINYINT(1) NOT NULL DEFAULT 0,
  DeletedAt DATETIME NULL,

  PRIMARY KEY (Id),
  INDEX IDX_Tareas_Estado (Estado),
  INDEX IDX_Tareas_Grupo (GrupoTrabajoId),
  INDEX IDX_Tareas_AsignadoA (AsignadoA),
  INDEX IDX_Tareas_CreadoPor (CreadoPor),

  CONSTRAINT FK_Tareas_Grupo
    FOREIGN KEY (GrupoTrabajoId) REFERENCES grupos_trabajo(Id)
    ON DELETE CASCADE,
  CONSTRAINT FK_Tareas_Asignado
    FOREIGN KEY (AsignadoA) REFERENCES usuarios(Id)
    ON DELETE SET NULL,
  CONSTRAINT FK_Tareas_CreadoPor
    FOREIGN KEY (CreadoPor) REFERENCES usuarios(Id)
    ON DELETE SET NULL
) ENGINE=InnoDB;

-- =======================
-- comentarios
-- =======================
DROP TABLE IF EXISTS comentarios;
CREATE TABLE comentarios (
  Id INT NOT NULL AUTO_INCREMENT,
  IdTarea INT NOT NULL,
  Texto TEXT NOT NULL,

  AutorId INT NOT NULL,
  AutorNombre VARCHAR(120) NOT NULL,
  AutorRol VARCHAR(40) NOT NULL,

  CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,

  PRIMARY KEY (Id),
  INDEX IDX_Comentarios_Tarea (IdTarea),
  CONSTRAINT FK_Comentarios_Tarea
    FOREIGN KEY (IdTarea) REFERENCES tareas(Id)
    ON DELETE CASCADE,
  CONSTRAINT FK_Comentarios_Autor
    FOREIGN KEY (AutorId) REFERENCES usuarios(Id)
    ON DELETE CASCADE
) ENGINE=InnoDB;

-- =======================
-- activity_logs
-- =======================
DROP TABLE IF EXISTS activity_logs;
CREATE TABLE activity_logs (
  Id INT NOT NULL AUTO_INCREMENT,

  Tipo VARCHAR(60) NOT NULL,
  Detalle VARCHAR(255) NOT NULL,

  ActorUserId INT NULL,
  TargetUserId INT NULL,
  GrupoTrabajoId INT NULL,
  TaskId INT NULL,

  CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,

  ActorCorreo VARCHAR(180) NULL,
  ActorRol VARCHAR(40) NULL,
  TargetCorreo VARCHAR(180) NULL,

  GrupoNombre VARCHAR(120) NULL,
  TaskTitulo VARCHAR(180) NULL,

  OldEstado VARCHAR(40) NULL,
  NewEstado VARCHAR(40) NULL,

  Resultado VARCHAR(40) NOT NULL DEFAULT 'OK',

  PRIMARY KEY (Id),
  INDEX IDX_Act_CreatedAt (CreatedAt)
) ENGINE=InnoDB;

-- =======================
-- Admin inicial
-- Correo: admin@effica.local
-- Pass: Admin123*
-- =======================
INSERT INTO usuarios (Nombre, Correo, Contrasena, Rol, Cargo, IsActive, MustChangePassword)
VALUES (
  'Administrador',
  'admin@effica.local',
  '$2a$11$K1yV7xwYlFv7m4O3p8R6rO1kYIYbCw9dQWq3cU7dYl4r0nYgE9X2C',
  'Administrador',
  'Administrador',
  1,
  0
);