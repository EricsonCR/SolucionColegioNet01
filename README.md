# SolucionColegioNet01

Sistema web de gestión para un colegio de educación primaria.

## Tecnologías iniciales

- .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server

## Estructura

- `Login.Api`: capa de presentación HTTP.
- `Login.Application`: contratos y casos de uso.
- `Login.Domain`: entidades y reglas de negocio.
- `Login.Persistence`: acceso a datos con Entity Framework Core.
- `Login.Infrastructure`: integraciones futuras.

## Estado actual

La solución contiene la estructura inicial del microservicio de Login y la migración inicial de su base de datos.

## Compilación

```powershell
dotnet build