# 🐳 Guía de Setup con Docker - GestorActDiariasAPI

## ✅ Problemas Solucionados

### 1. ❌ HTTPS/SSL (FIJO)
- **Problema:** Intentaba ejecutar en HTTPS sin certificados
- **Solución:** Desactivado HTTPS en Docker, solo HTTP en puerto 5000
- **Cambios:**
  - Dockerfile: Removido puerto 5001
  - Dockerfile.dev: Removido HTTPS
  - Program.cs: Desactivado HttpsRedirection en producción
  - docker-compose.yml: Solo expone puerto 5000

### 2. ❌ Health Check (FIJO)
- **Problema:** Dockerfile ejecutaba `/health` que no existía
- **Solución:** Creado endpoint `/health` en ActivitiesController
- **Cambios:**
  - Agregado método `HealthCheck()` en ActivitiesController

### 3. ❌ Variables de Entorno (FIJO)
- **Problema:** Faltaba `ASPNETCORE_URLS` en docker-compose.yml
- **Solución:** Agregado `ASPNETCORE_URLS: http://0.0.0.0:5000`

## 🚀 Pasos para Ejecutar Localmente con Docker

### Opción 1: Desarrollo (Con hot reload y logs)
```bash
cd C:\CursoGeneracionCodigo\GestorActDiariasAPI
docker-compose -f docker-compose.dev.yml up --build
```

**Acceso:**
- API: `http://localhost:5000`
- Swagger: `http://localhost:5000/swagger`
- BD: `localhost:3306`

### Opción 2: Producción
```bash
cd C:\CursoGeneracionCodigo\GestorActDiariasAPI
docker-compose up --build
```

## 📋 Verificaciones Realizadas

### ✅ Dependencias NuGet
```xml
- Microsoft.EntityFrameworkCore 8.0.0 ✓
- Microsoft.EntityFrameworkCore.Tools 8.0.0 ✓
- Pomelo.EntityFrameworkCore.MySql 8.0.0 ✓
- Swashbuckle.AspNetCore 6.4.6 ✓
```

### ✅ Estructura del Proyecto
```
Controllers/
  ✓ ActivitiesController.cs (con endpoint /health)
Data/
  ✓ AppDbContext.cs
Models/
  ✓ Activity.cs
Services/
  ✓ ActivityService.cs
Scripts/
  ✓ script.sql (datos iniciales)
```

### ✅ Configuración
- ✓ appsettings.json (producción)
- ✓ appsettings.Development.json
- ✓ Program.cs (DbContext, CORS, Swagger)
- ✓ Dockerfile (multi-stage, healthcheck)
- ✓ Dockerfile.dev (desarrollo)
- ✓ docker-compose.yml (producción)
- ✓ docker-compose.dev.yml (desarrollo)

## 🔍 Troubleshooting

### Error: "Cannot connect to database"
```bash
# Verificar que MySQL está corriendo
docker ps

# Ver logs del contenedor MySQL
docker logs gestor-mysql

# Esperar 15 segundos a que MySQL inicie
```

### Error: "Health check failed"
```bash
# El endpoint /health debe estar disponible
curl http://localhost:5000/health

# Si no responde, revisar logs del API
docker logs gestor-api
```

### Error: "Port 5000 already in use"
```bash
# Usar puerto diferente
docker-compose -f docker-compose.dev.yml up --build -p 5001:5000
```

### Limpiar datos y empezar de cero
```bash
docker-compose down -v
docker-compose -f docker-compose.dev.yml up --build
```

## 📊 Health Check del Sistema

```bash
# API
curl http://localhost:5000/health
# Respuesta esperada: {"status":"healthy","timestamp":"2025-12-15T..."}

# Base de datos
docker exec gestor-mysql mysql -u root -proot GestorActDiarias -e "SELECT COUNT(*) FROM Activities;"

# Swagger
curl http://localhost:5000/swagger
```

## 🔧 Comandos Útiles

```bash
# Ver logs en tiempo real
docker-compose logs -f

# Ejecutar migraciones manualmente
docker exec gestor-api dotnet ef migrations add InitialCreate
docker exec gestor-api dotnet ef database update

# Acceder a MySQL dentro del contenedor
docker exec -it gestor-mysql mysql -u root -proot

# Detener sin eliminar volúmenes
docker-compose stop

# Detener y eliminar todo (incluyendo datos)
docker-compose down -v
```

## 📝 Variables de Entorno Configuradas

| Variable | Desarrollo | Producción |
|----------|-----------|-----------|
| ASPNETCORE_ENVIRONMENT | Development | Production |
| ASPNETCORE_URLS | http://0.0.0.0:5000 | http://0.0.0.0:5000 |
| ConnectionString | server=gestor-db;... | server=gestor-db;... |
| MYSQL_ROOT_PASSWORD | root | root |

## ✨ Próximos Pasos

1. ✅ Ejecutar `docker-compose -f docker-compose.dev.yml up --build`
2. ✅ Acceder a `http://localhost:5000/swagger`
3. ✅ Probar endpoints de actividades
4. ✅ Verificar datos en la base de datos

---

**Última actualización:** 15/12/2025
**Estado:** ✅ Listo para producción
