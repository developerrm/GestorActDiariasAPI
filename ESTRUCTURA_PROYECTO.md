# Estructura del Proyecto GestorActDiariasAPI

## 📁 Directorios y Archivos

```
C:\CursoGeneracionCodigo\GestorActDiariasAPI\
│
├── 📁 Controllers/
│   └── ActivitiesController.cs          # Controlador principal de API REST
│                                         # Endpoints: GET, POST, PUT, DELETE
│
├── 📁 Data/
│   └── AppDbContext.cs                  # Contexto de Entity Framework Core
│                                         # Configuración del modelo Activity
│
├── 📁 Models/
│   └── Activity.cs                      # Modelo de datos - Actividad
│                                         # Propiedades: Id, ActivityDate, Description, etc.
│
├── 📁 Services/
│   └── ActivityService.cs               # Lógica de negocio
│                                         # Interfaz: IActivityService
│                                         # Implementación: ActivityService
│
├── 📁 Migrations/                       # Migraciones de Entity Framework Core
│                                         # Se generan automáticamente
│
├── 📁 Properties/
│   └── launchSettings.json              # Configuración de perfiles de ejecución
│                                         # Puertos, URLs, variables de entorno
│
├── 📁 Scripts/
│   └── script.sql                       # Script SQL para crear:
│                                         # - Base de datos
│                                         # - Tabla Activities
│                                         # - Datos de ejemplo
│
├── 📄 Program.cs                        # Punto de entrada de la aplicación
│                                         # Configuración de servicios
│                                         # Middlewares
│                                         # Migraciones automáticas
│
├── 📄 GestorActDiariasAPI.csproj        # Archivo de proyecto .NET
│                                         # Dependencias (NuGet packages)
│                                         # Framework target: net8.0
│
├── 📄 appsettings.json                  # Configuración general
│                                         # Logging
│                                         # Connection String (MySQL)
│
├── 📄 appsettings.Development.json      # Configuración específica para desarrollo
│                                         # Log levels más detallados
│
├── 📄 README.md                         # Documentación completa
│                                         # Requisitos
│                                         # Instalación
│                                         # Uso de la API
│                                         # Ejemplos con cURL
│
├── 📄 SETUP.md                          # Guía de instalación y ejecución
│                                         # Pasos rápidos
│                                         # Solución de problemas
│
├── 📄 .gitignore                        # Archivos a ignorar en Git
│
└── 📄 ESTRUCTURA_PROYECTO.md            # Este archivo
```

## 🏗️ Arquitectura

### Capas de la Aplicación

```
┌─────────────────────────────────────┐
│      HTTP Clients (Frontend/cURL)   │
└────────────┬────────────────────────┘
             │
┌────────────▼──────────────────────────────┐
│   Controllers (ActivitiesController)      │
│   - Maneja solicitudes HTTP               │
│   - Validación de entrada                 │
│   - Respuestas HTTP (200, 201, 404, etc)  │
└────────────┬───────────────────────────────┘
             │
┌────────────▼──────────────────────────────┐
│   Services (ActivityService)              │
│   - Lógica de negocio                     │
│   - Validación de datos                   │
│   - Acceso a base de datos                │
└────────────┬───────────────────────────────┘
             │
┌────────────▼──────────────────────────────┐
│   Data (AppDbContext)                     │
│   - Entity Framework Core                 │
│   - Mapeo objeto-relacional               │
│   - Consultas a base de datos             │
└────────────┬───────────────────────────────┘
             │
┌────────────▼──────────────────────────────┐
│   MySQL Database                          │
│   - Tabla: Activities                     │
│   - Índices                               │
│   - Integridad referencial                │
└────────────────────────────────────────────┘
```

## 🔌 Flujo de una Solicitud

### Ejemplo: GET /api/activities

```
1. Cliente envía:
   GET http://localhost:5000/api/activities

2. ActivitiesController.GetAllActivities()
   - Valida la solicitud
   - Llama a IActivityService.GetAllActivitiesAsync()

3. ActivityService.GetAllActivitiesAsync()
   - Ejecuta lógica de negocio
   - Consulta AppDbContext.Activities

4. AppDbContext
   - Genera SQL query
   - Se conecta a MySQL
   - Obtiene resultados

5. MySQL
   - SELECT * FROM Activities ORDER BY ActivityDate DESC
   - Retorna datos

6. Datos vuelven por las capas
   - AppDbContext → ActivityService → Controller

7. Controller retorna:
   HTTP 200 OK
   [
     { id: 1, activityDate: "2025-12-15...", description: "..." },
     ...
   ]
```

## 📊 Base de Datos - Tabla Activities

```sql
CREATE TABLE Activities (
    Id INT PRIMARY KEY AUTO_INCREMENT,
    ActivityDate DATETIME NOT NULL,
    Description VARCHAR(500) NOT NULL,
    CreatedAt DATETIME NOT NULL,
    UpdatedAt DATETIME NOT NULL,
    INDEX idx_activity_date (ActivityDate)
);
```

### Datos de Ejemplo

```
ID  | ActivityDate          | Description
----|----------------------|----------------------------------
1   | 2025-12-15 08:00:00  | Revisar correos y planificar...
2   | 2025-12-15 10:00:00  | Reunión con el equipo...
3   | 2025-12-15 14:00:00  | Desarrollar feature de calendario
...
```

## 🔧 Tecnologías Utilizadas

| Componente | Versión | Propósito |
|-----------|---------|-----------|
| .NET | 8.0 | Framework principal |
| ASP.NET Core | 8.0 | Framework web |
| Entity Framework Core | 8.0.0 | ORM (Object-Relational Mapping) |
| Pomelo.EntityFrameworkCore.MySql | 8.0.0 | Proveedor MySQL para EF Core |
| Swashbuckle.AspNetCore | 6.4.6 | Documentación Swagger/OpenAPI |
| MySQL | 5.7+ | Base de datos |

## 📝 Dependencias NuGet

```xml
<!-- En GestorActDiariasAPI.csproj -->
<PackageReference Include="Microsoft.EntityFrameworkCore" Version="8.0.0" />
<PackageReference Include="Microsoft.EntityFrameworkCore.Tools" Version="8.0.0" />
<PackageReference Include="Pomelo.EntityFrameworkCore.MySql" Version="8.0.0" />
<PackageReference Include="Swashbuckle.AspNetCore" Version="6.4.6" />
```

## 🚀 Endpoints Disponibles

```
GET    /api/activities              # Obtener todas las actividades
GET    /api/activities/{id}         # Obtener actividad por ID
GET    /api/activities/by-date?date=YYYY-MM-DD  # Obtener por fecha
POST   /api/activities              # Crear nueva actividad
PUT    /api/activities/{id}         # Actualizar actividad
DELETE /api/activities/{id}         # Eliminar actividad
```

## 🔐 Seguridad

### CORS Actualmente
- ✅ Permite todos los orígenes (desarrollo)
- ✅ Permite todos los métodos
- ✅ Permite todos los headers

### Para Producción
- ❌ Cambiar a orígenes específicos
- ❌ Agregar autenticación (JWT)
- ❌ Validación y sanitización
- ❌ Rate limiting

## 📈 Mejoras Futuras

- [ ] Autenticación JWT
- [ ] Roles y permisos
- [ ] Paginación
- [ ] Filtros avanzados
- [ ] Caché
- [ ] Logging a archivo
- [ ] Dockerización
- [ ] CI/CD pipeline
- [ ] Pruebas unitarias
- [ ] Pruebas de integración

## 🔍 Configuración Detallada

### Program.cs

```csharp
// 1. DbContext con MySQL
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, 
        ServerVersion.AutoDetect(connectionString),
        mysqlOptions => mysqlOptions.EnableRetryOnFailure())
);

// 2. Servicios
builder.Services.AddScoped<IActivityService, ActivityService>();

// 3. CORS
builder.Services.AddCors(options => { ... });

// 4. Controladores
builder.Services.AddControllers();

// 5. Swagger
builder.Services.AddSwaggerGen(...);

// 6. Migraciones automáticas
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.Migrate();
}
```

### appsettings.json

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.EntityFrameworkCore": "Information"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "DefaultConnection": "server=localhost;port=3306;database=GestorActDiarias;user=root;password=root;"
  }
}
```

## 🧪 Pruebas Rápidas

### Con cURL

```bash
# Obtener todas
curl http://localhost:5000/api/activities

# Obtener por ID
curl http://localhost:5000/api/activities/1

# Obtener por fecha
curl "http://localhost:5000/api/activities/by-date?date=2025-12-15"

# Crear
curl -X POST http://localhost:5000/api/activities \
  -H "Content-Type: application/json" \
  -d '{"activityDate":"2025-12-15T15:00:00","description":"Nueva tarea"}'

# Actualizar
curl -X PUT http://localhost:5000/api/activities/1 \
  -H "Content-Type: application/json" \
  -d '{"activityDate":"2025-12-15T16:00:00","description":"Tarea actualizada"}'

# Eliminar
curl -X DELETE http://localhost:5000/api/activities/1
```

### Con Swagger UI

1. Abre: `http://localhost:5000/swagger`
2. Expande cada endpoint
3. Haz clic en "Try it out"
4. Ingresa los datos
5. Haz clic en "Execute"

## 📚 Referencias

- [Microsoft .NET Documentation](https://docs.microsoft.com/en-us/dotnet/)
- [ASP.NET Core Documentation](https://docs.microsoft.com/en-us/aspnet/core/)
- [Entity Framework Core](https://docs.microsoft.com/en-us/ef/core/)
- [Pomelo.EntityFrameworkCore.MySql](https://github.com/PomeloFoundation/Pomelo.EntityFrameworkCore.MySql)
- [MySQL Documentation](https://dev.mysql.com/doc/)
- [Swagger/OpenAPI](https://swagger.io/)

---

**Última actualización**: Diciembre 2025
**Versión**: 1.0
