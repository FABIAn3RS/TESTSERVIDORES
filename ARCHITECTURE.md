# Guía de Arquitectura: Proyecto API Único (Clean Architecture + Vertical Slices + CQRS)

Esta guía explica la estructura y las directrices para el diseño y desarrollo de la API basada en **Clean Architecture** (Arquitectura Limpia) combinada con **Vertical Slices** (Rebanadas Verticales) y **CQRS** (Command Query Responsibility Segregation) dentro de un **único proyecto de API** en .NET 10, orquestado bajo la infraestructura de **.NET Aspire 13+**.

---

## 1. Principios de Diseño

1. **Proyecto Único (Single Project)**: Reducimos la complejidad de múltiples proyectos `.csproj`. Toda la lógica está agrupada en carpetas lógicas que representan las capas de Clean Architecture y las rebanadas verticales (Features).
2. **Slices Verticales de Archivo Único (Single-File Vertical Slices)**: Cada funcionalidad (Feature) se encapsula completamente en **un único archivo** que contiene su Controller Action (vía clase parcial del controlador), Command/Query, DTOs, Handler y lógicas de validación/mapeo asociadas. Esto maximiza la cohesión, minimiza la dispersión de archivos y simplifica el mantenimiento.
3. **CQRS**: Separamos las operaciones de escritura (Commands) que cambian el estado del sistema, de las operaciones de lectura (Queries) que solo retornan información sin efectos secundarios.
4. **Modelo de Dominio Rico (DDD) con Vogen**: El núcleo del negocio se modela utilizando **Entidades** y **Objetos de Valor (Value Objects)**. Los objetos de valor se implementan utilizando la biblioteca de generación de código **Vogen**, la cual genera structs/classes inmutables, con validación en tiempo de compilación y cero asignaciones de memoria adicionales.
5. **Pattern Result**: En lugar de lanzar excepciones para flujos de control de negocio o errores de validación, retornamos objetos `Result` que indican de forma explícita si la operación fue exitosa o falló y por qué.
6. **Orquestación con .NET Aspire 13+**: La API se orquesta en conjunto con bases de datos en contenedores persistentes usando Aspire AppHost. La inyección de dependencias de persistencia se realiza mediante clientes de componentes oficiales de Aspire.
7. **Controladores**: La capa de presentación expone sus endpoints mediante controladores estándar en la carpeta `/Controllers` (ProductsController y UsersController) declarados como clases parciales, delegando sus acciones directamente dentro de los archivos de cada Feature para mantener la estructura de Slice Vertical auto-contenido.

---

## 2. Estructura de Carpetas

A continuación se detalla cómo está estructurado el proyecto [Api](file:///C:/Users/Virus/Downloads/TESTING/Api/Api.csproj):

```text
Api/
│
├── Domain/                           # Capa de Dominio (Reglas de negocio puras, sin dependencias externas)
│   ├── Common/                       # Componentes base del Dominio
│   │   ├── Entity.cs                 # Clase base reutilizable para Entidades con Identidad
│   │   ├── Error.cs                  # Representación de un error de negocio
│   │   └── Result.cs                 # Encapsulación de éxito/falla y retornos de dominio
│   ├── Entities/                     # Entidades del Dominio (Ej. Product, User)
│   └── ValueObjects/                 # Objetos de Valor del Dominio generados con Vogen (Ej. Email, Sku, MoneyAmount, Currency)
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
│   └── Features/                     # Rebanadas Verticales de Archivo Único por Feature
│       ├── Products/                 # Funcionalidades del módulo de Productos
│       │   ├── Commands/
│       │   │   └── CreateProduct/
│       │   │       └── CreateProduct.cs  # Archivo único: Controller Action, Command, Validator y Handler
│       │   └── Queries/
│       │       └── GetProductById/
│       │           └── GetProductById.cs # Archivo único: Controller Action, Query, Validator, DTO (Response) y Handler
│       └── Users/                    # Funcionalidades del módulo de Usuarios
│           ├── Commands/
│           │   └── CreateUser/
│           │       └── CreateUser.cs     # Archivo único: Controller Action, Command, Validator y Handler
│           └── Queries/
│               ├── GetUserById/
│               │   └── GetUserById.cs    # Archivo único: Controller Action, Query, Validator, DTO (Response) y Handler
│               └── GetUsers/
│                   └── GetUsers.cs       # Archivo único: Controller Action, Query, Validator y Handler
│
├── Infrastructure/                   # Capa de Infraestructura (Implementación de detalles técnicos)
│   ├── Data/                         # Implementación de EF Core y mapeos de BD
│   │   ├── AppDbContext.cs           # DbContext con conversores de valor Vogen para persistencia directa
│   │   └── DbInitializer.cs          # Sembrado de datos (Seeds) automático con Bogus
│   └── External/                     # Servicios externos (Ej. APIs, Email, Service Bus)
│
└── Controllers/                      # Capa de Presentación (Controladores API tradicionales)
    ├── ApiController.cs              # Base con mapeo automático de Result a ProblemDetails (RFC 7807)
    ├── ProductsController.cs         # Controlador de Productos
    └── UsersController.cs            # Controlador de Usuarios (con GET api/users)
```

---

## 3. Capa de Dominio (Domain) y Vogen

El dominio contiene las reglas de negocio puras. Los objetos de valor son inmutables y se autovalidan en su construcción gracias a **Vogen**.

### Componentes Base
*   [Entity.cs](file:///C:/Users/Virus/Downloads/TESTING/Api/Domain/Common/Entity.cs): Clase base abstracta genérica que indica únicamente campos y comportamientos reutilizables para entidades con identidad (`Id`). No contiene lógica de objetos de valor manuales.
*   [Error.cs](file:///C:/Users/Virus/Downloads/TESTING/Api/Domain/Common/Error.cs) y [Result.cs](file:///C:/Users/Virus/Downloads/TESTING/Api/Domain/Common/Result.cs): Implementación del *Result Pattern* para flujos seguros de datos.

### Objetos de Valor Generados con Vogen
Implementados en `/Domain/ValueObjects/`:
*   [Email.cs](file:///C:/Users/Virus/Downloads/TESTING/Api/Domain/ValueObjects/Email.cs): Valida el formato del correo usando regex y lo convierte a minúsculas. Posee un método helper `TryCreate` para interactuar fluidamente con el `Result Pattern`.
*   [Sku.cs](file:///C:/Users/Virus/Downloads/TESTING/Api/Domain/ValueObjects/Sku.cs): Valida que el código de stock del producto no sea vacío.
*   [MoneyAmount.cs](file:///C:/Users/Virus/Downloads/TESTING/Api/Domain/ValueObjects/MoneyAmount.cs): Valida que el monto del producto no sea negativo.
*   [Currency.cs](file:///C:/Users/Virus/Downloads/TESTING/Api/Domain/ValueObjects/Currency.cs): Valida que el formato de moneda sea de exactamente 3 caracteres ISO (ej. USD).

### Entidades
*   [Product.cs](file:///C:/Users/Virus/Downloads/TESTING/Api/Domain/Entities/Product.cs): Utiliza los objetos de valor de Vogen `MoneyAmount`, `Currency` y `Sku`.
*   [User.cs](file:///C:/Users/Virus/Downloads/TESTING/Api/Domain/Entities/User.cs): Representa un usuario con `FirstName`, `LastName` e `Email`.

---

## 4. Capa de Aplicación (Application) y Features de Archivo Único

CQRS a través de MediatR y Vertical Slices. Cada Feature se define en un único archivo físico que agrupa todas sus clases asociadas:

*   **Crear Producto**:
    *   [CreateProduct.cs](file:///C:/Users/Virus/Downloads/TESTING/Api/Application/Features/Products/Commands/CreateProduct/CreateProduct.cs): Contiene la acción parcial del controlador `ProductsController`, el request record `CreateProductCommand`, la clase de validación `CreateProductCommandValidator` y su correspondiente `CreateProductCommandHandler`.
*   **Obtener Producto por ID**:
    *   [GetProductById.cs](file:///C:/Users/Virus/Downloads/TESTING/Api/Application/Features/Products/Queries/GetProductById/GetProductById.cs): Contiene la acción parcial del controlador `ProductsController`, la consulta `GetProductByIdQuery`, el validador `GetProductByIdQueryValidator`, el DTO de salida `ProductResponse` y su `GetProductByIdQueryHandler`.
*   **Crear Usuario**:
    *   [CreateUser.cs](file:///C:/Users/Virus/Downloads/TESTING/Api/Application/Features/Users/Commands/CreateUser/CreateUser.cs): Contiene la acción parcial del controlador `UsersController`, el comando `CreateUserCommand`, el validador `CreateUserCommandValidator` y su `CreateUserCommandHandler`.
*   **Obtener Usuario por ID**:
    *   [GetUserById.cs](file:///C:/Users/Virus/Downloads/TESTING/Api/Application/Features/Users/Queries/GetUserById/GetUserById.cs): Contiene la acción parcial del controlador `UsersController`, la consulta `GetUserByIdQuery`, el validador `GetUserByIdQueryValidator`, el DTO de salida `UserResponse` y su `GetUserByIdQueryHandler`.
*   **Listar Usuarios**:
    *   [GetUsers.cs](file:///C:/Users/Virus/Downloads/TESTING/Api/Application/Features/Users/Queries/GetUsers/GetUsers.cs): Contiene la acción parcial del controlador `UsersController`, la consulta `GetUsersQuery`, el validador `GetUsersQueryValidator` y su `GetUsersQueryHandler`.

---

## 5. Capa de Infraestructura (Infrastructure) y Persistencia

### Conversores de Valor en EF Core (Value Converters)
Para persistir los objetos de valor Vogen de forma transparente, se configuran conversores de base de datos en [AppDbContext.cs](file:///C:/Users/Virus/Downloads/TESTING/Api/Infrastructure/Data/AppDbContext.cs). 
Vogen genera de forma automática una clase anidada `EfCoreValueConverter` por cada objeto de valor que tenga configurado `conversions: Conversions.EfCoreValueConverter`.

Esto permite mapear los campos directamente como columnas primitivas en lugar de utilizar entidades relacionadas u Owned Types complejos:
```csharp
// Mapeo del Objeto de Valor Email (Vogen)
entity.Property(u => u.Email)
    .HasConversion<Email.EfCoreValueConverter>()
    .HasColumnName("Email")
    .HasMaxLength(255)
    .IsRequired();

// Creación de índices a nivel de base de datos directamente
entity.HasIndex(u => u.Email).IsUnique();
```

Del mismo modo, para la entidad `Product` mapeamos `Sku`, `PriceAmount` y `PriceCurrency` usando sus respectivos conversores.

### Sembrado de Datos Automático con Bogus (Seeds)
En [DbInitializer.cs](file:///C:/Users/Virus/Downloads/TESTING/Api/Infrastructure/Data/DbInitializer.cs) se implementa la lógica de inicialización y sembrado asíncrono.
Utilizando la biblioteca **Bogus**, generamos datos realistas de prueba en español si la base de datos se encuentra vacía:
```csharp
var userFaker = new Faker<User>("es")
    .CustomInstantiator(f =>
    {
        var firstName = f.Name.FirstName();
        var lastName = f.Name.LastName();
        var emailStr = f.Internet.Email(firstName, lastName);
        var email = Email.From(emailStr);

        return User.Create(firstName, lastName, email).Value;
    });

var users = userFaker.Generate(15);
context.Users.AddRange(users);
await context.SaveChangesAsync();
```

---

## 6. Registro de Dependencias y Orquestación con .NET Aspire 13+

El archivo [Program.cs](file:///C:/Users/Virus/Downloads/TESTING/Api/Program.cs) y la infraestructura se configuran de la siguiente manera:

1.  **Conexión SQL Server en Aspire**:
    En lugar de configurar cadenas de conexión manuales, registramos el DbContext utilizando el componente oficial de Aspire:
    ```csharp
    // Registra el DbContext buscando la referencia "bd" configurada en Api.AppHost (AppHost.cs)
    builder.AddSqlServerDbContext<AppDbContext>("bd");
    ```
2.  **Orquestación en AppHost**:
    El proyecto [AppHost.cs](file:///C:/Users/Virus/Downloads/TESTING/Api.AppHost/AppHost.cs) define el recurso de base de datos SQL Server y su enlace con la API:
    ```csharp
    var bd = builder.AddSqlServer("bdserver")
        .WithLifetime(ContainerLifetime.Persistent)
        .AddDatabase("bd");

    builder.AddProject<Projects.Api>("api")
        .WithExternalHttpEndpoints()
        .WithReference(bd)
        .WaitFor(bd);
    ```
3.  **Sembrado en el Arranque**:
    Al arrancar la aplicación, se resuelve el DbContext y se ejecuta la siembra de datos:
    ```csharp
    using (var scope = app.Services.CreateScope())
    {
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await DbInitializer.SeedAsync(context);
    }
    ```
