<div align="center">

# 🎓 EduManager
### Sistema de Gestión Estudiantil — CRUD Profesional

![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-512BD4?style=for-the-badge&logo=dotnet)
![C#](https://img.shields.io/badge/C%23-Windows%20Forms-239120?style=for-the-badge&logo=csharp)
![MySQL](https://img.shields.io/badge/MySQL-8.x-4479A1?style=for-the-badge&logo=mysql&logoColor=white)
![Visual Studio](https://img.shields.io/badge/Visual%20Studio-2022%2F2026-5C2D91?style=for-the-badge&logo=visualstudio)
![License](https://img.shields.io/badge/Licencia-MIT-green?style=for-the-badge)

> Aplicación de escritorio para gestionar estudiantes universitarios con operaciones CRUD completas, interfaz moderna y conexión a MySQL con fallback automático a memoria.

</div>

---

## 📸 Vista previa

```
┌─────────────────────────────────────────────────────────────────┐
│  🎓 EduManager        Gestión de Estudiantes      + Nuevo       │
│─────────────────────────────────────────────────────────────────│
│  🏠 Inicio     │  👥 Total   ✅ Activos   🎓 Egresados  ⭐ GPA │
│  👨‍🎓 Estudiantes│   25        18           5           8.9      │
│  📊 Reportes   │─────────────────────────────────────────────── │
│  ⚙️ Config     │  # │ Nombre       │ Carrera    │ GPA │ Estado  │
│                │  1 │ Ana García   │ Ing. Sis.  │ 9.2 │ ●Activo │
│                │  2 │ Carlos M.    │ Admin.     │ 8.5 │ ●Activo │
│                │  3 │ Miguel H.    │ Derecho    │ 7.8 │ ★Egres. │
│────────────────────────────────────────────────────────────────│
│  ⬤ 25 estudiantes │ 🟢 MySQL · edumanager │  Lun 23 Jun 10:45  │
└─────────────────────────────────────────────────────────────────┘
```

---

## 🚀 Características

| Funcionalidad | Descripción |
|---|---|
| ✅ **CRUD Completo** | Crear, leer, actualizar y eliminar estudiantes |
| 🔍 **Búsqueda en tiempo real** | Filtra por nombre, carrera, correo o estado mientras escribes |
| 📊 **Dashboard de estadísticas** | 4 tarjetas: Total, Activos, Egresados, Promedio GPA |
| 🎨 **UI/UX Profesional** | Sidebar, botones redondeados custom, colores semánticos |
| 🟢 **Conexión MySQL** | Conector oficial `MySql.Data 8.4.0` con reconexión en caliente |
| 🟡 **Fallback a memoria** | Si MySQL no está disponible, la app sigue funcionando |
| 🔔 **Toast Notifications** | Confirmaciones animadas en cada operación |
| 🗄️ **Script SQL completo** | Tabla, vista, 2 stored procedures y 25 registros de prueba |

---

## 🏗️ Arquitectura

```
windows form CRUD/
│
├── 📁 Models/
│   └── Student.cs                  ← Entidad de negocio
│
├── 📁 Data/
│   ├── DbConfig.cs                 ← Cadena de conexión (desde App.config)
│   ├── StudentRepository.cs        ← Repositorio en memoria (fallback)
│   └── MySqlStudentRepository.cs   ← Repositorio MySQL real (ADO.NET)
│
├── 📁 Forms/
│   └── StudentDetailForm.cs        ← Formulario modal Crear / Editar
│
├── 📁 UI/
│   ├── UITheme.cs                  ← Paleta de colores y fuentes
│   ├── RoundedButton.cs            ← Botón personalizado (GDI+)
│   └── StatCard.cs                 ← Tarjeta de estadísticas (GDI+)
│
├── 📁 Database/
│   └── database.sql                ← Script completo MySQL
│
├── Form1.cs                        ← Ventana principal
├── App.config                      ← Credenciales (NO subir a Git)
├── App.config.example              ← Plantilla de configuración ✅
└── windows form CRUD.csproj
```

### Capas del sistema

```
┌──────────────────────────────────┐
│   PRESENTACIÓN (Windows Forms)   │  Form1.cs · StudentDetailForm.cs
│   Controles Custom (GDI+)        │  RoundedButton · StatCard · UITheme
├──────────────────────────────────┤
│   ACCESO A DATOS (ADO.NET)       │  MySqlStudentRepository
│   Fallback en memoria            │  StudentRepository
│   Configuración                  │  DbConfig ← App.config
├──────────────────────────────────┤
│   MODELO DE NEGOCIO              │  Student.cs
├──────────────────────────────────┤
│   BASE DE DATOS                  │  MySQL 8.x · tabla students
│   Vista · Stored Procedures      │  v_career_summary · sp_*
└──────────────────────────────────┘
```

---

## 🛠️ Requisitos previos

- [Visual Studio 2022/2026](https://visualstudio.microsoft.com/) con carga de trabajo **Desarrollo de escritorio .NET**
- [.NET Framework 4.7.2](https://dotnet.microsoft.com/en-us/download/dotnet-framework/net472)
- [MySQL Server 8.x](https://dev.mysql.com/downloads/mysql/)
- [MySQL Workbench](https://dev.mysql.com/downloads/workbench/) *(opcional)*

---

## ⚙️ Instalación y configuración

### 1. Clonar el repositorio

```bash
git clone https://github.com/TU_USUARIO/edumanager.git
cd edumanager
```

### 2. Crear la base de datos

Abre MySQL Workbench o tu terminal MySQL y ejecuta:

```bash
mysql -u root -p < "windows form CRUD/Database/database.sql"
```

Esto crea automáticamente:
- 📦 Base de datos `edumanager`
- 📋 Tabla `students` con todos sus índices
- 👁️ Vista `v_career_summary`
- ⚙️ Stored procedures `sp_search_students` y `sp_get_stats`
- 🧪 **25 estudiantes ficticios** de prueba

### 3. Configurar credenciales

Copia el archivo de ejemplo y edita tus datos:

```bash
copy "windows form CRUD\App.config.example" "windows form CRUD\App.config"
```

Edita `App.config`:

```xml
<appSettings>
    <add key="db_server"   value="localhost" />
    <add key="db_port"     value="3306" />
    <add key="db_name"     value="edumanager" />
    <add key="db_user"     value="root" />
    <add key="db_password" value="TU_PASSWORD" />
</appSettings>
```

### 4. Restaurar paquetes NuGet

Abre la solución en Visual Studio y los paquetes se restaurarán automáticamente.
O desde la terminal:

```bash
nuget restore "windows form CRUD.sln"
```

### 5. Compilar y ejecutar

Presiona **F5** en Visual Studio o:

```bash
msbuild "windows form CRUD.sln" /p:Configuration=Release
```

---

## 🗄️ Esquema de la base de datos

```sql
CREATE TABLE students (
    id          INT           NOT NULL AUTO_INCREMENT,
    first_name  VARCHAR(60)   NOT NULL,
    last_name   VARCHAR(60)   NOT NULL,
    email       VARCHAR(120)  NOT NULL UNIQUE,
    phone       VARCHAR(20)   NULL,
    birth_date  DATE          NOT NULL,
    career      VARCHAR(100)  NOT NULL,
    semester    TINYINT       NOT NULL DEFAULT 1,
    gpa         DECIMAL(4,2)  NOT NULL DEFAULT 0.00,
    status      ENUM('Activo','Inactivo','Egresado','Suspendido') NOT NULL DEFAULT 'Activo',
    created_at  DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at  DATETIME      NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    PRIMARY KEY (id)
);
```

---

## 🧩 Patrones de diseño utilizados

| Patrón | Dónde | Beneficio |
|---|---|---|
| **Singleton** | `MySqlStudentRepository`, `StudentRepository` | Una sola instancia del repositorio |
| **Repository** | `MySqlStudentRepository`, `StudentRepository` | Desacopla UI del acceso a datos |
| **Fallback / Resiliencia** | `Form1.cs → TryConnectMySQL()` | App nunca crashea sin MySQL |
| **Factory Method** | `DbConfig.ConnectionString` | Centraliza la cadena de conexión |

---

## 📦 Dependencias NuGet

| Paquete | Versión | Uso |
|---|---|---|
| `MySql.Data` | 8.4.0 | Conector oficial MySQL para .NET |
| `Google.Protobuf` | 3.25.1 | Dependencia interna de MySql.Data |
| `BouncyCastle.Cryptography` | 2.2.1 | Cifrado SSL para MySQL |
| `K4os.Compression.LZ4` | 1.3.5 | Compresión de datos MySQL |
| `ZstdSharp.Port` | 0.7.1 | Compresión Zstandard |

---

## 🎯 Operaciones CRUD

```
CREATE  →  Botón "+ Nuevo Estudiante"  →  Formulario modal  →  INSERT INTO students
READ    →  Carga al iniciar + búsqueda dinámica             →  SELECT * FROM students
UPDATE  →  Doble clic en fila / menú "···" → Editar         →  UPDATE students SET ...
DELETE  →  Menú "···" → Confirmar eliminación               →  DELETE FROM students
```

---

## 🤝 Contribuciones

¡Las contribuciones son bienvenidas! Para contribuir:

1. Haz **Fork** del repositorio
2. Crea una rama: `git checkout -b feature/nueva-funcionalidad`
3. Realiza tus cambios y haz commit: `git commit -m "feat: descripción"`
4. Sube la rama: `git push origin feature/nueva-funcionalidad`
5. Abre un **Pull Request**

---

## 💡 Ideas de mejora

- [ ] 🔐 Sistema de Login con roles (Admin / Docente)
- [ ] 📄 Exportar reporte PDF
- [ ] 📧 Notificación por correo al registrar estudiante
- [ ] 🌐 Migrar a ASP.NET Core MVC o Blazor
- [ ] 🐳 Docker Compose para MySQL
- [ ] 🔁 Migrar ADO.NET a Entity Framework Core

---

## 📄 Licencia

Este proyecto está bajo la licencia **MIT**. Consulta el archivo [LICENSE](LICENSE) para más detalles.

---

<div align="center">

Desarrollado con ❤️ para estudiantes de **Ingeniería en Sistemas**

⭐ Si este proyecto te fue útil, ¡dale una estrella!

</div>
