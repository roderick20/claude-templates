CREATE TABLE [dbo].[Curso](
    [Id] [int] IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [UniqueId] [uniqueidentifier] NOT NULL DEFAULT (NEWID()),
    [Titulo] [nvarchar](max) NULL,
    [Resumen] [nvarchar](max) NULL,
    [Contenido] [nvarchar](max) NULL,
    [Imagen] [nvarchar](max) NULL,
    [Visible] [bit] NULL,
    [Fecha] [datetime] NULL,
    [Created] [datetime] NOT NULL DEFAULT (GETDATE()),
    [Author] [int] NOT NULL,
    [Modified] [datetime] NULL,
    [Editor] [int] NULL);
