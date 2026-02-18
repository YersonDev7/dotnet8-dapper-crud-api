# CRUD API (.NET 8) – Gestión de Clientes

API REST en **ASP.NET Core (.NET 8)** para administrar **Clientes**, sus **Teléfonos** y **Direcciones**, además de los catálogos de **Tipos de Documento** y **Géneros**.  
El acceso a datos se hace con **Dapper** sobre **SQL Server**, usando un patrón **Unit of Work** con transacciones.

---

## Stack / dependencias

- **.NET 8** (ASP.NET Core Web API)
- **SQL Server / SQL Express**
- **Dapper** (acceso a datos)
- **FluentValidation** (validaciones de DTOs)
- **Swashbuckle/Swagger** (documentación y prueba de endpoints)

---

## Estructura del repositorio

- `CRUD.Api`  
  Web API (controllers, swagger, DI).
- `CRUD.Customer.Domain`  
  Entidades (`Customer`, `Phone`, `Address`, `DocumentType`, `Gender`) e interfaces.
- `CRUD.Customer.Application`  
  DTOs y validadores (FluentValidation).
- `CRUD.Customer.Infrastructure`  
  Repositorios Dapper + `UnitOfWork`.
- `CRUD.Shared`  
  Utilidades compartidas (por ejemplo `DbConnectionFactory`).

---

## Requisitos

- **.NET SDK 8.x**
- **SQL Server** (LocalDB, Express o instancia completa)
- (Opcional) **Visual Studio 2022** / **Rider** / **VS Code**
