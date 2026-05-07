<div align="center">

# 🎓 EduManager
### Sistema de Gestión Estudiantil — CRUD Profesional

![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-512BD4?style=for-the-badge&logo=dotnet)
![C#](https://img.shields.io/badge/C%23-Windows%20Forms-239120?style=for-the-badge&logo=csharp&logoColor=white)
![MySQL](https://img.shields.io/badge/MySQL-8.x-4479A1?style=for-the-badge&logo=mysql&logoColor=white)
![Visual Studio](https://img.shields.io/badge/Visual%20Studio-2026-5C2D91?style=for-the-badge&logo=visualstudio)
![ADO.NET](https://img.shields.io/badge/ADO.NET-MySql.Data%208.4-FF6B35?style=for-the-badge)
![License](https://img.shields.io/badge/Licencia-MIT-10B981?style=for-the-badge)
![Stars](https://img.shields.io/github/stars/josealfredo79/CRUD-?style=for-the-badge&color=FFD700)

<br/>

> **Guia completa para estudiantes de Ingenieria en Sistemas**  
> Aprende a construir un sistema CRUD profesional con C#, Windows Forms y MySQL desde cero.

[![Clonar Repo](https://img.shields.io/badge/Clonar%20Repositorio-2563EB?style=for-the-badge)](https://github.com/josealfredo79/CRUD-.git)

</div>

---

## Tabla de Contenidos

| # | Seccion |
|---|---------|
| 1 | Que es este proyecto |
| 2 | Que aprenderas |
| 3 | Vista previa |
| 4 | Tecnologias utilizadas |
| 5 | Requisitos previos |
| 6 | Instalacion paso a paso |
| 7 | Estructura del proyecto |
| 8 | Arquitectura en 3 capas |
| 9 | Base de datos |
| 10 | Operaciones CRUD explicadas |
| 11 | Conceptos clave de C# |
| 12 | Preguntas frecuentes |
| 13 | Retos para el estudiante |

---

## Que es este proyecto

**EduManager** es una aplicacion de escritorio de **nivel profesional** desarrollada en C# con Windows Forms que permite gestionar el registro completo de estudiantes universitarios. Conecta a una base de datos MySQL real usando el driver oficial ADO.NET.

### El estudiante aprendera:
- Como estructurar una aplicacion real en **capas**
- Como conectar C# con **MySQL** usando ADO.NET
- Como aplicar **CRUD** completo con SQL parametrizado
- Como disenar interfaces profesionales con **GDI+**
- Como usar **patrones de diseno** (Singleton, Repository)
- Como trabajar con **Git y GitHub**

---

## Que aprenderas

```
COMPETENCIAS QUE DESARROLLARAS CON ESTE PROYECTO
-------------------------------------------------
  Arquitectura en 3 Capas (Modelo - Datos - Presentacion)
  SQL: DDL, DML, Vistas, Stored Procedures, Indices
  Conexion ADO.NET con MySqlConnection / Command / DataReader
  Prevencion de SQL Injection con parametros (@param)
  UI/UX con GDI+ en Windows Forms (controles personalizados)
  Patron Singleton y Patron Repository
  Configuracion con App.config (sin hardcodear credenciales)
  Control de versiones con Git y GitHub
```

---

## Vista previa de la aplicacion

```
+----------------------------------------------------------------------+
|  EduManager                                       + Nuevo Estudiante |
+----------------------------------------------------------------------+
|              |  +-------+ +-------+ +--------+ +--------+           |
|  Inicio      |  |  25   | |  18   | |   5    | |  8.9   |           |
|              |  | Total | |Activos| |Egresad.| |  GPA   |           |
|  Alumnos     |  +-------+ +-------+ +--------+ +--------+           |
|              +------------------------------------------------------ |
|  Reportes    |  # | Nombre Completo  | Carrera    | GPA  | Estado   |
|              |-------------------------------------------------------|
|  Config      |  1 | Ana Garcia       | Ing. Sis.  |  9.2 | Activo   |
|              |  2 | Carlos Martinez  | Admin.     |  8.5 | Activo   |
|              |  3 | Miguel Hdz.      | Derecho    |  7.8 | Egresado |
|              |  4 | Valeria Torres   | Medicina   |  9.9 | Activo   |
+--------------+------------------------------------------------------+
|  25 estudiantes  |  MySQL conectado - edumanager  |  10:45:23       |
+----------------------------------------------------------------------+
```

### Elementos de la interfaz

| Elemento | Descripcion |
|----------|-------------|
| Sidebar oscuro | Navegacion lateral con items activos resaltados |
| Tarjetas de estadisticas | Total, Activos, Egresados y GPA en tiempo real |
| Grid estilizado | Cabecera azul, filas alternas, colores por estado |
| Busqueda dinamica | Filtra mientras escribes, sin presionar Enter |
| Toast notifications | Confirmacion animada en cada operacion CRUD |
| Badge de conexion | Indicador MySQL clickeable para reconectar en caliente |

---

## Tecnologias utilizadas

| Tecnologia | Version | Para que se usa |
|-----------|---------|-----------------|
| **C#** | .NET Framework 4.7.2 | Lenguaje principal |
| **Windows Forms** | .NET FW 4.7.2 | Interfaz grafica de escritorio |
| **GDI+** | System.Drawing | Controles visuales personalizados |
| **MySQL** | 8.x | Motor de base de datos relacional |
| **MySql.Data** | 8.4.0 | Driver oficial Connector/NET de Oracle |
| **ADO.NET** | Integrado en .NET | Connection / Command / DataReader |
| **Visual Studio** | 2022 / 2026 | IDE de desarrollo |
| **Git + GitHub** | — | Control de versiones |

---

## Requisitos previos

Antes de comenzar asegurate de tener instalado:

- [ ] Visual Studio 2022 o 2026 con carga de trabajo "Desarrollo de escritorio .NET"
- [ ] MySQL Server 8.x
- [ ] MySQL Workbench (para ejecutar el script SQL)
- [ ] Git
- [ ] .NET Framework 4.7.2 (ya viene con Windows 10/11)

> Como verificar si tienes .NET 4.7.2 — Abre PowerShell y ejecuta:
> ```powershell
> (Get-ItemProperty "HKLM:\SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full").Release
> ```
> Si el numero es 461808 o mayor, ya lo tienes instalado.

---

## Instalacion paso a paso

### Paso 1 — Clonar el repositorio

```bash
git clone https://github.com/josealfredo79/CRUD-.git
cd CRUD-
```

### Paso 2 — Crear la base de datos

**Opcion A — MySQL Workbench (recomendado):**
1. Abre MySQL Workbench y conecta a tu servidor local
2. Ve a File > Open SQL Script
3. Selecciona: `windows form CRUD/Database/database.sql`
4. Presiona Execute (Ctrl+Shift+Enter)

**Opcion B — Terminal:**
```bash
mysql -u root -p < "windows form CRUD/Database/database.sql"
```

El script crea automaticamente:
- Base de datos `edumanager`
- Tabla `students` con indices optimizados
- Vista `v_career_summary`
- Stored procedures `sp_search_students` y `sp_get_stats`
- **25 estudiantes ficticios** listos para probar

### Paso 3 — Configurar la conexion a MySQL

Copia el archivo de ejemplo:
```powershell
copy "windows form CRUD\App.config.example" "windows form CRUD\App.config"
```

Edita `App.config` con tus credenciales:
```xml
<appSettings>
    <add key="db_server"   value="localhost" />
    <add key="db_port"     value="3306" />
    <add key="db_name"     value="edumanager" />
    <add key="db_user"     value="root" />
    <add key="db_password" value="TU_PASSWORD_AQUI" />
</appSettings>
```

> IMPORTANTE: App.config esta en .gitignore y NUNCA se sube a GitHub.

### Paso 4 — Restaurar paquetes NuGet

Abre `windows form CRUD.slnx` en Visual Studio.
Los paquetes se restauran automaticamente al abrir la solucion.
Si no, clic derecho en la Solucion > Restore NuGet Packages.

### Paso 5 — Ejecutar

Presiona **F5** en Visual Studio.

Al iniciar veras en la barra inferior:
- Verde: MySQL conectado — datos reales desde la BD
- Amarillo: Modo memoria — revisa tu App.config

---

## Estructura del proyecto

```
windows form CRUD/
|
+-- Models/                             CAPA MODELO
|   +-- Student.cs                      Entidad con todas las propiedades
|
+-- Data/                               CAPA DE DATOS
|   +-- DbConfig.cs                     Lee credenciales de App.config
|   +-- StudentRepository.cs            Repositorio en memoria (fallback)
|   +-- MySqlStudentRepository.cs       Repositorio MySQL real (ADO.NET)
|
+-- Forms/                              FORMULARIOS
|   +-- StudentDetailForm.cs            Modal para Crear / Editar
|
+-- UI/                                 COMPONENTES VISUALES (GDI+)
|   +-- UITheme.cs                      Paleta de colores y fuentes
|   +-- RoundedButton.cs                Boton personalizado con sombra
|   +-- StatCard.cs                     Tarjeta de estadisticas
|
+-- Database/                           SCRIPTS SQL
|   +-- database.sql                    Script completo MySQL
|
+-- Form1.cs                            Ventana principal (Dashboard)
+-- App.config                          PRIVADO - No subir a Git
+-- App.config.example                  Plantilla sin contrasenas
+-- .gitignore                          Archivos ignorados por Git
+-- README.md                           Esta guia
+-- LICENSE                             Licencia MIT
```

---

## Arquitectura en 3 Capas

```
+==============================================================+
|              CAPA DE PRESENTACION (UI)                       |
|  Form1.cs - StudentDetailForm.cs - RoundedButton - StatCard  |
|  Responsabilidad: mostrar datos y capturar eventos           |
+==============================================================+
                           |
                           v
+==============================================================+
|              CAPA DE ACCESO A DATOS                          |
|  MySqlStudentRepository - StudentRepository - DbConfig       |
|  Responsabilidad: ejecutar SQL y mapear resultados           |
+==============================================================+
                           |
                           v
+==============================================================+
|              CAPA DE MODELO                                  |
|  Student.cs                                                  |
|  Responsabilidad: definir la estructura de los datos         |
+==============================================================+
                           |
                           v
+==============================================================+
|              BASE DE DATOS                                   |
|  MySQL 8.x - tabla students - vista - stored procedures      |
+==============================================================+
```

### Por que usar arquitectura en capas

| Beneficio | Explicacion |
|-----------|-------------|
| Mantenibilidad | Cambias MySQL por SQLite sin tocar la interfaz |
| Testabilidad | Puedes probar la logica sin abrir ninguna ventana |
| Trabajo en equipo | Cada desarrollador trabaja en su propia capa |
| Legibilidad | El codigo es mas claro y facil de entender |

---

## Base de datos

### Tabla `students`

| Campo | Tipo | Descripcion |
|-------|------|-------------|
| id | INT AUTO_INCREMENT | Llave primaria |
| first_name | VARCHAR(60) NOT NULL | Nombre |
| last_name | VARCHAR(60) NOT NULL | Apellido |
| email | VARCHAR(120) UNIQUE | Correo unico |
| phone | VARCHAR(20) NULL | Telefono (opcional) |
| birth_date | DATE NOT NULL | Fecha de nacimiento |
| career | VARCHAR(100) NOT NULL | Carrera universitaria |
| semester | TINYINT NOT NULL | Semestre actual (1-12) |
| gpa | DECIMAL(4,2) NOT NULL | Promedio academico (0.00-10.00) |
| status | ENUM NOT NULL | Activo / Inactivo / Egresado / Suspendido |
| created_at | DATETIME | Registro automatico de creacion |
| updated_at | DATETIME | Ultima modificacion automatica |

### Vista incluida

```sql
-- Resumen agrupado por carrera
SELECT * FROM v_career_summary;
-- Carrera               | Total | Activos | Egresados | PromedioGPA
-- Ingenieria en Sistemas|   5   |    4    |     1     |    8.95
-- Medicina              |   4   |    4    |     0     |    9.33
```

---

## Operaciones CRUD explicadas

### CREATE — Insertar

```csharp
const string sql = @"
    INSERT INTO students (first_name, last_name, email, career, semester, gpa, status)
    VALUES (@fn, @ln, @em, @ca, @se, @gp, @st)";

using (MySqlConnection conn = GetConnection())
{
    conn.Open();
    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
    {
        BindParams(cmd, s);             // Usa parametros para evitar SQL Injection
        cmd.ExecuteNonQuery();
        s.Id = (int)cmd.LastInsertedId; // Obtiene el ID generado por MySQL
    }
}
```

> Por que usar @fn, @em? Son PARAMETROS SQL. Nunca concatenes texto del usuario en el SQL directamente, eso abre vulnerabilidades de SQL Injection.

### READ — Leer

```csharp
const string sql = "SELECT * FROM students ORDER BY last_name, first_name";

using (MySqlConnection conn = GetConnection())
{
    conn.Open();
    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
    using (MySqlDataReader r = cmd.ExecuteReader())
        while (r.Read())
            list.Add(MapReader(r)); // Convierte cada fila SQL en objeto Student
}
```

> El bloque using garantiza que la conexion se cierre automaticamente aunque ocurra un error.

### UPDATE — Actualizar

```csharp
const string sql = @"
    UPDATE students SET
        first_name = @fn, last_name = @ln, gpa = @gp, status = @st
    WHERE id = @id";  // Siempre filtra por ID para no actualizar todos
```

### DELETE — Eliminar

```csharp
const string sql = "DELETE FROM students WHERE id = @id";
cmd.Parameters.AddWithValue("@id", id);
cmd.ExecuteNonQuery();
```

---

## Conceptos clave de C# usados

### Patron Singleton
```csharp
// Solo existe UNA instancia del repositorio en toda la app
public static MySqlStudentRepository Instance =>
    _instance ?? (_instance = new MySqlStudentRepository());
```

### Propiedad calculada
```csharp
// Se calcula automaticamente, no ocupa campo en la BD
public string FullName => $"{FirstName} {LastName}";
```

### Fallback automatico
```csharp
// Si MySQL falla la app continua con datos en memoria
private void TryConnectMySQL()
{
    string error = _db.TestConnection();
    _useMySql = (error == null);
}
```

### Helper de delegacion
```csharp
// Llama al repositorio correcto segun disponibilidad
private List<Student> RepoGetAll() =>
    _useMySql ? _db.GetAll() : _mem.GetAll();
```

---

## Preguntas frecuentes

**Error: No se pudo conectar a MySQL**  
Causas: MySQL no esta corriendo, password incorrecta en App.config, puerto incorrecto (3306).  
La app funciona en modo memoria mientras resuelves la conexion.

**Error: La base de datos edumanager no existe**  
Ejecuta primero: `mysql -u root -p < "windows form CRUD/Database/database.sql"`

**Error al compilar: referencias NuGet faltantes**  
En Visual Studio: clic derecho en la Solucion > Restore NuGet Packages, luego Ctrl+Shift+B.

**No veo el diseno en el Disenador de Visual Studio**  
La UI esta construida 100% por codigo en BuildUI(). Presiona F5 para ver la aplicacion.

**Como uso un usuario MySQL diferente a root**  
```sql
CREATE USER 'edumanager'@'localhost' IDENTIFIED BY 'mi_password';
GRANT ALL PRIVILEGES ON edumanager.* TO 'edumanager'@'localhost';
FLUSH PRIVILEGES;
```

---

## Retos para el estudiante

| Nivel | Reto | Tecnologia |
|-------|------|-----------|
| Basico | Agregar campo Direccion al formulario y BD | SQL + C# |
| Basico | Personalizar colores del tema en UITheme.cs | GDI+ |
| Medio | Filtro por carrera con ComboBox | Windows Forms |
| Medio | Exportar lista a archivo .csv | System.IO |
| Medio | Validar que el email no este duplicado en BD | SQL + C# |
| Avanzado | Pantalla de Login con tabla users y SHA-256 | SQL + Seguridad |
| Avanzado | Generar reporte PDF | NuGet iTextSharp |
| Avanzado | Migrar repositorio a Entity Framework Core | EF Core |
| Experto | Crear API REST en ASP.NET Core para la misma BD | ASP.NET Core |
| Experto | Dockerizar MySQL con docker-compose.yml | Docker |

---

## Como contribuir

```bash
# 1. Haz fork del repositorio en GitHub

# 2. Clona tu fork
git clone https://github.com/TU_USUARIO/CRUD-.git

# 3. Crea una rama descriptiva
git checkout -b feature/exportar-pdf

# 4. Haz tus cambios y commit
git add .
git commit -m "feat: agregar exportacion a PDF"

# 5. Sube tu rama y abre un Pull Request
git push origin feature/exportar-pdf
```

### Convencion de commits

| Prefijo | Cuando usarlo |
|---------|--------------|
| feat: | Nueva funcionalidad |
| fix: | Correccion de error |
| docs: | Cambios en documentacion |
| style: | Cambios de formato o UI |
| refactor: | Mejora de codigo sin cambiar comportamiento |

---

## Recursos recomendados

| Recurso | Tema |
|---------|------|
| docs.microsoft.com/adonet | ADO.NET con C# |
| dev.mysql.com/doc | Referencia SQL MySQL 8.x |
| dev.mysql.com/connector-net | MySql.Data oficial |
| w3schools.com/sql | Tutorial SQL interactivo |
| docs.microsoft.com/winforms | Windows Forms .NET |

---

## Licencia

Este proyecto esta bajo la licencia **MIT**.
Puedes usarlo, modificarlo y distribuirlo libremente dando credito al autor.

---

<div align="center">

### Desarrollado para estudiantes de Ingenieria en Sistemas

> "El codigo limpio no es un lujo, es una responsabilidad profesional."

Si este proyecto te fue util, regalale una estrella en GitHub!

[![GitHub stars](https://img.shields.io/github/stars/josealfredo79/CRUD-?style=social)](https://github.com/josealfredo79/CRUD-)

</div>
