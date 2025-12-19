-- 1. Crear la Base de Datos (Si no existe)
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'ExcellentiamSIGT')
BEGIN
    CREATE DATABASE ExcellentiamSIGT;
END
GO

USE ExcellentiamSIGT;
GO

-- 2. Tabla Usuarios (Para la relación de la Clave Foránea)
CREATE TABLE Usuarios (
    ID INT PRIMARY KEY IDENTITY(1,1),
    NombreCompleto VARCHAR(100) NOT NULL,
    Email VARCHAR(100) UNIQUE NOT NULL
);

-- Datos de prueba para Usuarios
INSERT INTO Usuarios (NombreCompleto, Email) VALUES ('Alice Johnson', 'alice.j@corp.com');
INSERT INTO Usuarios (NombreCompleto, Email) VALUES ('Bob Martin', 'bob.m@corp.com');
GO

-- 3. Tabla Tareas (La tabla central)
CREATE TABLE Tareas (
    ID INT PRIMARY KEY IDENTITY(1,1),
    UsuarioID INT NOT NULL, -- Clave foránea al usuario asignado
    Titulo VARCHAR(255) NOT NULL,
    Descripcion TEXT,
    FechaCreacion DATETIME NOT NULL DEFAULT GETDATE(),
    FechaVencimiento DATE,
    Estado VARCHAR(50) NOT NULL DEFAULT 'Pendiente', -- Ej: Pendiente, En Progreso, Finalizada
    
    -- Relación uno a muchos (Tareas.UsuarioID -> Usuarios.ID)
    CONSTRAINT FK_Tareas_Usuarios FOREIGN KEY (UsuarioID)
        REFERENCES Usuarios (ID)
        ON DELETE NO ACTION
);
GO

-- 4. Tabla RegistroDeActividad (Para la Auditoría)
CREATE TABLE RegistroDeActividad (
    ID INT PRIMARY KEY IDENTITY(1,1),
    TipoActividad VARCHAR(100) NOT NULL, -- Ej: 'Tarea Creada', 'Tarea Actualizada'
    Detalle VARCHAR(MAX) NOT NULL,
    FechaRegistro DATETIME NOT NULL DEFAULT GETDATE(),
    TareaID INT NOT NULL,
    
    CONSTRAINT FK_Registro_Tareas FOREIGN KEY (TareaID)
        REFERENCES Tareas (ID)
        ON DELETE CASCADE
);
GO


-- 5. Procedimiento Almacenado para CREAR Tarea (CREATE)
CREATE PROCEDURE sp_CrearTarea
    @UsuarioID INT,
    @Titulo VARCHAR(255),
    @Descripcion TEXT,
    @FechaVencimiento DATE
AS
BEGIN
    -- Uso de parámetros previene SQL Injection
    INSERT INTO Tareas (UsuarioID, Titulo, Descripcion, FechaVencimiento)
    VALUES (@UsuarioID, @Titulo, @Descripcion, @FechaVencimiento);
    
    -- Devolvemos el ID de la tarea recién creada
    SELECT SCOPE_IDENTITY() AS NuevoID;
END
GO

-- 6. Procedimiento Almacenado para ACTUALIZAR Tarea (UPDATE)
CREATE PROCEDURE sp_ActualizarTarea
    @ID INT,
    @Titulo VARCHAR(255),
    @Descripcion TEXT,
    @FechaVencimiento DATE,
    @Estado VARCHAR(50)
AS
BEGIN
    -- El WHERE @ID garantiza que solo se modifica la tarea deseada
    UPDATE Tareas
    SET 
        Titulo = @Titulo,
        Descripcion = @Descripcion,
        FechaVencimiento = @FechaVencimiento,
        Estado = @Estado
    WHERE ID = @ID;
END
GO


-- 7. Trigger para Auditoría (AFTER INSERT)
CREATE TRIGGER tr_Auditoria_TareaCreada
ON Tareas
AFTER INSERT
AS
BEGIN
    -- INSERTED es una tabla virtual que contiene las filas recién insertadas.
    INSERT INTO RegistroDeActividad (TipoActividad, Detalle, TareaID)
    SELECT 
        'Tarea Creada', 
        'La tarea "' + i.Titulo + '" fue creada y asignada al UsuarioID: ' + CAST(i.UsuarioID AS VARCHAR), 
        i.ID 
    FROM INSERTED i;
END
GO


-- 8. Vista para Consultas Avanzadas
CREATE VIEW vw_TareasConUsuario
AS
SELECT
    T.ID AS TareaID,
    T.Titulo,
    T.Descripcion,
    T.FechaCreacion,
    T.FechaVencimiento,
    T.Estado,
    U.ID AS UsuarioID,
    U.NombreCompleto AS AsignadoA
FROM Tareas T
INNER JOIN Usuarios U ON T.UsuarioID = U.ID;
GO

