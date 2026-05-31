# LibraryManagement - Clean Architecture

## 📚 Project Structure

```
LibraryManagement/
│
├── LibraryManagement.Domain/
│   ├── Entities/
│   │   ├── Book.cs
│   │   ├── Author.cs
│   │   ├── Category.cs
│   │   ├── BorrowRecord.cs
│   │   └── AppUser.cs
│   │
│   └── Interfaces/ (Repository Contracts)
│       ├── IRepository.cs
│       ├── IBookRepository.cs
│       ├── IAuthorRepository.cs
│       ├── ICategoryRepository.cs
│       ├── IBorrowRecordRepository.cs
│       └── IUnitOfWork.cs
│
├── LibraryManagement.Application/
│   ├── DTOs/
│   │   ├── BookDTO.cs
│   │   ├── AuthorDTO.cs
│   │   ├── CategoryDTO.cs
│   │   ├── BorrowRecordDTO.cs
│   │   └── CreateBookDTO.cs
│   │
│   ├── Interfaces/ (Service Contracts)
│   │   ├── IBookService.cs
│   │   ├── IAuthorService.cs
│   │   ├── ICategoryService.cs
│   │   └── IBorrowService.cs
│   │
│   ├── Services/ (Service Implementations)
│   │   ├── BookService.cs
│   │   ├── AuthorService.cs
│   │   ├── CategoryService.cs
│   │   └── BorrowService.cs
│   │
│   └── Models/
│       └── PagedResult.cs
│
├── LibraryManagement.Infrastructure/
│   ├── Data/
│   │   └── AppDbContext.cs
│   │
│   ├── Repositories/ (Repository Implementations)
│   │   ├── Repository.cs (Base)
│   │   ├── BookRepository.cs
│   │   ├── AuthorRepository.cs
│   │   ├── CategoryRepository.cs
│   │   ├── BorrowRecordRepository.cs
│   │   └── UnitOfWork.cs
│   │
│   └── Migrations/
│       ├── 20260530171113_InitialCreate.cs
│       ├── 20260530171113_InitialCreate.Designer.cs
│       ├── 20260531060532_AddBookUrl.cs
│       ├── 20260531060532_AddBookUrl.Designer.cs
│       └── AppDbContextModelSnapshot.cs
│
├── LibraryManagement.Presentation/
│   ├── Controllers/
│   │   ├── HomeController.cs
│   │   ├── BooksController.cs
│   │   ├── AuthController.cs
│   │   └── AdminController.cs
│   │
│   ├── Views/
│   │   ├── Home/
│   │   ├── Books/
│   │   ├── Auth/
│   │   ├── Admin/
│   │   └── Shared/
│   │
│   ├── ViewModels/
│   │   ├── BookIndexViewModel.cs
│   │   └── StatisticsViewModel.cs
│   │
│   ├── wwwroot/
│   │   ├── css/
│   │   ├── js/
│   │   ├── lib/
│   │   └── images/
│   │
│   ├── Program.cs
│   └── appsettings.json
│
└── LibraryManagement.slnx
```

## 🏗️ Layer Responsibilities

### 1. **Domain Layer** (LibraryManagement.Domain)
Business logic and rules - pure C# with no external dependencies

**Entities/** - Core domain models
- `Book` - Book information and metadata
- `Author` - Author details
- `Category` - Book categories
- `BorrowRecord` - Tracking borrowed books
- `AppUser` - User accounts and roles

**Interfaces/** - Repository contracts
- `IRepository<T>` - Generic repository pattern
- `IBookRepository` - Book data access contract
- `IAuthorRepository` - Author data access contract
- `ICategoryRepository` - Category data access contract
- `IBorrowRecordRepository` - Borrow record data access contract
- `IUnitOfWork` - Transaction management contract

### 2. **Application Layer** (LibraryManagement.Application)
Business logic implementation and data transformation

**DTOs/** - Data Transfer Objects
- `BookDTO` - Book data for API responses
- `AuthorDTO` - Author data for API responses
- `CategoryDTO` - Category data for API responses
- `BorrowRecordDTO` - Borrow record data for API responses
- `CreateBookDTO` - DTO for book creation requests

**Interfaces/** - Service contracts
- `IBookService` - Book operations contract
- `IAuthorService` - Author operations contract
- `ICategoryService` - Category operations contract
- `IBorrowService` - Borrow operations contract

**Services/** - Service implementations
- `BookService` - Book business logic
- `AuthorService` - Author business logic
- `CategoryService` - Category business logic
- `BorrowService` - Borrow business logic

**Models/** - Application models
- `PagedResult<T>` - Pagination support for list queries

### 3. **Infrastructure Layer** (LibraryManagement.Infrastructure)
Database access and external service implementations

**Data/** - Entity Framework configuration
- `AppDbContext` - Database context with DbSets for all entities

**Repositories/** - Repository implementations
- `Repository<T>` - Generic repository base implementation
- `BookRepository` - Book data access implementation
- `AuthorRepository` - Author data access implementation
- `CategoryRepository` - Category data access implementation
- `BorrowRecordRepository` - Borrow record data access implementation
- `UnitOfWork` - Transaction management implementation

**Migrations/** - Database schema changes
- Migration files for database versioning

### 4. **Presentation Layer** (LibraryManagement.Presentation)
User interface and API endpoints

**Controllers/** - Route handlers
- `HomeController` - Home page and general routes
- `BooksController` - Book CRUD and search operations
- `AuthController` - User authentication and login
- `AdminController` - Admin dashboard and management

**Views/** - Razor templates (HTML/C#)
- Home/ - Home page views
- Books/ - Book listing, details, and management views
- Auth/ - Login, register, and auth-related views
- Admin/ - Admin dashboard and management views
- Shared/ - Shared layouts and components

**ViewModels/** - View-specific data models
- `BookIndexViewModel` - Data for book list page
- `StatisticsViewModel` - Dashboard statistics

**wwwroot/** - Static files
- css/ - Stylesheets
- js/ - JavaScript files
- lib/ - Third-party libraries (Bootstrap, jQuery, etc.)
- images/ - Images and icons

## 📊 Dependency Flow

```
Presentation Layer (Controllers, Views, ViewModels)
         ↓
Application Layer (DTOs, Services)
         ↓
Domain Layer (Entities, Repository Interfaces)
         ↓
Infrastructure Layer (DbContext, Repository Implementations)
         ↓
Database
```

**Key Rule**: Each layer only depends on layers below it. Higher layers cannot be referenced by lower layers.

## 🔄 Typical Request Flow

1. **User** interacts with the UI (View)
2. **Controller** receives the request
3. **Service** (Application layer) processes business logic
4. **Repository** (Infrastructure) accesses the database
5. **Database** returns data
6. **Service** transforms data to DTO
7. **Controller** returns response to **User**

## ✅ Best Practices

### Adding a New Entity
1. Create entity in `Domain/Entities/`
2. Create repository interface in `Domain/Interfaces/`
3. Create DTO in `Application/DTOs/`
4. Create service interface in `Application/Interfaces/`
5. Create service implementation in `Application/Services/`
6. Create repository implementation in `Infrastructure/Repositories/`
7. Update `AppDbContext` in `Infrastructure/Data/`
8. Create migration: `dotnet ef migrations add <MigrationName>`
9. Create controller in `Presentation/Controllers/`
10. Create views in `Presentation/Views/`
11. Create view model in `Presentation/ViewModels/` if needed

### Service Implementation Pattern
```csharp
public class BookService : IBookService
{
    private readonly IUnitOfWork _unitOfWork;
    
    public BookService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }
    
    public async Task<BookDTO> GetBookAsync(int id)
    {
        var book = await _unitOfWork.Books.GetByIdAsync(id);
        if (book == null) return null;
        
        return new BookDTO
        {
            Id = book.Id,
            Title = book.Title,
            // Map other properties...
        };
    }
}
```

### Dependency Injection (Program.cs)
```csharp
// Register repositories
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

// Register services
builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<IAuthorService, AuthorService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IBorrowService, BorrowService>();
```

## 🚀 Ready to Scale

This architecture supports:
- ✅ Unit testing (mock repositories and services)
- ✅ Multiple presentation layers (add APIs, WPF, etc.)
- ✅ Easy feature addition
- ✅ Team collaboration
- ✅ Maintenance and refactoring
