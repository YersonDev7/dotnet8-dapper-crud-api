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

---

## Configuración

La API lee la cadena de conexión desde:

- `CRUD.Api/appsettings.json`
- `CRUD.Api/appsettings.Development.json`
- o por variable de entorno: `ConnectionStrings__DefaultConnection`

Ejemplo (recomendado con Windows Auth / Integrated Security):

```bash
# PowerShell
$env:ConnectionStrings__DefaultConnection="Server=.\SQLEXPRESS;Database=CRUD;Trusted_Connection=True;TrustServerCertificate=True;"
```

> Nota: en este zip viene una cadena de conexión con usuario/clave hardcodeada. En un repo real, evita versionar credenciales y usa variables de entorno, User Secrets o un vault.

---

## Base de datos (SQL Server)

La capa `Infrastructure` consulta estas tablas (mínimo):

- `document_types (id, code, name, is_active)`
- `genders (id, code, name, is_active)`
- `customers (code, doc_type_id, doc_number, given_names, first_surname, second_surname, gender_id, birth_date, email, is_active, created_at, updated_at)`
- `customer_phones (id, customer_code, phone_type, phone_number, is_active)`
- `customer_addresses (id, customer_code, address_type, address_line, is_active)`

También se usan stored procedures:

- `sp_InsertCustomer` (retorna el `code` del cliente creado)
- `sp_InsertDocumentType` (retorna `id`)
- `sp_UpdateDocumentType` (update)
- `sp_InsertGender` (retorna `id`)
- `sp_UpdateGender` (update)

### Seed mínimo recomendado

Los validadores de cliente exigen que existan (activos) ciertos códigos:

- Tipos de documento: `RC`, `TI`, `CC`
- Géneros: los que definas (por ejemplo `M`, `F`, `O`)

Ejemplo de inserts (ajusta a tu esquema):

```sql
INSERT INTO document_types (code, name, is_active) VALUES
('RC','Registro Civil',1),
('TI','Tarjeta de Identidad',1),
('CC','Cédula de Ciudadanía',1);

INSERT INTO genders (code, name, is_active) VALUES
('M','Masculino',1),
('F','Femenino',1),
('O','Otro',1);
```

---

## Ejecutar el proyecto

Desde la raíz (donde está `CRUD.sln`):

```bash
dotnet restore
dotnet build
dotnet run --project CRUD.Api
```

Puertos por defecto (según `launchSettings.json`):

- HTTP: `http://localhost:5038`
- HTTPS: `https://localhost:7134`

Swagger (en Development):

- `https://localhost:7134/swagger`
- `http://localhost:5038/swagger`

---

## Endpoints principales

### Clientes (`/api/customers`)

- `GET /api/customers/{code}`  
  Obtiene un cliente activo (incluye teléfonos/direcciones activos).
- `POST /api/customers`  
  Crea un cliente (inserta teléfonos y direcciones).
- `PUT /api/customers/{code}`  
  Actualiza cliente + sincroniza teléfonos/direcciones (inactiva los que no vengan en el payload).
- `DELETE /api/customers/{code}`  
  Borrado lógico (inactiva cliente + teléfonos + direcciones).
- `GET /api/customers/searchName?name=...`  
  Búsqueda por nombre (LIKE) y orden A–Z.
- `GET /api/customers/search-by-document?document=...`  
  Búsqueda por doc (LIKE), orden desc.
- `GET /api/customers/search-by-birthday?start=YYYY-MM-DD&end=YYYY-MM-DD`  
  Nacidos en rango (orden por fecha asc).
- `GET /api/customers/reports/multiple-phones`  
  Reporte: clientes con más de 1 teléfono activo.
- `GET /api/customers/reports/multiple-addresses`  
  Reporte: clientes con más de 1 dirección (retorna la primera).

#### Ejemplo: crear cliente

```json
{
  "doc_type": "CC",
  "doc_number": "123456789",
  "given_names": "Juan Pablo",
  "first_surname": "Pérez",
  "second_surname": "Gómez",
  "gender": "M",
  "birth_date": "1990-05-10T00:00:00",
  "email": "juan.perez@mail.com",
  "phones": [
    { "phone_type": "CEL", "phone_number": "3001234567" }
  ],
  "addresses": [
    { "address_type": "CASA", "address_line": "Calle 123 # 45-67" }
  ]
}
```

#### Ejemplo: actualizar cliente

- Si `Phones`/`Addresses` traen `id > 0`, el sistema hace **update**.
- Si traen `id = 0` (o no viene), se considera **nuevo** y se inserta.
- Todo lo que exista en DB pero **no** venga en el payload se marca como `is_active = 0`.

```json
{
  "doc_type": "CC",
  "doc_number": "123456789",
  "given_names": "Juan Pablo",
  "first_surname": "Pérez",
  "second_surname": "Gómez",
  "gender": "M",
  "birth_date": "1990-05-10T00:00:00",
  "email": "juan.perez@mail.com",
  "is_active": true,
  "phones": [
    { "id": 10, "phone_type": "CEL", "phone_number": "3001234567" },
    { "id": 0,  "phone_type": "FIJO", "phone_number": "6011234567" }
  ],
  "addresses": [
    { "id": 5, "address_type": "CASA", "address_line": "Calle 123 # 45-67" }
  ],
  "created_at": "2026-01-01T00:00:00",
  "updated_at": "2026-01-01T00:00:00"
}
```

> Nota: aunque el DTO de update incluye `created_at/updated_at/is_active`, la implementación actual fija `updated_at = SYSDATETIME()` en SQL y fuerza `is_active = 1` en el `UPDATE` del cliente.

### Tipos de documento (`/api/documenttypes`)

- `GET /api/documenttypes`
- `POST /api/documenttypes`
- `PUT /api/documenttypes/{id}`
- `DELETE /api/documenttypes/{id}` (borrado lógico)

### Géneros (`/api/genders`)

- `GET /api/genders`
- `POST /api/genders`
- `PUT /api/genders/{id}`
- `DELETE /api/genders/{id}` (borrado lógico)

---

## Reglas de negocio / validaciones

En `CRUD.Customer.Application/Validators`:

- `doc_number`: numérico, **máx 11 dígitos**
- `given_names` y `first_surname`: obligatorios, **máx 30**
- `second_surname`: **máx 30**
- `email`: formato básico válido
- Debe existir **al menos 1 teléfono** y **1 dirección**
- `doc_type` y `gender` deben existir en catálogo (activos)
- Regla por edad y tipo de documento:
  - **≤ 7 años** → `RC`
  - **8 a 17 años** → `TI`
  - **≥ 18 años** → `CC`

---

## Troubleshooting

- **Login failed (SQL Server Error 18456)**  
  Verifica:
  - instancia/servidor (`Server=...`)
  - modo de autenticación (Windows vs SQL Auth)
  - usuario/clave y permisos sobre la BD `CRUD`

- **HTTPS certificate warning**  
  Ejecuta:
  ```bash
  dotnet dev-certs https --trust
  ```

- **Errores por stored procedures faltantes**  
  Asegúrate de crear `sp_InsertCustomer`, `sp_InsertDocumentType`, etc. (ver sección Base de datos).

---

## Notas

- En un repo real, agrega `.gitignore` para excluir `bin/`, `obj/` y archivos sensibles (`appsettings.*` con credenciales).
- Para producción, considera:
  - versionar scripts/migraciones (EF Migrations o scripts SQL)
  - usar `IConfiguration` + secrets manager
  - logs estructurados (Serilog) y health checks
