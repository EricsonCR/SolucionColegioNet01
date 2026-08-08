# TS-IAM-001 — Consultar roles activos

## Tipo

Historia técnica habilitadora.

## Módulo

Identity and Access Management (IAM).

## Prioridad

P0 — Crítica.

## Objetivo

Validar el flujo completo de consulta desde la API hasta SQL Server, respetando la arquitectura por capas.

## Historia de usuario

Como administrador del sistema, quiero consultar el catálogo de roles activos, para poder seleccionar un rol al crear usuarios posteriormente.

## Criterios de aceptación

- Existe una operación HTTP `GET /api/roles`.
- La respuesta exitosa es `200 OK`.
- Retorna únicamente roles activos.
- Los roles se ordenan alfabéticamente por nombre.
- Cada elemento expone `id`, `name` y `description`.
- Si no existen roles activos, responde una lista vacía.
- El controller no consulta `AppDbContext` directamente.
- El flujo atraviesa API, Application, Persistence y SQL Server.
- La consulta es asíncrona y admite `CancellationToken`.
- La consulta no modifica datos.

## Fuera del alcance

- JWT y autorización.
- Crear, editar o desactivar roles.
- Migraciones.
- Pruebas automatizadas; se planificarán antes de cerrar la historia.

## Estado

In Progress.