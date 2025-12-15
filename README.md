# GestorActDiariasAPI - API REST .NET Core 8

Aplicación API REST para gestionar actividades diarias, desarrollada con **ASP.NET Core 8**, **Entity Framework Core** y **MySQL**.

## 📋 Requisitos Previos

- **.NET SDK 8.0** o superior
- **MySQL Server 5.7** o superior
- **Visual Studio 2022** o **Visual Studio Code**
- **Git** (opcional)

## 🚀 Instalaci��n y Configuración

### 1. Clonar o descargar el proyecto

```bash
cd C:\CursoGeneracionCodigo
```

### 2. Restaurar dependencias

```bash
cd GestorActDiariasAPI
dotnet restore
```

### 3. Configurar la base de datos

#### Opción A: Ejecutar el script SQL directamente

1. Abre **MySQL Workbench** o **phpMyAdmin**
2. Copia el contenido del archivo `Scripts/script.sql`
3. Ejecuta el script completo

O desde línea de comandos (Windows):

```cmd
mysql -u root -p < Scripts\script.sql
```

#### Opción B: Dejar que EF Core cree automáticamente la base de datos

Si prefieres que Entity Framework Core cree la base de datos automáticamente:

1. Asegúrate de que MySQL está ejecutándose
2. Ejecuta la aplicación (el comando `dotnet run` hará automáticamente las migraciones)

### 4. Configurar la cadena de conexión (si es necesario)

Edita el archivo `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "server=localhost;port=3306;database=GestorActDiarias;user=root;password=root;"
  }
}
```

**Ajusta los valores:**
- `server`: hostname del servidor MySQL (por defecto: `localhost`)
- `port`: puerto MySQL (por defecto: `3306`)
- `user`: usuario MySQL (por defecto: `root`)
- `password`: contraseña del usuario

## 🏃 Ejecutar la aplicación

### Opción 1: Desde línea de comandos

```bash
dotnet run
```

La API estará disponible en:
- **HTTP**: `http://localhost:5000`
- **HTTPS**: `https://localhost:5001`
- **Swagger UI**: `http://localhost:5000/swagger`

### Opción 2: Desde Visual Studio

1. Abre el proyecto en Visual Studio 2022
2. Presiona `F5` para ejecutar
3. Se abrirá automáticamente Swagger en el navegador

## 📚 Documentación de la API

### Base URL
```
http://localhost:5000/api
```

### Endpoints

#### 1. **GET** `/activities`
Obtiene todas las actividades.

**Respuesta (200 OK):**
```json
[
  {
    "id": 1,
    "activityDate": "2025-12-15T08:00:00",
    "description": "Revisar correos y planificar el día",
    "createdAt": "2025-12-15T07:30:00",
    "updatedAt": "2025-12-15T07:30:00"
  }
]
```

#### 2. **GET** `/activities/by-date?date=2025-12-15`
Obtiene actividades de una fecha específica.

**Parámetros Query:**
- `date` (string, requerido): Formato `yyyy-MM-dd`

**Respuesta (200 OK):**
```json
[
  {
    "id": 1,
    "activityDate": "2025-12-15T08:00:00",
    "description": "Revisar correos y planificar el día",
    "createdAt": "2025-12-15T07:30:00",
    "updatedAt": "2025-12-15T07:30:00"
  }
]
```

#### 3. **GET** `/activities/{id}`
Obtiene una actividad específica por ID.

**Parámetros:**
- `id` (integer, requerido): ID de la actividad

**Respuesta (200 OK):**
```json
{
  "id": 1,
  "activityDate": "2025-12-15T08:00:00",
  "description": "Revisar correos y planificar el día",
  "createdAt": "2025-12-15T07:30:00",
  "updatedAt": "2025-12-15T07:30:00"
}
```

**Error (404 Not Found):**
```json
{
  "message": "Actividad con ID 999 no encontrada"
}
```

#### 4. **POST** `/activities`
Crea una nueva actividad.

**Body (JSON):**
```json
{
  "activityDate": "2025-12-15T10:00:00",
  "description": "Nuevas tareas para hacer"
}
```

**Respuesta (201 Created):**
```json
{
  "id": 20,
  "activityDate": "2025-12-15T10:00:00",
  "description": "Nuevas tareas para hacer",
  "createdAt": "2025-12-15T10:00:00",
  "updatedAt": "2025-12-15T10:00:00"
}
```

**Error (400 Bad Request):**
```json
{
  "message": "La descripción es requerida"
}
```

#### 5. **PUT** `/activities/{id}`
Actualiza una actividad existente.

**Parámetros:**
- `id` (integer, requerido): ID de la actividad

**Body (JSON):**
```json
{
  "activityDate": "2025-12-15T10:30:00",
  "description": "Tareas actualizadas"
}
```

**Respuesta (200 OK):**
```json
{
  "id": 20,
  "activityDate": "2025-12-15T10:30:00",
  "description": "Tareas actualizadas",
  "createdAt": "2025-12-15T10:00:00",
  "updatedAt": "2025-12-15T10:15:00"
}
```

**Error (404 Not Found):**
```json
{
  "message": "Actividad con ID 999 no encontrada"
}
```

#### 6. **DELETE** `/activities/{id}`
Elimina una actividad.

**Parámetros:**
- `id` (integer, requerido): ID de la actividad

**Respuesta (200 OK):**
```json
{
  "message": "Actividad eliminada exitosamente"
}
```

**Error (404 Not Found):**
```json
{
  "message": "Actividad con ID 999 no encontrada"
}
```

## 🔧 Estructura del Proyecto

```
GestorActDiariasAPI/
├── Controllers/          # Controladores API (ActivitiesController)
├── Data/                 # DbContext (AppDbContext)
├── Models/               # Modelos de datos (Activity)
├── Services/             # Servicios de aplicación (ActivityService)
├── Migrations/           # Migraciones de Entity Framework Core
├── Properties/           # Configuraciones (launchSettings.json)
├── Scripts/              # Scripts SQL
├── Program.cs            # Punto de entrada de la aplicación
├── appsettings.json      # Configuración general
├── appsettings.Development.json  # Configuración de desarrollo
├── .gitignore            # Archivos a ignorar en Git
└── GestorActDiariasAPI.csproj  # Archivo de proyecto
```

## 🗄�?Estructura de Base de Datos

### Tabla: Activities

| Columna | Tipo | Descripción |
|---------|------|-------------|
| `Id` | INT | Identificador único (PK, Auto-Increment) |
| `ActivityDate` | DATETIME | Fecha y hora de la actividad |
| `Description` | VARCHAR(500) | Descripción de la actividad |
| `CreatedAt` | DATETIME | Fecha de creación |
| `UpdatedAt` | DATETIME | Fecha de última actualización |

**Índices:**
- Primary Key: `Id`
- Index: `idx_activity_date` (en la columna `ActivityDate`)

## 📝 Ejemplos de Uso

### Crear una actividad con cURL

```bash
curl -X POST http://localhost:5000/api/activities ^
  -H "Content-Type: application/json" ^
  -d "{\"activityDate\":\"2025-12-15T15:00:00\",\"description\":\"Tarea importante\"}"
```

### Obtener actividades de una fecha con cURL

```bash
curl -X GET "http://localhost:5000/api/activities/by-date?date=2025-12-15"
```

### Actualizar una actividad con cURL

```bash
curl -X PUT http://localhost:5000/api/activities/1 ^
  -H "Content-Type: application/json" ^
  -d "{\"activityDate\":\"2025-12-15T16:00:00\",\"description\":\"Tarea actualizada\"}"
```

### Eliminar una actividad con cURL

```bash
curl -X DELETE http://localhost:5000/api/activities/1
```

## 🔒 CORS

La API permite solicitudes desde cualquier origen (para desarrollo). Está configurado en `Program.cs`:

```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", builder =>
    {
        builder.AllowAnyOrigin()
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});
```

Para producción, cambia esto para permitir solo orígenes específicos.

## 📊 Swagger/OpenAPI

La API incluye Swagger para documentación interactiva:

- **URL**: `http://localhost:5000/swagger`
- Puedes probar todos los endpoints directamente desde la interfaz web

## 🛠�?Desarrollo

### Agregar una nueva migración

```bash
dotnet ef migrations add MigrationName
```

### Aplicar migraciones

```bash
dotnet ef database update
```

### Ver la cadena de conexión usada

Los logs mostrarán la cadena de conexión en modo Development.

## 🐛 Solución de problemas

### Error: "Unable to connect to MySQL server"

1. Asegúrate de que MySQL está ejecutándose
2. Verifica las credenciales en `appsettings.json`
3. Revisa que el puerto 3306 está disponible

### Error: "The database 'GestorActDiarias' does not exist"

1. Ejecuta el script SQL: `Scripts/script.sql`
2. O deja que Entity Framework cree la base de datos automáticamente al ejecutar la aplicación

### Error: "Microsoft.EntityFrameworkCore.DbUpdateException"

1. Asegúrate de que la descripción no sea vacía
2. Verifica que `ActivityDate` sea una fecha válida

## 📦 Dependencias

- **Microsoft.EntityFrameworkCore**: 8.0.0
- **Pomelo.EntityFrameworkCore.MySql**: 8.0.0
- **Swashbuckle.AspNetCore**: 6.4.6

## 🚀 Próximos pasos

- [ ] Agregar autenticación (JWT)
- [ ] Agregar validación avanzada
- [ ] Agregar logging más detallado
- [ ] Agregar caché
- [ ] Agregar paginación en endpoints GET
- [ ] Agregar filtros avanzados por fecha

## 📄 Licencia

Este proyecto es parte del curso de generación de código.

## 👨‍�?Autor

Generado automáticamente para el curso de generación de código.

---

**¿Preguntas o problemas?** Revisa los logs y asegúrate de que MySQL está ejecutándose correctamente.
##Descomprimir este archivo fuera de la carpeta del proyecto
CursoGeneracionCodigo.rar