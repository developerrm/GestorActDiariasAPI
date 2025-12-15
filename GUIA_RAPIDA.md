# 🎯 Guía Rápida - GestorActDiariasAPI

## ⚡ Inicio en 3 Pasos

### Paso 1: Instalar y Restaurar
```bash
cd C:\CursoGeneracionCodigo\GestorActDiariasAPI
dotnet restore
```

### Paso 2: Base de Datos
```bash
# Option A: Script SQL
mysql -u root -p < Scripts\script.sql

# Option B: Automático (se crea al ejecutar)
dotnet run
```

### Paso 3: Ejecutar
```bash
dotnet run
```

**Resultado:**
- API en: `http://localhost:5000`
- Swagger en: `http://localhost:5000/swagger`

---

## 🔗 6 Endpoints Principales

### 1. GET - Obtener todas
```bash
curl http://localhost:5000/api/activities
```
**Respuesta:** Array de actividades ordenadas por fecha descendente

### 2. GET - Obtener por ID
```bash
curl http://localhost:5000/api/activities/1
```
**Respuesta:** Una actividad (200 OK o 404 Not Found)

### 3. GET - Filtrar por fecha
```bash
curl "http://localhost:5000/api/activities/by-date?date=2025-12-15"
```
**Respuesta:** Actividades de esa fecha

### 4. POST - Crear
```bash
curl -X POST http://localhost:5000/api/activities \
  -H "Content-Type: application/json" \
  -d '{"activityDate":"2025-12-15T10:00:00","description":"Mi tarea"}'
```
**Respuesta:** Actividad creada con ID (201 Created)

### 5. PUT - Actualizar
```bash
curl -X PUT http://localhost:5000/api/activities/1 \
  -H "Content-Type: application/json" \
  -d '{"activityDate":"2025-12-15T11:00:00","description":"Tarea actualizada"}'
```
**Respuesta:** Actividad actualizada (200 OK)

### 6. DELETE - Eliminar
```bash
curl -X DELETE http://localhost:5000/api/activities/1
```
**Respuesta:** Confirmación de eliminación (200 OK)

---

## 📋 Archivos Principales

```
GestorActDiariasAPI/
│
├── Controllers/ActivitiesController.cs    → Endpoints API
├── Services/ActivityService.cs            → Lógica de negocio
├── Data/AppDbContext.cs                   → Entity Framework
├── Models/Activity.cs                     → Modelo de datos
│
├── Program.cs                             → Configuración
├── appsettings.json                       → Conexión MySQL
│
├── Scripts/script.sql                     → Base de datos
│
├── README.md                              → Doc completa
├── SETUP.md                               → Instalación
└── ESTRUCTURA_PROYECTO.md                 → Arquitectura
```

---

## 🔧 Configuración MySQL

**Archivo: appsettings.json**
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "server=localhost;port=3306;database=GestorActDiarias;user=root;password=root;"
  }
}
```

**Cambiar credenciales:**
```json
"DefaultConnection": "server=TU_SERVIDOR;port=TU_PUERTO;database=TU_BD;user=TU_USUARIO;password=TU_PASSWORD;"
```

---

## 📊 Modelo Activity

```csharp
public class Activity
{
    public int Id { get; set; }                    // ID único
    public DateTime ActivityDate { get; set; }     // Cuándo
    public string Description { get; set; }        // Qué
    public DateTime CreatedAt { get; set; }        // Creado
    public DateTime UpdatedAt { get; set; }        // Modificado
}
```

---

## ✅ Requisitos Previos

```bash
# Verificar .NET 8
dotnet --version        # Debe ser 8.x.x

# Verificar MySQL
mysql --version         # Debe estar instalado

# Verificar que está ejecutándose
mysql -u root -p        # Ingresa cualquier comando y salir
```

---

## 🆘 Problemas Comunes

| Error | Solución |
|-------|----------|
| "Unable to connect to MySQL" | Inicia MySQL Server |
| "Access denied for user 'root'" | Cambia contraseña en appsettings.json |
| "Port 5000 in use" | Cambia puerto en Properties/launchSettings.json |
| "Database doesn't exist" | Ejecuta script.sql |

---

## 📚 Documentación Completa

- **README.md** - API completa (400+ líneas)
  - Todos los endpoints
  - Ejemplos con cURL
  - Respuestas y códigos de error
  
- **SETUP.md** - Instalación paso a paso
  - Requisitos verificables
  - Troubleshooting
  
- **ESTRUCTURA_PROYECTO.md** - Arquitectura
  - Diagrama de capas
  - Flujo de solicitudes
  - Migraciones EF Core

---

## 🌐 Conectar con Frontend React

**En GestorActDiarias/.env:**
```env
VITE_API_URL=http://localhost:5000/api
```

Luego, el frontend puede hacer:
```javascript
const response = await fetch(`${import.meta.env.VITE_API_URL}/activities`);
```

---

## 🚀 Verificación Rápida

Después de ejecutar `dotnet run`, prueba esto:

```bash
# En otra terminal
curl http://localhost:5000/api/activities

# Deberías obtener:
[
  {
    "id": 1,
    "activityDate": "2025-12-15T08:00:00",
    "description": "Revisar correos y planificar el día",
    ...
  }
]
```

---

## 📱 Swagger UI

1. Abre: `http://localhost:5000/swagger`
2. Expande cualquier endpoint
3. Click en "Try it out"
4. Ingresa datos (si aplica)
5. Click en "Execute"
6. Ver respuesta

¡Listo! 🎉

---

**Más información:** Consulta README.md o SETUP.md

**Última actualización:** Diciembre 15, 2025
