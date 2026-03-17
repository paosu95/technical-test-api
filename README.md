# TechnicalTest API

API REST desarrollada con ASP.NET Core 8, Entity Framework Core y PostgreSQL.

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
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=technical_test_db;Username=postgres;Password=postgres123"
}