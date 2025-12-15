# 🚨 QUICK REFERENCE - Problemas Comunes

## ❌ Error: "Health check failed" / "Unhealthy"

### Causa:
El endpoint `/health` no responde o el contenedor no alcanza su URL.

### Solución:
```bash
# 1. Verificar que el endpoint existe
curl http://localhost:5000/health

# 2. Ver logs del API
docker logs gestor-api

# 3. Reintentar
docker-compose restart
```

---

## ❌ Error: "Cannot connect to database"

### Causa:
MySQL no está listo o la connection string es incorrecta.

### Solución:
```bash
# 1. Verificar que MySQL está corriendo
docker ps | findstr mysql

# 2. Ver logs de MySQL
docker logs gestor-mysql

# 3. Esperar 15 segundos para que MySQL inicie completamente
timeout /t 15
docker-compose logs -f

# 4. Probar conexión a MySQL
docker exec gestor-mysql mysql -u root -proot -e "SELECT 1;"
```

---

## ❌ Error: "Port 5000 already in use"

### Causa:
Otro proceso está usando el puerto 5000.

### Solución:
```bash
# Opción 1: Encontrar qué proceso usa el puerto
netstat -ano | findstr :5000

# Opción 2: Usar puerto diferente
docker-compose -f docker-compose.dev.yml up -p 5001:5000 --build

# Opción 3: Detener contenedores previos
docker stop $(docker ps -q)
docker-compose -f docker-compose.dev.yml up --build
```

---

## ❌ Error: "Docker daemon is not running"

### Causa:
Docker Desktop no está abierto o no respondiendo.

### Solución:
```bash
# 1. Abre Docker Desktop (aplicación)
# 2. Espera a que esté completamente iniciado
# 3. Verifica que esté corriendo
docker ps

# Si sigue sin funcionar:
# - Reinicia Docker Desktop
# - Reinicia tu máquina
```

---

## ❌ Error: "HTTPS/SSL Certificate Error"

### Causa:
Ya fue corregido - la aplicación ahora solo usa HTTP.

### Si persiste:
```bash
# Limpiar y reconstruir sin caché
docker-compose down -v
docker system prune -a
docker-compose -f docker-compose.dev.yml up --build --no-cache
```

---

## ❌ Error: "Build fails - dotnet restore"

### Causa:
Problemas con dependencias NuGet o internet.

### Solución:
```bash
# 1. Limpiar artefactos de build locales
Remove-Item -Path "bin" -Recurse -Force
Remove-Item -Path "obj" -Recurse -Force

# 2. Forzar reconstrucción en Docker
docker-compose build --no-cache

# 3. O reintentar más tarde si es problema de conectividad
```

---

## ✅ Todo está funcionando - ¿Ahora qué?

```bash
# 1. Acceder a Swagger
curl http://localhost:5000/swagger

# 2. Obtener actividades
curl http://localhost:5000/api/activities

# 3. Crear nueva actividad
curl -X POST http://localhost:5000/api/activities ^
  -H "Content-Type: application/json" ^
  -d "{\"activityDate\":\"2025-12-15T10:00:00\",\"description\":\"Nueva tarea\"}"

# 4. Actualizar actividad
curl -X PUT http://localhost:5000/api/activities/1 ^
  -H "Content-Type: application/json" ^
  -d "{\"activityDate\":\"2025-12-15T14:00:00\",\"description\":\"Tarea actualizada\"}"

# 5. Eliminar actividad
curl -X DELETE http://localhost:5000/api/activities/1
```

---

## 📊 Health Check - Verificación Completa del Sistema

```bash
# Script completo para verificar todo
@echo off
echo === Health Check Completo ===

echo 1. Docker
docker ps >nul && echo ✅ Docker OK || echo ❌ Docker NO OK

echo 2. API Health
curl -s http://localhost:5000/health | findstr "healthy" >nul && echo ✅ API OK || echo ❌ API NO OK

echo 3. MySQL
docker exec gestor-mysql mysql -u root -proot -e "SELECT 1;" >nul 2>&1 && echo ✅ MySQL OK || echo ❌ MySQL NO OK

echo 4. Swagger
curl -s http://localhost:5000/swagger | findstr "swagger" >nul && echo ✅ Swagger OK || echo ❌ Swagger NO OK

echo === Fin Health Check ===
```

---

## 🔄 Comandos Útiles

```bash
# Ver logs en tiempo real
docker-compose logs -f

# Ver logs solo del API
docker-compose logs -f gestor-api

# Ver logs solo de MySQL
docker-compose logs -f gestor-db

# Acceder al bash del API
docker exec -it gestor-api /bin/bash

# Acceder a MySQL CLI
docker exec -it gestor-mysql mysql -u root -proot

# Ejecutar comando en la BD
docker exec gestor-mysql mysql -u root -proot GestorActDiarias -e "SELECT * FROM Activities;"

# Detener sin eliminar volúmenes
docker-compose stop

# Detener y eliminar TODO (bases de datos incluidas)
docker-compose down -v

# Verificar volúmenes
docker volume ls

# Eliminar volumen específico
docker volume rm gestor_mysql_data

# Actualizar código y reiniciar
docker-compose down
docker-compose -f docker-compose.dev.yml up --build
```

---

## 🧹 Limpiar y Empezar de Cero

```bash
# Opción 1: Limpiar solo bases de datos (mantener contenedores)
docker-compose down -v

# Opción 2: Limpiar TODO (contenedores + volúmenes + imágenes)
docker-compose down -v
docker system prune -a -f

# Opción 3: Limpiar solo Docker (sin afectar proyecto)
docker system prune -a
docker system prune --volumes

# Después, reiniciar
docker-compose -f docker-compose.dev.yml up --build
```

---

## 📝 Notas Rápidas

- **Puerto API:** 5000 (HTTP)
- **Puerto MySQL:** 3306
- **Usuario MySQL:** root
- **Password MySQL:** root
- **Base de datos:** GestorActDiarias
- **Healthcheck:** http://localhost:5000/health
- **Swagger:** http://localhost:5000/swagger

---

**Última actualización:** 15/12/2025
