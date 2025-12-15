# Guía de Instalación y Ejecución - GestorActDiariasAPI

## 🎯 Inicio Rápido

### Paso 1: Instalar dependencias

```bash
cd C:\CursoGeneracionCodigo\GestorActDiariasAPI
dotnet restore
```

### Paso 2: Crear la base de datos

**Opción A: Script SQL (Recomendado)**

1. Abre MySQL desde línea de comandos o una herramienta como MySQL Workbench
2. Ejecuta el script:

```bash
mysql -u root -p < Scripts\script.sql
```

O manualmente:
1. Abre MySQL Workbench
2. Nueva conexión (localhost, puerto 3306, usuario: root)
3. Copia y pega el contenido de `Scripts/script.sql`
4. Ejecuta (Ctrl+Enter)

**Opción B: Entity Framework Core (Automático)**

La base de datos se creará automáticamente cuando ejecutes la aplicación por primera vez.

### Paso 3: Ejecutar la aplicación

```bash
dotnet run
```

**Resultado esperado:**
```
info: Microsoft.Hosting.Lifetime[14]
      Now listening on: http://localhost:5000
info: Microsoft.Hosting.Lifetime[0]
      Application started. Press Ctrl+C to exit.
```

### Paso 4: Probar la API

Abre en el navegador:
```
http://localhost:5000/swagger
```

O con cURL:
```bash
curl http://localhost:5000/api/activities
```

## 📋 Verificación de Requisitos

Antes de empezar, verifica:

### ✅ .NET SDK 8.0

```bash
dotnet --version
```

Debe mostrar una versión 8.x.x o superior.

### ✅ MySQL Server

```bash
mysql --version
```

Debe estar instalado y en ejecución.

Verifica que está ejecutándose:
- **Windows**: Services (services.msc) → MySQL80
- **Linux**: `sudo systemctl status mysql`
- **macOS**: `brew services list | grep mysql`

## 🔧 Configuración Detallada

### Archivo: appsettings.json

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "DefaultConnection": "server=localhost;port=3306;database=GestorActDiarias;user=root;password=root;"
  }
}
```

**Modifica si es necesario:**
- `server`: Hostname del servidor MySQL
- `port`: Puerto MySQL (3306 por defecto)
- `database`: Nombre de la base de datos
- `user`: Usuario MySQL
- `password`: Contraseña del usuario

### Puertos

- **API HTTP**: 5000
- **API HTTPS**: 5001
- **MySQL**: 3306
- **Swagger**: 5000/swagger

Si estos puertos están en uso, puedes cambiarlos en `Properties/launchSettings.json`.

## 🐛 Solución de Problemas Comunes

### ❌ "Unable to connect to MySQL server"

**Solución:**
1. Verifica que MySQL está ejecutándose
2. Prueba la conexión:
   ```bash
   mysql -u root -p
   ```
3. Si te pide contraseña pero no tienes, usa: `mysql -u root`
4. Actualiza las credenciales en `appsettings.json`

### ❌ "The database 'GestorActDiarias' does not exist"

**Solución:**
1. Ejecuta el script SQL:
   ```bash
   mysql -u root -p < Scripts\script.sql
   ```
2. O deja que EF Core lo cree automáticamente ejecutando `dotnet run`

### ❌ "Connection timeout"

**Solución:**
1. Reinicia MySQL
   ```bash
   # Windows
   net stop MySQL80
   net start MySQL80
   
   # Linux
   sudo systemctl restart mysql
   ```
2. Verifica que el puerto 3306 está disponible:
   ```bash
   netstat -ano | findstr :3306
   ```

### ❌ "Access denied for user 'root'@'localhost'"

**Solución:**
1. Verifica tu contraseña en `appsettings.json`
2. Reset de contraseña MySQL (si la olvidaste)
3. Asegúrate de que el usuario `root` existe:
   ```bash
   mysql -u root -p -e "SELECT user FROM mysql.user;"
   ```

### ❌ Error al ejecutar Script SQL

**Solución:**
1. Abre MySQL Workbench
2. Copia el contenido de `Scripts/script.sql`
3. Pega en la ventana de consulta
4. Ejecuta completo (Ctrl+Shift+Enter)

## 📊 Verificar Base de Datos

Una vez configurado, verifica que todo funciona:

```bash
mysql -u root -p -e "USE GestorActDiarias; SHOW TABLES; SELECT COUNT(*) FROM Activities;"
```

Deberías ver:
```
+-----------+
| Tables_in_GestorActDiarias |
+-----------+
| Activities |
+-----------+

COUNT(*): 11
```

## 🔄 Migraciones Entity Framework

Si necesitas gestionar migraciones:

```bash
# Ver migraciones aplicadas
dotnet ef migrations list

# Crear nueva migración
dotnet ef migrations add NombreMigracion

# Aplicar migraciones
dotnet ef database update

# Revertir última migración
dotnet ef database update NombreMigracionAnterior
```

## 📝 Próximos Pasos

1. ✅ Base de datos configurada
2. ✅ API ejecutándose
3. ✅ Endpoints disponibles
4. ⏭️ Conectar el frontend React (GestorActDiarias)
5. ⏭️ Probar integración completa

## 🚀 Conectar con Frontend React

Actualiza el archivo `.env` en el proyecto React:

```env
VITE_API_URL=http://localhost:5000/api
```

O si usas Docker:

```env
VITE_API_URL=http://gestor-api:5000/api
```

## 📞 Soporte

Revisa:
- `README.md` - Documentación general
- `Scripts/script.sql` - Estructura de base de datos
- Logs de consola - Información de ejecución

---

**¡Listo para usar!** 🎉
