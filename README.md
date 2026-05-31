# Library Management System

A comprehensive ASP.NET Core MVC application for managing library operations with Clean Architecture principles.

## Project Overview

This is a multi-layered library management system built with Clean Architecture using ASP.NET Core MVC. It allows users to browse books, manage borrowing, and admins to manage the library inventory.

## Architecture Layers

The project is organized into four distinct layers:

### 1. **Domain Layer** (`LibraryManagement.Domain`)
- Contains core business entities
- Defines repository interfaces
- Houses business rules and domain logic interfaces
- **Entities:**
  - `Book` - Represents library books
  - `Author` - Book authors
  - `Category` - Book categories
  - `BorrowRecord` - Tracks book borrowing
  - `AppUser` - System users with roles

### 2. **Application Layer** (`LibraryManagement.Application`)
- Contains business logic and service interfaces
- Data Transfer Objects (DTOs) for inter-layer communication
- Service implementations for CRUD operations
- **Services:**
  - `BookService` - Book management
  - `AuthorService` - Author management
  - `CategoryService` - Category management
  - `BorrowService` - Book borrowing logic
  - `AuthService` - User authentication

### 3. **Infrastructure Layer** (`LibraryManagement.Infrastructure`)
- EF Core implementation with PostgreSQL
- Repository pattern implementations
- Unit of Work pattern
- Database context and migrations
- **Components:**
  - `AppDbContext` - EF Core database context
  - `Repository` classes - Data access layer
  - `UnitOfWork` - Coordinate multiple repositories

### 4. **Presentation Layer** (`LibraryManagement.Presentation`)
- ASP.NET Core MVC controllers
- Razor Views with Bootstrap styling
- Session-based authentication
- ViewModels for view data binding

## Technologies Used

- **Framework:** ASP.NET Core MVC (latest)
- **Database:** PostgreSQL
- **ORM:** Entity Framework Core
- **UI Framework:** Bootstrap 5
- **Authentication:** Session-based with SHA256 password hashing
- **Language:** C# 12

## Database Setup

### Connection String
Update `appsettings.json` with your PostgreSQL connection:
```json
"ConnectionStrings": {
  "PostgreSQL": "Host=localhost;Port=5432;Database=LibraryManagement;Username=postgres;Password=your_password"
}
```

### Creating the Database

1. **Apply Migrations:**
   ```bash
   cd LibraryManagement.Presentation
   dotnet ef database update
   ```

2. **Seed Data:**
   - Admin user: `admin` / `Admin123!`
   - Sample user: `user1` / `User123!`
   - Default categories and books

## Features

### User Features
- **Browse Books** - Search and filter books by title and category
- **View Details** - See complete book information
- **Borrow Books** - Check out available books
- **Return Books** - Return borrowed books
- **My Books** - View currently borrowed items
- **User Registration** - Create new user accounts

### Admin Features
- **Manage Books** - CRUD operations for books
- **Manage Authors** - Add, edit, delete authors
- **Manage Categories** - Organize books by category
- **View Statistics** - Monitor library inventory and borrowing
- **View All Borrows** - Track all borrowing transactions
- **User Management** - Manage user roles

## Key Business Rules

1. **Book Availability** - Books can only be borrowed if copies are available
2. **Single Borrow** - A user cannot borrow the same book twice simultaneously
3. **Automatic Tracking** - Available copies decrease on borrow, increase on return
4. **Status Management** - Books track borrowing status (Borrowed/Returned)
5. **Date Constraints** - Return dates are recorded on book return

## Running the Application

### Prerequisites
- .NET 10.0 or later
- PostgreSQL 12 or later running on `localhost:5432`
- Git (for cloning)

### Quick Start (Terminal Instructions)

1. **Navigate to Project Directory:**
   ```bash
   cd /Users/user/Desktop/DOTNET/30.05.2026/Exam/LibraryManagement
   ```

2. **Restore Dependencies:**
   ```bash
   dotnet restore
   ```

3. **Update Database (if needed):**
   ```bash
   cd LibraryManagement.Presentation
   dotnet ef database update
   ```

4. **Run the Application (with terminal output):**
   ```bash
   dotnet run
   ```
   
   **You should see output like:**
   ```
   Using launch settings from LibraryManagement.Presentation/Properties/launchSettings.json...
   [HH:MM:SS INF] User profile is available...
   [HH:MM:SS INF] Executed DbCommand...
   [HH:MM:SS INF] No migrations were applied. The database is already up to date.
   ...
   ```

5. **Access the Application:**
   
   Open your browser and navigate to:
   ```
   https://localhost:5225
   ```
   
   Or HTTP:
   ```
   http://localhost:5225
   ```

### Viewing Live Terminal Output

While the application is running, you'll see real-time logs in the terminal:

- **Database Operations** - Shows SQL queries being executed
- **Request Logging** - Displays incoming HTTP requests
- **Application Startup** - Shows initialization messages
- **Errors** - Any runtime errors appear in red

Example output:
```
[11:43:10 INF] Request starting HTTP/1.1 GET http://localhost:5225/ - null null
[11:43:10 INF] Executing endpoint 'LibraryManagement.Presentation.Controllers.HomeController.Index'
[11:43:10 INF] Executed DbCommand (7ms) [Parameters=[]] SELECT * FROM Books...
[11:43:10 INF] Request finished HTTP/1.1 GET http://localhost:5225/ - 200 OK
```

### Port Already in Use Error

If you get `Address already in use` error, kill the existing process:

**Mac/Linux:**
```bash
lsof -i :5225 | grep -v COMMAND | awk '{print $2}' | xargs kill -9
```

**Windows:**
```cmd
netstat -ano | findstr :5225
taskkill /PID <PID> /F
```

Then run `dotnet run` again.

## Default Credentials

**Admin Account:**
- Username: `admin`
- Password: `Admin123!`
- Role: Admin

**User Account:**
- Username: `user1`
- Password: `User123!`
- Role: User

## Project Structure

```
LibraryManagement/
├── LibraryManagement.Domain/
│   ├── Entities/
│   └── Interfaces/
├── LibraryManagement.Application/
│   ├── DTOs/
│   ├── Interfaces/
│   └── Services/
├── LibraryManagement.Infrastructure/
│   ├── Data/
│   └── Repositories/
├── LibraryManagement.Presentation/
│   ├── Controllers/
│   ├── Views/
│   ├── ViewModels/
│   └── Program.cs
└── README.md
```

## API Endpoints (Controllers)

### Home Controller
- `GET /` - Home page with statistics

### Books Controller
- `GET /books` - List all books with search/filter
- `GET /books/{id}` - Book details
- `POST /books/borrow/{id}` - Borrow a book
- `GET /books/mybooks` - User's borrowed books
- `POST /books/return/{id}` - Return a book
- `GET /books/create` - Create book form (Admin)
- `POST /books/create` - Create new book (Admin)
- `GET /books/edit/{id}` - Edit book form (Admin)
- `POST /books/edit/{id}` - Update book (Admin)
- `GET /books/delete/{id}` - Delete confirmation (Admin)
- `POST /books/delete/{id}` - Delete book (Admin)

### Auth Controller
- `GET /auth/register` - Registration form
- `POST /auth/register` - Register new user
- `GET /auth/login` - Login form
- `POST /auth/login` - Login user
- `GET /auth/logout` - Logout user

### Admin Controller
- `GET /admin/statistics` - Library statistics
- `GET /admin/authors` - List all authors
- `POST /admin/createauthor` - Create author
- `POST /admin/editauthor/{id}` - Update author
- `POST /admin/deleteauthor/{id}` - Delete author
- `GET /admin/categories` - List all categories
- `POST /admin/createcategory` - Create category
- `POST /admin/editcategory/{id}` - Update category
- `POST /admin/deletecategory/{id}` - Delete category
- `GET /admin/allborrows` - View all borrowing records

## Manual Mapping (No AutoMapper)

This project uses manual mapping between entities and DTOs without AutoMapper:

```csharp
// Example: Entity to DTO conversion in BookService
private BookDTO MapToDTO(Book book)
{
    return new BookDTO
    {
        Id = book.Id,
        Title = book.Title,
        ISBN = book.ISBN,
        AuthorId = book.AuthorId,
        AuthorName = book.Author?.Name ?? "Unknown",
        // ... other properties
    };
}
```

## Database Schema

### Key Tables

**AppUsers**
- UserId (PK)
- UserName (Unique)
- Email (Unique)
- PasswordHash
- Role (Admin/User)

**Books**
- BookId (PK)
- Title
- ISBN (Unique)
- AuthorId (FK)
- CategoryId (FK)
- TotalCopies
- AvailableCopies
- PublishedDate

**Authors**
- AuthorId (PK)
- Name
- Email
- Phone

**Categories**
- CategoryId (PK)
- Name
- Description

**BorrowRecords**
- BorrowId (PK)
- UserId (FK)
- BookId (FK)
- BorrowDate
- ReturnDate (nullable)
- Status

## Security Considerations

1. **Password Hashing** - SHA256 for password storage
2. **Session Authentication** - Server-side session management
3. **Authorization** - Role-based access control (Admin/User)
4. **CSRF Protection** - ValidateAntiForgeryToken on POST requests
5. **Input Validation** - Data annotations on DTOs
6. **SQL Injection Prevention** - Using parameterized EF Core queries

## Future Enhancements

- [ ] JWT-based authentication
- [ ] Email notifications for overdue books
- [ ] Fine calculation for late returns
- [ ] User dashboard with statistics
- [ ] Book rating and review system
- [ ] Advanced search with pagination
- [ ] API layer (REST endpoints)
- [ ] Unit and integration tests
- [ ] Logging and monitoring

## Troubleshooting

### Connection String Issues
Ensure PostgreSQL is running and credentials are correct in `appsettings.json`

### Migration Failed
```bash
# Remove last migration if needed
dotnet ef migrations remove

# Try again
dotnet ef database update
```

### Port Already in Use
The app runs on `https://localhost:5001` by default. Change in `launchSettings.json` if needed.

## Notes

- This project demonstrates Clean Architecture principles with clear separation of concerns
- All data mapping is done manually without AutoMapper
- Session-based authentication for simplicity (consider JWT for production)
- PostgreSQL is required - local database needed for development
- All seed data is created automatically on first run

## License

Educational project for exam purposes.
