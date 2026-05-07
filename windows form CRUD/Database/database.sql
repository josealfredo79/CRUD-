-- ============================================================
--  EduManager — Script de base de datos MySQL
--  Ejecutar en MySQL Workbench o con: mysql -u root -p < database.sql
-- ============================================================

-- 1. Crear y seleccionar la base de datos
CREATE DATABASE IF NOT EXISTS edumanager
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE edumanager;

-- 2. Tabla de carreras (catálogo)
CREATE TABLE IF NOT EXISTS careers (
    id       INT          NOT NULL AUTO_INCREMENT,
    name     VARCHAR(100) NOT NULL,
    PRIMARY KEY (id)
) ENGINE=InnoDB;

-- 3. Tabla principal de estudiantes
CREATE TABLE IF NOT EXISTS students (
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
    PRIMARY KEY (id),
    INDEX idx_status  (status),
    INDEX idx_career  (career),
    INDEX idx_email   (email)
) ENGINE=InnoDB;

-- ============================================================
--  DATOS FICTICIOS — 25 estudiantes
-- ============================================================
INSERT INTO students (first_name, last_name, email, phone, birth_date, career, semester, gpa, status) VALUES
-- Ingeniería en Sistemas
('Ana',        'García Reyes',      'ana.garcia@uni.edu',        '555-1001', '2001-03-15', 'Ingeniería en Sistemas',   6,  9.20, 'Activo'),
('Luis',       'Rodríguez Mora',    'luis.rodriguez@uni.edu',    '555-1002', '2000-08-22', 'Ingeniería en Sistemas',   8,  8.75, 'Activo'),
('Carmen',     'Vásquez López',     'carmen.vasquez@uni.edu',    '555-1003', '2002-11-05', 'Ingeniería en Sistemas',   4,  9.50, 'Activo'),
('Diego',      'Ramírez Fuentes',   'diego.ramirez@uni.edu',     '555-1004', '1999-04-18', 'Ingeniería en Sistemas',  10,  7.30, 'Egresado'),
('Paola',      'Jiménez Castro',    'paola.jimenez@uni.edu',     '555-1005', '2003-06-30', 'Ingeniería en Sistemas',   2,  9.80, 'Activo'),

-- Administración de Empresas
('Carlos',     'Martínez Ruiz',     'c.martinez@uni.edu',        '555-2001', '2000-07-12', 'Administración',           8,  8.50, 'Activo'),
('Sofía',      'López Herrera',     'sofia.lopez@uni.edu',       '555-2002', '2001-09-25', 'Administración',           6,  9.10, 'Activo'),
('Andrés',     'Torres Medina',     'andres.torres@uni.edu',     '555-2003', '1998-02-14', 'Administración',          10,  8.90, 'Egresado'),
('Valeria',    'Sánchez Peña',      'v.sanchez@uni.edu',         '555-2004', '2002-12-03', 'Administración',           4,  7.60, 'Activo'),
('Roberto',    'Flores Vargas',     'r.flores@uni.edu',          '555-2005', '2001-05-19', 'Administración',           6,  6.80, 'Suspendido'),

-- Contabilidad
('Sofía',      'López Zamora',      'sofia.lopezz@uni.edu',      '555-3001', '2002-01-10', 'Contabilidad',             4,  9.70, 'Activo'),
('Fernando',   'Cruz Salinas',      'f.cruz@uni.edu',            '555-3002', '2000-10-07', 'Contabilidad',             8,  8.20, 'Activo'),
('Isabela',    'Morales Ríos',      'i.morales@uni.edu',         '555-3003', '2003-03-22', 'Contabilidad',             2,  9.40, 'Activo'),
('Héctor',     'Gutiérrez Nava',    'h.gutierrez@uni.edu',       '555-3004', '1997-07-08', 'Contabilidad',            12,  8.00, 'Egresado'),

-- Derecho
('Miguel',     'Hernández Ortiz',   'm.hernandez@uni.edu',       '555-4001', '1999-11-05', 'Derecho',                 10,  7.80, 'Egresado'),
('Gabriela',   'Peña Castillo',     'g.pena@uni.edu',            '555-4002', '2001-08-16', 'Derecho',                  6,  8.60, 'Activo'),
('Ricardo',    'Aguilar Romero',    'r.aguilar@uni.edu',         '555-4003', '2000-04-29', 'Derecho',                  8,  7.40, 'Activo'),

-- Medicina
('Valeria',    'Torres Pineda',     'v.torres@uni.edu',          '555-5001', '2003-05-18', 'Medicina',                 2,  9.90, 'Activo'),
('Emilio',     'Reyes Domínguez',   'e.reyes@uni.edu',           '555-5002', '2001-01-27', 'Medicina',                 6,  9.60, 'Activo'),
('Natalia',    'Mendoza Salazar',   'n.mendoza@uni.edu',         '555-5003', '2002-09-14', 'Medicina',                 4,  9.30, 'Activo'),
('Sebastián',  'Vargas Espinoza',   's.vargas@uni.edu',          '555-5004', '2000-06-03', 'Medicina',                 8,  8.40, 'Activo'),

-- Psicología
('Mariana',    'Castro Alvarado',   'm.castro@uni.edu',          '555-6001', '2002-02-20', 'Psicología',               4,  9.00, 'Activo'),
('Óscar',      'Díaz Fuentes',      'o.diaz@uni.edu',            '555-6002', '2001-11-11', 'Psicología',               6,  8.30, 'Activo'),
('Alejandra',  'Ríos Guzmán',       'a.rios@uni.edu',            '555-6003', '1998-08-25', 'Psicología',              10,  7.90, 'Egresado'),
('Javier',     'Campos Luna',       'j.campos@uni.edu',          '555-6004', '2003-04-06', 'Psicología',               2,  5.50, 'Inactivo');

-- ============================================================
--  VISTA ÚTIL: resumen por carrera
-- ============================================================
CREATE OR REPLACE VIEW v_career_summary AS
SELECT
    career                          AS Carrera,
    COUNT(*)                        AS Total,
    SUM(status = 'Activo')          AS Activos,
    SUM(status = 'Egresado')        AS Egresados,
    ROUND(AVG(gpa), 2)              AS PromedioGPA
FROM students
GROUP BY career
ORDER BY career;

-- ============================================================
--  PROCEDIMIENTOS ALMACENADOS
-- ============================================================

DELIMITER $$

-- Buscar estudiantes por texto libre
CREATE PROCEDURE IF NOT EXISTS sp_search_students(IN p_query VARCHAR(120))
BEGIN
    SET p_query = CONCAT('%', p_query, '%');
    SELECT * FROM students
    WHERE first_name  LIKE p_query
       OR last_name   LIKE p_query
       OR email       LIKE p_query
       OR career      LIKE p_query
       OR status      LIKE p_query
    ORDER BY last_name, first_name;
END $$

-- Estadísticas generales
CREATE PROCEDURE IF NOT EXISTS sp_get_stats(
    OUT p_total      INT,
    OUT p_active     INT,
    OUT p_graduated  INT,
    OUT p_avg_gpa    DECIMAL(4,2)
)
BEGIN
    SELECT COUNT(*)        INTO p_total     FROM students;
    SELECT COUNT(*)        INTO p_active    FROM students WHERE status = 'Activo';
    SELECT COUNT(*)        INTO p_graduated FROM students WHERE status = 'Egresado';
    SELECT ROUND(AVG(gpa), 2) INTO p_avg_gpa  FROM students;
END $$

DELIMITER ;

-- ============================================================
--  Verificación rápida
-- ============================================================
SELECT CONCAT('✅ Base de datos lista. Estudiantes insertados: ', COUNT(*)) AS resultado
FROM students;
