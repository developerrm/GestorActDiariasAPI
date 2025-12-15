-- =====================================================
-- Script SQL para GestorActDiariasAPI
-- Base de Datos: GestorActDiarias
-- Motor: MySQL
-- =====================================================

-- 1. Crear la base de datos si no existe
CREATE DATABASE IF NOT EXISTS GestorActDiarias;
USE GestorActDiarias;

-- 2. Crear tabla de Actividades
CREATE TABLE IF NOT EXISTS Activities (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    ActivityDate DATETIME NOT NULL,
    Description VARCHAR(500) NOT NULL,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    INDEX idx_activity_date (ActivityDate)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- 3. Insertar datos de ejemplo
INSERT INTO Activities (ActivityDate, Description, CreatedAt, UpdatedAt) VALUES
-- Actividades para hoy (15 de diciembre de 2025)
('2025-12-15 08:00:00', 'Revisar correos y planificar el día', '2025-12-15 07:30:00', '2025-12-15 07:30:00'),
('2025-12-15 10:00:00', 'Reunión con el equipo de desarrollo', '2025-12-15 09:45:00', '2025-12-15 09:45:00'),
('2025-12-15 14:00:00', 'Desarrollar feature de calendario', '2025-12-15 13:30:00', '2025-12-15 13:30:00'),
('2025-12-15 16:30:00', 'Code review y feedback', '2025-12-15 16:15:00', '2025-12-15 16:15:00'),

-- Actividades para ayer (14 de diciembre de 2025)
('2025-12-14 09:00:00', 'Planificación del proyecto', '2025-12-14 08:45:00', '2025-12-14 08:45:00'),
('2025-12-14 11:00:00', 'Sesión de diseño UI/UX', '2025-12-14 10:30:00', '2025-12-14 10:30:00'),
('2025-12-14 15:00:00', 'Integración con base de datos', '2025-12-14 14:45:00', '2025-12-14 14:45:00'),

-- Actividades para hace 3 días (12 de diciembre de 2025)
('2025-12-12 10:00:00', 'Inicialización del proyecto React', '2025-12-12 09:30:00', '2025-12-12 09:30:00'),
('2025-12-12 13:00:00', 'Setup de herramientas de desarrollo', '2025-12-12 12:45:00', '2025-12-12 12:45:00'),
('2025-12-12 16:00:00', 'Pruebas iniciales de componentes', '2025-12-12 15:30:00', '2025-12-12 15:30:00'),

-- Actividades para hace 1 semana (8 de diciembre de 2025)
('2025-12-08 09:00:00', 'Brainstorming de requisitos funcionales', '2025-12-08 08:30:00', '2025-12-08 08:30:00'),
('2025-12-08 14:00:00', 'Especificación de arquitectura', '2025-12-08 13:45:00', '2025-12-08 13:45:00');

-- 4. Verificar que los datos se insertaron correctamente
SELECT COUNT(*) as total_actividades FROM Activities;

-- 5. Mostrar todas las actividades ordenadas por fecha
SELECT * FROM Activities ORDER BY ActivityDate DESC;

-- =====================================================
-- Fin del script SQL
-- =====================================================
