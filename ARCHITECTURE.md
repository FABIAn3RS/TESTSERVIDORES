# Guía de Arquitectura: Proyecto API Único (Clean Architecture + Vertical Slices + CQRS)

Esta guía explica la estructura y las directrices para el diseño y desarrollo de la API basada en **Clean Architecture** (Arquitectura Limpia) combinada con **Vertical Slices** (Rebanadas Verticales) y **CQRS** (Command Query Responsibility Segregation) dentro de un **único proyecto de API** en .NET 10.

---

## 1. Principios de Diseño

1. **Proyecto Único (Single Project)**: Reducimos la complejidad de múltiples proyectos `.csproj`. Toda la lógica está agrupada en carpetas lógicas que representan las capas de Clean Architecture y las rebanadas verticales (Features).
2. **Slices Verticales (Vertical Slices)**: En lugar de organizar el código puramente por capas técnicas (donde cambiar una funcionalidad requiere editar 4 proyectos), agrupamos el código por **Funcionalidad (Feature)**. Cada Feature contiene su Command/Query, Handler, DTOs y validaciones.
3. **CQRS**: Separamos las operaciones de escritura (Commands) que cambian el estado del sistema, de las operaciones de lectura (Queries) que solo retornan información sin efectos secundarios.
4. **Modelo de Dominio Rico (DDD)**: El núcleo del negocio se modela utilizando **Entidades** y **Objetos de Valor (Value Objects)**, encapsulando las reglas de negocio y manteniendo los estados válidos de manera consistente.
5. **Pattern Result**: En lugar de lanzar excepciones para flujos de control de negocio o errores de validación, retornamos objetos `Result` que indican de forma explícita si la operación fue exitosa o falló y por qué.

---

## 2. Estructura de Carpetas

A continuación se detalla cómo está estructurado el proyecto [Api](file:///C:/Users/Virus/Downloads/TESTING/Api/Api.csproj):

```text
Api/
│
├── Domain/                           # Capa de Dominio (Reglas de negocio puras, sin dependencias externas)
│   ├── Common/                       # Componentes base del Dominio
│   │   ├── Entity.cs                 # Clase base para Entidades con Identidad
│   │   ├── ValueObject.cs            # Clase base para Objetos de Valor (igualdad por propiedades)
│   │   ├── Error.cs                  # Representación de un error de negocio
│   │   └── Result.cs                 # Encapsulación de éxito/falla y retornos de dominio
│   ├── Entities/                     # Entidades del Dominio (Ej. Product, User)
│   └── ValueObjects/                 # Objetos de Valor del Dominio (Ej. Price, Email)
│
├── Application/                      # Capa de Aplicación (Orquestación del flujo de datos y CQRS)
│   ├── Common/                       # Abstracciones y componentes compartidos
│   │   ├── Data/                     # Interfaces de persistencia
│   │   │   └── IApplicationDbContext.cs
│   │   └── Messaging/                # Contratos bases para CQRS con MediatR
│   │       ├── ICommand.cs
│   │       ├── IQuery.cs
│   │       ├── ICommandHandler.cs
│   │       └── IQueryHandler.cs
│   └── Features/                     # Rebanadas Verticales agrupadas por Dominio
│       ├── Products/                 # Funcionalidades del módulo de Productos (ej. CreateProduct, GetProductById)
│       └── Users/                    # Funcionalidades del módulo de Usuarios
│           ├── Commands/             # Acciones que modifican estado (Escrituras)
│           │   └── CreateUser/       # Feature: Crear Usuario
│           │       ├── CreateUserCommand.cs
│           │       └── CreateUserCommandHandler.cs
│           └── Queries/              # Acciones que retornan datos (Lecturas)
│               └── GetUserById/      # Feature: Obtener Usuario por ID
│                   ├── GetUserByIdQuery.cs
│                   ├── GetUserByIdQueryHandler.cs
│                   └── UserResponse.cs
│
├── Infrastructure/                   # Capa de Infraestructura (Implementación de detalles técnicos)
│   ├── Data/                         # Implementación de EF Core y mapeos de BD
│   │   └── AppDbContext.cs           # DbContext con mapeos específicos (Owned Types, etc.)
│   └── External/                     # Servicios externos (Ej. APIs, Email, Service Bus)
│
└── Controllers/                      # Capa de Presentación (Controladores API tradicionales)
    ├── ApiController.cs              # Controlador base con mapeo automático de Result a ProblemDetails
    ├── ProductsController.cs         # Controlador de Productos que despacha a MediatR
    └── UsersController.cs            # Controlador de Usuarios que despacha a MediatR
```

---

## 3. Capa de Dominio (Domain)

El dominio contiene las reglas de negocio puras y es independiente de cualquier base de datos o tecnología externa.

### Componentes Base
*   [Entity.cs](file:///C:/Users/Virus/Downloads/TESTING/Api/Domain/Common/Entity.cs): Define la identidad de los objetos de negocio. Compara entidades basadas en su propiedad `Id`.
*   [ValueObject.cs](file:///C:/Users/Virus/Downloads/TESTING/Api/Domain/Common/ValueObject.cs): Define objetos que no tienen identidad propia y se comparan basándose en sus valores/atributos.
*   [Error.cs](file:///C:/Users/Virus/Downloads/TESTING/Api/Domain/Common/Error.cs) y [Result.cs](file:///C:/Users/Virus/Downloads/TESTING/Api/Domain/Common/Result.cs): Implementación del *Result Pattern* para manejar retornos de forma segura y libre de excepciones inesperadas.

### Entidades y Objetos de Valor
*   **Producto & Precio**:
    *   [Price.cs](file:///C:/Users/Virus/Downloads/TESTING/Api/Domain/ValueObjects/Price.cs): Encapsula el monto (`Amount`) y la moneda (`Currency`) con reglas de precios no negativos y monedas ISO válidas.
    *   [Product.cs](file:///C:/Users/Virus/Downloads/TESTING/Api/Domain/Entities/Product.cs): Entidad producto que utiliza el objeto de valor `Price`.
*   **Usuario & Correo Electrónico**:
    *   [Email.cs](file:///C:/Users/Virus/Downloads/TESTING/Api/Domain/ValueObjects/Email.cs): Objeto de valor que encapsula la validación sintáctica de un correo electrónico mediante expresiones regulares y lo normaliza a minúsculas.
    *   [User.cs](file:///C:/Users/Virus/Downloads/TESTING/Api/Domain/Entities/User.cs): Entidad de usuario (con propiedades `FirstName` (nombre), `LastName` (apellido) e `Email`) que encapsula las validaciones de nombres requeridos.

---

## 4. Capa de Aplicación (Application)

Implementa los casos de uso del sistema estructurados como **Vertical Slices** y despachados usando CQRS a través de MediatR.

### Base de CQRS
Definido en [Application/Common/Messaging/](file:///C:/Users/Virus/Downloads/TESTING/Api/Application/Common/Messaging/):
*   [ICommand.cs](file:///C:/Users/Virus/Downloads/TESTING/Api/Application/Common/Messaging/ICommand.cs) e [ICommandHandler.cs](file:///C:/Users/Virus/Downloads/TESTING/Api/Application/Common/Messaging/ICommandHandler.cs): Operaciones de escritura.
*   [IQuery.cs](file:///C:/Users/Virus/Downloads/TESTING/Api/Application/Common/Messaging/IQuery.cs) e [IQueryHandler.cs](file:///C:/Users/Virus/Downloads/TESTING/Api/Application/Common/Messaging/IQueryHandler.cs): Operaciones de lectura.

### Rebanadas Verticales de Usuario (Users Slices)
*   **Crear Usuario**:
    *   [CreateUserCommand.cs](file:///C:/Users/Virus/Downloads/TESTING/Api/Application/Features/Users/Commands/CreateUser/CreateUserCommand.cs): Entrada con los datos de creación (`FirstName`, `LastName`, `Email`).
    *   [CreateUserCommandHandler.cs](file:///C:/Users/Virus/Downloads/TESTING/Api/Application/Features/Users/Commands/CreateUser/CreateUserCommandHandler.cs): Ejecuta la validación sintáctica del correo, verifica en base de datos que el correo electrónico sea único, crea la entidad `User` y la persiste.
*   **Obtener Usuario por ID**:
    *   [GetUserByIdQuery.cs](file:///C:/Users/Virus/Downloads/TESTING/Api/Application/Features/Users/Queries/GetUserById/GetUserByIdQuery.cs): Parámetro de búsqueda `Id`.
    *   [UserResponse.cs](file:///C:/Users/Virus/Downloads/TESTING/Api/Application/Features/Users/Queries/GetUserById/UserResponse.cs): DTO inmutable plano de salida.
    *   [GetUserByIdQueryHandler.cs](file:///C:/Users/Virus/Downloads/TESTING/Api/Application/Features/Users/Queries/GetUserById/GetUserByIdQueryHandler.cs): Carga de datos no trackeados (`AsNoTracking()`) y mapeo a DTO.

---

## 5. Capa de Infraestructura (Infrastructure)

Implementación del almacenamiento físico y detalles de configuración.

### Persistencia y Mapeo en EF Core
*   [IApplicationDbContext.cs](file:///C:/Users/Virus/Downloads/TESTING/Api/Application/Common/Data/IApplicationDbContext.cs) define las colecciones `Products` y `Users`.
*   [AppDbContext.cs](file:///C:/Users/Virus/Downloads/TESTING/Api/Infrastructure/Data/AppDbContext.cs) implementa las colecciones y configura el comportamiento relacional:
    *   `OwnsOne` para `Price` (mapeando columnas `PriceAmount` y `PriceCurrency`).
    *   `OwnsOne` para `Email` (mapeando columna `Email` con longitud máxima 255 caracteres y un **Índice Único** para forzar unicidad a nivel base de datos).

---

## 6. Capa de Presentación (Controllers/Endpoints)

*   [ApiController.cs](file:///C:/Users/Virus/Downloads/TESTING/Api/Controllers/ApiController.cs): Centraliza el tratamiento de respuestas `Result` y mapea los errores a respuestas estándar `ProblemDetails`.
*   [ProductsController.cs](file:///C:/Users/Virus/Downloads/TESTING/Api/Controllers/ProductsController.cs): Controlador REST para Productos.
*   [UsersController.cs](file:///C:/Users/Virus/Downloads/TESTING/Api/Controllers/UsersController.cs): Controlador REST para Usuarios que expone los métodos `POST` y `GET`.

---

## 7. Registro de Dependencias

Configurado en [Program.cs](file:///C:/Users/Virus/Downloads/TESTING/Api/Program.cs):
*   Inyección de `AppDbContext` con base de datos en memoria.
*   Resolución de `IApplicationDbContext` para desacoplamiento en los Handlers.
*   Escaneo automático de handlers de MediatR.
