USE [master]
GO
/****** Objeto: Database [GestionEventosAcademicos] Fecha de script: 3/07/2026 21:06:57 ******/
CREATE DATABASE [GestionEventosAcademicos]
GO
IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
begin
EXEC [GestionEventosAcademicos].[dbo].[sp_fulltext_database] @action = 'enable'
end
GO
ALTER DATABASE [GestionEventosAcademicos] SET ANSI_NULL_DEFAULT OFF 
GO
ALTER DATABASE [GestionEventosAcademicos] SET ANSI_NULLS OFF 
GO
ALTER DATABASE [GestionEventosAcademicos] SET ANSI_PADDING OFF 
GO
ALTER DATABASE [GestionEventosAcademicos] SET ANSI_WARNINGS OFF 
GO
ALTER DATABASE [GestionEventosAcademicos] SET ARITHABORT OFF 
GO
ALTER DATABASE [GestionEventosAcademicos] SET AUTO_CLOSE ON 
GO
ALTER DATABASE [GestionEventosAcademicos] SET AUTO_SHRINK OFF 
GO
ALTER DATABASE [GestionEventosAcademicos] SET AUTO_UPDATE_STATISTICS ON 
GO
ALTER DATABASE [GestionEventosAcademicos] SET CURSOR_CLOSE_ON_COMMIT OFF 
GO
ALTER DATABASE [GestionEventosAcademicos] SET CURSOR_DEFAULT  GLOBAL 
GO
ALTER DATABASE [GestionEventosAcademicos] SET CONCAT_NULL_YIELDS_NULL OFF 
GO
ALTER DATABASE [GestionEventosAcademicos] SET NUMERIC_ROUNDABORT OFF 
GO
ALTER DATABASE [GestionEventosAcademicos] SET QUOTED_IDENTIFIER OFF 
GO
ALTER DATABASE [GestionEventosAcademicos] SET RECURSIVE_TRIGGERS OFF 
GO
ALTER DATABASE [GestionEventosAcademicos] SET  ENABLE_BROKER 
GO
ALTER DATABASE [GestionEventosAcademicos] SET AUTO_UPDATE_STATISTICS_ASYNC OFF 
GO
ALTER DATABASE [GestionEventosAcademicos] SET DATE_CORRELATION_OPTIMIZATION OFF 
GO
ALTER DATABASE [GestionEventosAcademicos] SET TRUSTWORTHY OFF 
GO
ALTER DATABASE [GestionEventosAcademicos] SET ALLOW_SNAPSHOT_ISOLATION OFF 
GO
ALTER DATABASE [GestionEventosAcademicos] SET PARAMETERIZATION SIMPLE 
GO
ALTER DATABASE [GestionEventosAcademicos] SET READ_COMMITTED_SNAPSHOT OFF 
GO
ALTER DATABASE [GestionEventosAcademicos] SET HONOR_BROKER_PRIORITY OFF 
GO
ALTER DATABASE [GestionEventosAcademicos] SET RECOVERY SIMPLE 
GO
ALTER DATABASE [GestionEventosAcademicos] SET  MULTI_USER 
GO
ALTER DATABASE [GestionEventosAcademicos] SET PAGE_VERIFY CHECKSUM  
GO
ALTER DATABASE [GestionEventosAcademicos] SET DB_CHAINING OFF 
GO
ALTER DATABASE [GestionEventosAcademicos] SET FILESTREAM( NON_TRANSACTED_ACCESS = OFF ) 
GO
ALTER DATABASE [GestionEventosAcademicos] SET TARGET_RECOVERY_TIME = 60 SECONDS 
GO
ALTER DATABASE [GestionEventosAcademicos] SET DELAYED_DURABILITY = DISABLED 
GO
ALTER DATABASE [GestionEventosAcademicos] SET ACCELERATED_DATABASE_RECOVERY = OFF  
GO
ALTER DATABASE [GestionEventosAcademicos] SET QUERY_STORE = ON
GO
ALTER DATABASE [GestionEventosAcademicos] SET QUERY_STORE (OPERATION_MODE = READ_WRITE, CLEANUP_POLICY = (STALE_QUERY_THRESHOLD_DAYS = 30), DATA_FLUSH_INTERVAL_SECONDS = 900, INTERVAL_LENGTH_MINUTES = 60, MAX_STORAGE_SIZE_MB = 1000, QUERY_CAPTURE_MODE = AUTO, SIZE_BASED_CLEANUP_MODE = AUTO, MAX_PLANS_PER_QUERY = 200, WAIT_STATS_CAPTURE_MODE = ON)
GO
USE [GestionEventosAcademicos]
GO
/****** Objeto: Table [dbo].[Ambiente] Fecha de script: 3/07/2026 21:06:57 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Ambiente](
	[ambienteID] [int] IDENTITY(1,1) NOT NULL,
	[nombreAmbiente] [nvarchar](100) NOT NULL,
	[capacidadMaxima] [int] NOT NULL,
	[sedeID] [int] NOT NULL,
	[Eliminado] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[ambienteID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[Asistencia] Fecha de script: 3/07/2026 21:06:57 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Asistencia](
	[asistenciaID] [int] IDENTITY(1,1) NOT NULL,
	[fechaHoraCheckIn] [datetime2](7) NOT NULL,
	[validacionPresencial] [bit] NOT NULL,
	[inscripcionID] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[asistenciaID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_Asistencia_Inscripcion] UNIQUE NONCLUSTERED 
(
	[inscripcionID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[Carrera] Fecha de script: 3/07/2026 21:06:57 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Carrera](
	[carreraID] [int] IDENTITY(1,1) NOT NULL,
	[nombreCarrera] [nvarchar](150) NOT NULL,
	[facultad] [nvarchar](150) NOT NULL,
	[Eliminado] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[carreraID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[Categoria] Fecha de script: 3/07/2026 21:06:57 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Categoria](
	[categoriaID] [int] IDENTITY(1,1) NOT NULL,
	[nombreCategoria] [nvarchar](100) NOT NULL,
	[Eliminado] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[categoriaID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[Evaluacion] Fecha de script: 3/07/2026 21:06:57 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Evaluacion](
	[evaluacionID] [int] IDENTITY(1,1) NOT NULL,
	[calificacionEstrella] [int] NOT NULL,
	[comentarioFeedback] [nvarchar](max) NULL,
	[fechaEmision] [datetime2](7) NOT NULL,
	[asistenciaID] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[evaluacionID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_Evaluacion_Asistencia] UNIQUE NONCLUSTERED 
(
	[asistenciaID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[Evento] Fecha de script: 3/07/2026 21:06:57 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Evento](
	[eventoID] [int] IDENTITY(1,1) NOT NULL,
	[tituloPrincipal] [nvarchar](200) NOT NULL,
	[descripcionEvento] [nvarchar](max) NULL,
	[categoriaID] [int] NOT NULL,
	[ponenteID] [int] NOT NULL,
	[Eliminado] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[eventoID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[Inscripcion] Fecha de script: 3/07/2026 21:06:57 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Inscripcion](
	[inscripcionID] [int] IDENTITY(1,1) NOT NULL,
	[fechaRegistro] [datetime2](7) NOT NULL,
	[estadoInscripcion] [varchar](20) NOT NULL,
	[usuarioID] [int] NOT NULL,
	[instanciaID] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[inscripcionID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_Inscripcion_UsuarioInstancia] UNIQUE NONCLUSTERED 
(
	[usuarioID] ASC,
	[instanciaID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[InstanciaEvento] Fecha de script: 3/07/2026 21:06:57 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[InstanciaEvento](
	[instanciaID] [int] IDENTITY(1,1) NOT NULL,
	[fechaHoraInicio] [datetime2](7) NOT NULL,
	[fechaHoraFin] [datetime2](7) NOT NULL,
	[cuposTotal] [int] NOT NULL,
	[cuposOcupados] [int] NOT NULL,
	[estadoPublicacion] [varchar](20) NOT NULL,
	[semestreAcademico] [varchar](10) NOT NULL,
	[eventoID] [int] NOT NULL,
	[ambienteID] [int] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[instanciaID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[Ponente] Fecha de script: 3/07/2026 21:06:57 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Ponente](
	[ponenteID] [int] IDENTITY(1,1) NOT NULL,
	[nombre] [nvarchar](100) NOT NULL,
	[apellido] [nvarchar](100) NOT NULL,
	[correoContacto] [nvarchar](150) NOT NULL,
	[especialidadTematica] [nvarchar](150) NULL,
	[Eliminado] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[ponenteID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[Sede] Fecha de script: 3/07/2026 21:06:57 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Sede](
	[sedeID] [int] IDENTITY(1,1) NOT NULL,
	[nombreSede] [nvarchar](100) NOT NULL,
	[direccionFisica] [nvarchar](250) NOT NULL,
	[Eliminado] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[sedeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO

SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Usuario](
	[usuarioID] [int] IDENTITY(1,1) NOT NULL,
	[codigoAsignado] [nvarchar](20) NOT NULL,
	[nombre] [nvarchar](100) NOT NULL,
	[apellido] [nvarchar](100) NOT NULL,
	[correoInstitucional] [nvarchar](150) NOT NULL,
	[contrasenia] [nvarchar](256) NOT NULL,
	[rolAcceso] [varchar](20) NOT NULL,
	[sedeID] [int] NOT NULL,
	[carreraID] [int] NULL,
	[Eliminado] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[usuarioID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_Usuario_Codigo] UNIQUE NONCLUSTERED 
(
	[codigoAsignado] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_Usuario_Correo] UNIQUE NONCLUSTERED 
(
	[correoInstitucional] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Index [IX_Ambiente_Sede] Fecha de script: 3/07/2026 21:06:57 ******/
CREATE NONCLUSTERED INDEX [IX_Ambiente_Sede] ON [dbo].[Ambiente]
(
	[sedeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Objeto: Index [IX_Evento_Categoria] Fecha de script: 3/07/2026 21:06:57 ******/
CREATE NONCLUSTERED INDEX [IX_Evento_Categoria] ON [dbo].[Evento]
(
	[categoriaID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Objeto: Index [IX_Inscripcion_Instancia] Fecha de script: 3/07/2026 21:06:57 ******/
CREATE NONCLUSTERED INDEX [IX_Inscripcion_Instancia] ON [dbo].[Inscripcion]
(
	[instanciaID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Objeto: Index [IX_Inscripcion_Usuario] Fecha de script: 3/07/2026 21:06:57 ******/
CREATE NONCLUSTERED INDEX [IX_Inscripcion_Usuario] ON [dbo].[Inscripcion]
(
	[usuarioID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Objeto: Index [IX_InstanciaEvento_Ambiente] Fecha de script: 3/07/2026 21:06:57 ******/
CREATE NONCLUSTERED INDEX [IX_InstanciaEvento_Ambiente] ON [dbo].[InstanciaEvento]
(
	[ambienteID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Objeto: Index [IX_InstanciaEvento_Evento] Fecha de script: 3/07/2026 21:06:57 ******/
CREATE NONCLUSTERED INDEX [IX_InstanciaEvento_Evento] ON [dbo].[InstanciaEvento]
(
	[eventoID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Objeto: Index [IX_Usuario_Carrera] Fecha de script: 3/07/2026 21:06:57 ******/
CREATE NONCLUSTERED INDEX [IX_Usuario_Carrera] ON [dbo].[Usuario]
(
	[carreraID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Objeto: Index [IX_Usuario_Sede] Fecha de script: 3/07/2026 21:06:57 ******/
CREATE NONCLUSTERED INDEX [IX_Usuario_Sede] ON [dbo].[Usuario]
(
	[sedeID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Ambiente] ADD  DEFAULT ((0)) FOR [Eliminado]
GO
ALTER TABLE [dbo].[Asistencia] ADD  DEFAULT (getdate()) FOR [fechaHoraCheckIn]
GO
ALTER TABLE [dbo].[Asistencia] ADD  DEFAULT ((0)) FOR [validacionPresencial]
GO
ALTER TABLE [dbo].[Carrera] ADD  DEFAULT ((0)) FOR [Eliminado]
GO
ALTER TABLE [dbo].[Categoria] ADD  DEFAULT ((0)) FOR [Eliminado]
GO
ALTER TABLE [dbo].[Evaluacion] ADD  DEFAULT (getdate()) FOR [fechaEmision]
GO
ALTER TABLE [dbo].[Evento] ADD  DEFAULT ((0)) FOR [Eliminado]
GO
ALTER TABLE [dbo].[Inscripcion] ADD  DEFAULT (getdate()) FOR [fechaRegistro]
GO
ALTER TABLE [dbo].[Inscripcion] ADD  DEFAULT ('Confirmada') FOR [estadoInscripcion]
GO
ALTER TABLE [dbo].[InstanciaEvento] ADD  DEFAULT ((0)) FOR [cuposOcupados]
GO
ALTER TABLE [dbo].[InstanciaEvento] ADD  DEFAULT ('Borrador') FOR [estadoPublicacion]
GO
ALTER TABLE [dbo].[Ponente] ADD  DEFAULT ((0)) FOR [Eliminado]
GO
ALTER TABLE [dbo].[Sede] ADD  DEFAULT ((0)) FOR [Eliminado]
GO
ALTER TABLE [dbo].[Usuario] ADD  DEFAULT ((0)) FOR [Eliminado]
GO
ALTER TABLE [dbo].[Ambiente]  WITH CHECK ADD  CONSTRAINT [FK_Ambiente_Sede] FOREIGN KEY([sedeID])
REFERENCES [dbo].[Sede] ([sedeID])
GO
ALTER TABLE [dbo].[Ambiente] CHECK CONSTRAINT [FK_Ambiente_Sede]
GO
ALTER TABLE [dbo].[Asistencia]  WITH CHECK ADD  CONSTRAINT [FK_Asistencia_Inscripcion] FOREIGN KEY([inscripcionID])
REFERENCES [dbo].[Inscripcion] ([inscripcionID])
GO
ALTER TABLE [dbo].[Asistencia] CHECK CONSTRAINT [FK_Asistencia_Inscripcion]
GO
ALTER TABLE [dbo].[Evaluacion]  WITH CHECK ADD  CONSTRAINT [FK_Evaluacion_Asistencia] FOREIGN KEY([asistenciaID])
REFERENCES [dbo].[Asistencia] ([asistenciaID])
GO
ALTER TABLE [dbo].[Evaluacion] CHECK CONSTRAINT [FK_Evaluacion_Asistencia]
GO
ALTER TABLE [dbo].[Evento]  WITH CHECK ADD  CONSTRAINT [FK_Evento_Categoria] FOREIGN KEY([categoriaID])
REFERENCES [dbo].[Categoria] ([categoriaID])
GO
ALTER TABLE [dbo].[Evento] CHECK CONSTRAINT [FK_Evento_Categoria]
GO
ALTER TABLE [dbo].[Evento]  WITH CHECK ADD  CONSTRAINT [FK_Evento_Ponente] FOREIGN KEY([ponenteID])
REFERENCES [dbo].[Ponente] ([ponenteID])
GO
ALTER TABLE [dbo].[Evento] CHECK CONSTRAINT [FK_Evento_Ponente]
GO
ALTER TABLE [dbo].[Inscripcion]  WITH CHECK ADD  CONSTRAINT [FK_Inscripcion_Instancia] FOREIGN KEY([instanciaID])
REFERENCES [dbo].[InstanciaEvento] ([instanciaID])
GO
ALTER TABLE [dbo].[Inscripcion] CHECK CONSTRAINT [FK_Inscripcion_Instancia]
GO
ALTER TABLE [dbo].[Inscripcion]  WITH CHECK ADD  CONSTRAINT [FK_Inscripcion_Usuario] FOREIGN KEY([usuarioID])
REFERENCES [dbo].[Usuario] ([usuarioID])
GO
ALTER TABLE [dbo].[Inscripcion] CHECK CONSTRAINT [FK_Inscripcion_Usuario]
GO
ALTER TABLE [dbo].[InstanciaEvento]  WITH CHECK ADD  CONSTRAINT [FK_Instancia_Ambiente] FOREIGN KEY([ambienteID])
REFERENCES [dbo].[Ambiente] ([ambienteID])
GO
ALTER TABLE [dbo].[InstanciaEvento] CHECK CONSTRAINT [FK_Instancia_Ambiente]
GO
ALTER TABLE [dbo].[InstanciaEvento]  WITH CHECK ADD  CONSTRAINT [FK_Instancia_Evento] FOREIGN KEY([eventoID])
REFERENCES [dbo].[Evento] ([eventoID])
GO
ALTER TABLE [dbo].[InstanciaEvento] CHECK CONSTRAINT [FK_Instancia_Evento]
GO
ALTER TABLE [dbo].[Usuario]  WITH CHECK ADD  CONSTRAINT [FK_Usuario_Carrera] FOREIGN KEY([carreraID])
REFERENCES [dbo].[Carrera] ([carreraID])
GO
ALTER TABLE [dbo].[Usuario] CHECK CONSTRAINT [FK_Usuario_Carrera]
GO
ALTER TABLE [dbo].[Usuario]  WITH CHECK ADD  CONSTRAINT [FK_Usuario_Sede] FOREIGN KEY([sedeID])
REFERENCES [dbo].[Sede] ([sedeID])
GO
ALTER TABLE [dbo].[Usuario] CHECK CONSTRAINT [FK_Usuario_Sede]
GO
ALTER TABLE [dbo].[Ambiente]  WITH CHECK ADD  CONSTRAINT [CK_Ambiente_Capacidad] CHECK  (([capacidadMaxima]>(0)))
GO
ALTER TABLE [dbo].[Ambiente] CHECK CONSTRAINT [CK_Ambiente_Capacidad]
GO
ALTER TABLE [dbo].[Evaluacion]  WITH CHECK ADD  CONSTRAINT [CK_Evaluacion_Calificacion] CHECK  (([calificacionEstrella]>=(1) AND [calificacionEstrella]<=(5)))
GO
ALTER TABLE [dbo].[Evaluacion] CHECK CONSTRAINT [CK_Evaluacion_Calificacion]
GO
ALTER TABLE [dbo].[Inscripcion]  WITH CHECK ADD  CONSTRAINT [CK_Inscripcion_Estado] CHECK  (([estadoInscripcion]='Cancelada' OR [estadoInscripcion]='Confirmada'))
GO
ALTER TABLE [dbo].[Inscripcion] CHECK CONSTRAINT [CK_Inscripcion_Estado]
GO
ALTER TABLE [dbo].[InstanciaEvento]  WITH CHECK ADD  CONSTRAINT [CK_Instancia_Cupos] CHECK  (([cuposTotal]>(0) AND [cuposOcupados]>=(0) AND [cuposOcupados]<=[cuposTotal]))
GO
ALTER TABLE [dbo].[InstanciaEvento] CHECK CONSTRAINT [CK_Instancia_Cupos]
GO
ALTER TABLE [dbo].[InstanciaEvento]  WITH CHECK ADD  CONSTRAINT [CK_Instancia_Estado] CHECK  (([estadoPublicacion]='Cancelado' OR [estadoPublicacion]='Publicado' OR [estadoPublicacion]='Borrador'))
GO
ALTER TABLE [dbo].[InstanciaEvento] CHECK CONSTRAINT [CK_Instancia_Estado]
GO
ALTER TABLE [dbo].[InstanciaEvento]  WITH CHECK ADD  CONSTRAINT [CK_Instancia_Fechas] CHECK  (([fechaHoraFin]>[fechaHoraInicio]))
GO
ALTER TABLE [dbo].[InstanciaEvento] CHECK CONSTRAINT [CK_Instancia_Fechas]
GO
ALTER TABLE [dbo].[Usuario]  WITH CHECK ADD  CONSTRAINT [CK_Usuario_Rol] CHECK  (([rolAcceso]='Participante' OR [rolAcceso]='Coordinador' OR [rolAcceso]='Administrador'))
GO
ALTER TABLE [dbo].[Usuario] CHECK CONSTRAINT [CK_Usuario_Rol]
GO
USE [master]
GO
ALTER DATABASE [GestionEventosAcademicos] SET  READ_WRITE 
GO

