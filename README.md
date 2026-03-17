# TechnicalTest API

API REST desarrollada con **ASP.NET Core 8**, **Entity Framework Core** y **PostgreSQL**.

## Tecnologías usadas

- ASP.NET Core 8
- Entity Framework Core
- PostgreSQL
- Swagger / OpenAPI

## Requisitos

- .NET 8 SDK
- PostgreSQL

## Configuración

Actualizar la cadena de conexión en `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=technical_test_db;Username=postgres;Password=postgres123"
  }
}
```

## Ejecutar el proyecto

```bash
dotnet run
```

## Swagger

La documentación de la API estará disponible en:

```
http://localhost:5222/swagger
```

## Endpoints principales

### Enterprises
- `POST /api/Enterprises`
- `GET /api/Enterprises`
- `GET /api/Enterprises/{id}`
- `PATCH /api/Enterprises/{id}`
- `GET /api/Enterprises/by-nit/{nit}`
- `GET /api/Enterprises/{id}/codes`

### Codes
- `POST /api/Codes`
- `GET /api/Codes`
- `GET /api/Codes/{id}`
- `PATCH /api/Codes/{id}`
- `GET /api/Codes/{id}/enterprise`