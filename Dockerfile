FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

WORKDIR /app

# Copiar archivos de proyecto
COPY GestorActDiariasAPI.csproj .
RUN dotnet restore

# Copiar código fuente
COPY . .

# Build
RUN dotnet build -c Release -o out

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0

WORKDIR /app

COPY --from=build /app/out .

# Exponer puertos
EXPOSE 5000 5001

# Healthcheck
HEALTHCHECK --interval=30s --timeout=3s --start-period=5s --retries=3 \
  CMD curl -f http://localhost:5000/health || exit 1

# Ejecutar aplicación
ENTRYPOINT ["dotnet", "GestorActDiariasAPI.dll"]
