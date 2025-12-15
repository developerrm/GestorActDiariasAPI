# 🚀 GUÍA RÁPIDA - Levantar GestorActDiariasAPI con Docker

## ⚡ En 3 Pasos

### 1️⃣ Verificar Requisitos
```bash
cd C:\CursoGeneracionCodigo\GestorActDiariasAPI
verify-setup.bat
```

**Debe mostrar:** ✅ Todas las verificaciones pasaron

---

### 2️⃣ Iniciar Docker (DESARROLLO)
```bash
docker-compose -f docker-compose.dev.yml up --build
```

**Esperar hasta ver:** 
```
✅ Application started. Press Ctrl+C to shut down.
✅ Listening on: http://0.0.0.0:5000
```

---

### 3️⃣ Abrir en Navegador
```
http://localhost:5000/swagger
```

**Listo para probar los endpoints!**

---

## 🧪 Pruebas Rápidas

### Ver Health (Salud del API)
```bash
curl http://localhost:5000/health
```

**Respuesta esperada:**
```json
{
  "status": "healthy",
  "timestamp": "2025-12-15T10:30:45.123Z"
}
```

### Ver Todas las Actividades
```bash
curl http://localhost:5000/api/activities
```

### Ver Actividades de Hoy
```bash
curl "http://localhost:5000/api/activities/by-date?date=2025-12-15"
```

### Crear Nueva Actividad
```bash
curl -X POST http://localhost:5000/api/activities ^
  -H "Content-Type: application/json" ^
  -d "{\"activityDate\":\"2025-12-15T14:00:00\",\"description\":\"Mi nueva tarea\"}"
```

---

## 📊 Conexión a Base de Datos

### Desde Línea de Comandos
```bash
docker exec -it gestor-mysql mysql -u root -proot GestorActDiarias
```

### Ver Todas las Actividades en BD
```bash
docker exec gestor-mysql mysql -u root -proot GestorActDiarias -e "SELECT * FROM Activities;"
```

### Ver Solo Hoy
```bash
docker exec gestor-mysql mysql -u root -proot GestorActDiarias -e "SELECT * FROM Activities WHERE DATE(ActivityDate) = '2025-12-15';"
```

---

## 🛑 Detener el Proyecto

### Opción 1: Pausar (mantiene datos)
```bash
docker-compose stop
```

### Opción 2: Detener completamente (mantiene datos)
```bash
docker-compose down
```

### Opción 3: Limpiar TODO (elimina bases de datos)
```bash
docker-compose down -v
```

---

## ❌ Problema? Sigue Esto

| Problema | Solución |
|----------|----------|
| "Health check failed" | `curl http://localhost:5000/health` |
| "Port 5000 in use" | Cambiar puerto: `docker-compose -p 5001:5000 up` |
| "Cannot connect DB" | Esperar 20 seg, ver logs: `docker-compose logs -f` |
| "Docker not running" | Abre Docker Desktop |
| "Quiero empezar de cero" | `docker-compose down -v && docker-compose -f docker-compose.dev.yml up --build` |

**Más detalles:** Lee `TROUBLESHOOTING.md`

---

## 📚 Documentación Disponible

```
DOCKER_SETUP_FIXED.md      → Guía completa y detallada
RESUMEN_CORRECCIONES.md    → Qué se corrigió y por qué
TROUBLESHOOTING.md         → Solución a errores comunes
STATUS_PROYECTO.md         → Estado actual del proyecto
```

---

## 💡 Tips Útiles

### Ver logs en tiempo real
```bash
docker-compose logs -f
```

### Solo logs del API
```bash
docker-compose logs -f gestor-api
```

### Solo logs de MySQL
```bash
docker-compose logs -f gestor-db
```

### Recrear sin caché (si hay problemas)
```bash
docker-compose down -v
docker system prune -a
docker-compose -f docker-compose.dev.yml up --build --no-cache
```

---

## 🎯 URLs Importantes

| URL | Descripción |
|-----|-------------|
| `http://localhost:5000/health` | Estado del API |
| `http://localhost:5000/swagger` | Documentación interactiva |
| `http://localhost:5000/api/activities` | Todas las actividades |
| `localhost:3306` | Base de datos MySQL |

---

## ✅ Checklist Final

- [ ] Docker Desktop está abierto
- [ ] He ejecutado `verify-setup.bat` y pasó
- [ ] He ejecutado `docker-compose -f docker-compose.dev.yml up --build`
- [ ] Veo "Application started" en los logs
- [ ] Puedo acceder a `http://localhost:5000/swagger`
- [ ] `curl http://localhost:5000/health` devuelve "healthy"

**Si todo está ✅ → ¡El proyecto está funcionando!**

---

**Última actualización:** 15/12/2025
**Tiempo estimado:** 2-3 minutos
