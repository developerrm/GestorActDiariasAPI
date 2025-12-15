@echo off
REM Script para verificar que todo está listo en GestorActDiariasAPI
REM Este script verifica dependencias y configuración antes de ejecutar Docker

echo.
echo ========================================
echo Verificador de GestorActDiariasAPI
echo ========================================
echo.

REM Verificar Docker
echo [1/5] Verificando Docker...
docker --version >nul 2>&1
if %errorlevel% neq 0 (
    echo ❌ Docker no está instalado
    echo    Descargalo en: https://www.docker.com/products/docker-desktop
    goto :error
) else (
    echo ✅ Docker instalado
)

REM Verificar Docker Compose
echo [2/5] Verificando Docker Compose...
docker-compose --version >nul 2>&1
if %errorlevel% neq 0 (
    echo ❌ Docker Compose no está instalado
    goto :error
) else (
    echo ✅ Docker Compose instalado
)

REM Verificar archivos necesarios
echo [3/5] Verificando archivos necesarios...
if not exist "Program.cs" (
    echo ❌ Program.cs no encontrado
    goto :error
)
echo ✅ Program.cs encontrado

if not exist "GestorActDiariasAPI.csproj" (
    echo ❌ GestorActDiariasAPI.csproj no encontrado
    goto :error
)
echo ✅ GestorActDiariasAPI.csproj encontrado

if not exist "Dockerfile" (
    echo ❌ Dockerfile no encontrado
    goto :error
)
echo ✅ Dockerfile encontrado

if not exist "docker-compose.yml" (
    echo ❌ docker-compose.yml no encontrado
    goto :error
)
echo ✅ docker-compose.yml encontrado

if not exist "Scripts\script.sql" (
    echo ❌ Scripts\script.sql no encontrado
    goto :error
)
echo ✅ Scripts\script.sql encontrado

REM Verificar puertos disponibles
echo [4/5] Verificando puertos disponibles...
netstat -ano | findstr ":5000 " >nul 2>&1
if %errorlevel% equ 0 (
    echo ⚠️  Puerto 5000 en uso - será reasignado por Docker
) else (
    echo ✅ Puerto 5000 disponible
)

netstat -ano | findstr ":3306 " >nul 2>&1
if %errorlevel% equ 0 (
    echo ⚠️  Puerto 3306 en uso - será reasignado por Docker
) else (
    echo ✅ Puerto 3306 disponible
)

REM Verificar conexión de red Docker
echo [5/5] Verificando Docker daemon...
docker ps >nul 2>&1
if %errorlevel% neq 0 (
    echo ❌ Docker daemon no está corriendo
    echo    Abre Docker Desktop
    goto :error
) else (
    echo ✅ Docker daemon corriendo
)

echo.
echo ========================================
echo ✅ Todas las verificaciones pasaron
echo ========================================
echo.
echo 📝 Para iniciar el proyecto:
echo.
echo   OPCIÓN 1 - DESARROLLO (con hot reload):
echo   docker-compose -f docker-compose.dev.yml up --build
echo.
echo   OPCIÓN 2 - PRODUCCIÓN:
echo   docker-compose up --build
echo.
echo 🌐 Acceso después de iniciar:
echo   - API: http://localhost:5000
echo   - Swagger: http://localhost:5000/swagger
echo   - BD MySQL: localhost:3306
echo.
goto :end

:error
echo.
echo ========================================
echo ❌ Verificación fallida
echo ========================================
echo.
pause
exit /b 1

:end
pause
exit /b 0
