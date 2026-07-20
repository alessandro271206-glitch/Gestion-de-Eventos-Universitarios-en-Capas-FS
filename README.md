# 🎓 Gestión de Eventos Universitarios (Arquitectura en Capas)

Sistema de escritorio para la administración integral de eventos académicos universitarios (charlas, talleres, conferencias), desarrollado en C# con arquitectura en 3 capas y base de datos SQL Server.

## 🚀 Tecnologías
- **C#** (Windows Forms)
- **SQL Server** (script de base de datos incluido: `GestionDeEventosUniversitarios.sql`)
- **Entity Framework 6.5.2**
- Arquitectura en capas: `CapaDatos`, `CapaNegocios`, `CapaPresentacion`

## 📌 Funcionalidades principales

**Autenticación por rol**
- Inicio de sesión diferenciado para **Alumno** y **Coordinador**, cada uno con su propio menú de opciones.

**Módulo Coordinador**
- Gestión de Usuarios (registro, edición, listado)
- Gestión de Eventos (categorías, ponentes)
- Gestión de Ambientes (sedes, aforo)
- Gestión de Instancias de Evento (fecha, hora, ambiente asignado)
- Módulo de **Reportes con gráficos estadísticos** (Chart), incluyendo:
  - Afinidad académica por categoría
  - Aforo máximo vs. inscripciones reales por categoría
  - Tasa de deserción por día y bloque horario
  - Promedio de calificaciones por categoría

**Módulo Alumno**
- Inscripción a eventos disponibles
- Consulta de "Mis eventos" inscritos
- Confirmación de asistencia
- Registro de opinión/feedback sobre eventos a los que asistió

## 🏗️ Arquitectura
El proyecto sigue el patrón de 3 capas:
- **CapaDatos**: acceso a la base de datos (Entity Framework / ADO.NET)
- **CapaNegocios**: lógica de negocio y validaciones
- **CapaPresentacion**: interfaz de usuario (Windows Forms)

## ⚙️ Cómo ejecutarlo
1. Ejecutar el script `GestionDeEventosUniversitarios.sql` en SQL Server Management Studio para crear la base de datos.
2. Abrir `Prototipo.sln` en Visual Studio.
3. Ajustar la cadena de conexión en `CapaDatos` apuntando a tu instancia de SQL Server.
4. Compilar y ejecutar.

## 👨‍💻 Autor
Alessandro Raúl León Ninahuanca — Estudiante de Ingeniería de Sistemas de Información, UPC
