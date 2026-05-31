# Library Management System - Setup Guide

## Quick Start

### Prerequisites
- .NET 10.0 SDK or later
- PostgreSQL 12 or later
- Visual Studio 2022, Visual Studio Code, or any .NET IDE

### Step-by-Step Setup

#### 1. Database Setup

First, ensure PostgreSQL is running and create a database:

```sql
-- Create database (if not exists)
CREATE DATABASE "LibraryManagement" OWNER postgres;
```

Or use pgAdmin GUI to create the database.

#### 2. Update Connection String

Edit `LibraryManagement.Presentation/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "PostgreSQL": "Host=localhost;Port=5432;Database=LibraryManagement;Username=postgres;Password=YOUR_PASSWORD"
  }
}
```

Replace `YOUR_PASSWORD` with your PostgreSQL password.

#### 3. Apply Migrations

Navigate to the Presentation project and apply migrations:

```bash
cd LibraryManagement.Presentation
dotnet ef database update
```

This will:
- Create all database tables
- Add seed data (admin and sample user)
- Populate default categories and books

#### 4. Build the Solution

```bash
cd ..
dotnet build
```

You should see "Build succeeded" with no errors.

#### 5. Run the Application

```bash
cd LibraryManagement.Presentation
dotnet run
```

The application will start on:
- **HTTP:** http://localhost:5000
- **HTTPS:** https://localhost:5001

#### 6. Access the Application

Open your browser and navigate to `https://localhost:5001`

## Test the Application

### Login with Default Accounts

**Admin Account:**
- URL: https://localhost:5001/auth/login
- Username: `admin`
- Password: `Admin123!`

**User Account:**
- URL: https://localhost:5001/auth/login
- Username: `user1`
- Password: `User123!`

### Features to Test

#### As Admin:
1. **Manage Books**
   - Go to Books → Create (top navigation)
   - Create a new book
   - Edit existing books
   - Delete books

2. **Manage Categories**
   - Go to Admin → Categories
   - Create, edit, delete categories

3. **Manage Authors**
   - Go to Admin → Authors
   - Create, edit, delete authors

4. **View Statistics**
   - Go to Admin → Statistics
   - See library statistics

#### As User:
1. **Browse Books**
   - Go to Books
   - Search by title or filter by category

2. **Borrow Books**
   - Click on a book's Details
   - Click "Borrow Book" button

3. **View My Books**
   - Click "My Books" in navigation
   - See borrowed books
   - Return books

## Project Structure

```
LibraryManagement/
├── LibraryManagement.Domain/          # Core business entities
│   ├── Entities/                      # Entity classes
│   └── Interfaces/                    # Repository & service interfaces
│
├── LibraryManagement.Application/     # Business logic
│   ├── DTOs/                          # Data transfer objects
│   ├── Interfaces/                    # Service interfaces
│   └── Services/                      # Service implementations
│
├── LibraryManagement.Infrastructure/  # Data access
│   ├── Data/                          # DbContext
│   ├── Repositories/                  # Repository implementations
│   └── Migrations/                    # EF Core migrations
│
├── LibraryManagement.Presentation/    # MVC UI
│   ├── Controllers/                   # MVC controllers
│   ├── Views/                         # Razor views
│   ├── ViewModels/                    # View models
│   ├── wwwroot/                       # Static files
│   └── Program.cs                     # Application startup
│
└── README.md                          # Full documentation
```

## Troubleshooting

### Connection Failed
**Problem:** "Failed to connect to PostgreSQL"

**Solution:**
1. Check PostgreSQL is running
2. Verify connection string in `appsettings.json`
3. Verify database name, username, and password
4. Test connection with:
   ```bash
   psql -h localhost -U postgres -d LibraryManagement
   ```

### Migration Failed
**Problem:** "No migrations found" or "Unable to create database"

**Solution:**
1. Delete the Migrations folder except `AppDbContextModelSnapshot.cs`
2. Create new migrations:
   ```bash
   cd LibraryManagement.Presentation
   dotnet ef migrations add InitialCreate --project ../LibraryManagement.Infrastructure
   dotnet ef database update
   ```

### Port 5001 Already in Use
**Problem:** "Cannot bind to https://localhost:5001"

**Solution:** Edit `Properties/launchSettings.json` and change the port number:
```json
"https": "https://localhost:5002"
```

### Build Errors
**Problem:** "Build failed" with compilation errors

**Solution:**
1. Ensure all projects reference correctly
2. Restore packages:
   ```bash
   dotnet restore
   ```
3. Clean build:
   ```bash
   dotnet clean
   dotnet build
   ```

## Clean Architecture Explanation

### Why Clean Architecture?

This project uses Clean Architecture to:
1. **Separate Concerns** - Each layer has a specific responsibility
2. **Testability** - Dependencies are injected, easier to unit test
3. **Maintainability** - Changes in one layer don't break others
4. **Scalability** - Easy to extend with new features

### Layer Dependencies

- **Presentation** depends on Application & Infrastructure
- **Application** depends on Domain only
- **Infrastructure** depends on Domain & Application
- **Domain** has no dependencies (core business logic)

### Manual Mapping (No AutoMapper)

All entity-to-DTO mapping is done manually for educational purposes:

```csharp
// In BookService.cs
private BookDTO MapToDTO(Book book)
{
    return new BookDTO
    {
        Id = book.Id,
        Title = book.Title,
        // ... map other properties
    };
}
```

## Database Schema Overview

### Core Tables

1. **AppUsers** - User accounts with roles
2. **Books** - Library books inventory
3. **Authors** - Book authors
4. **Categories** - Book categories
5. **BorrowRecords** - Borrowing transactions

### Key Relationships

- Book → Author (Many-to-One)
- Book → Category (Many-to-One)
- BorrowRecord → AppUser (Many-to-One)
- BorrowRecord → Book (Many-to-One)

## Development Notes

### Adding a New Feature

1. **Add Domain Model**
   - Create Entity in Domain/Entities/
   - Add Interface in Domain/Interfaces/

2. **Add Application Layer**
   - Create DTO in Application/DTOs/
   - Create Service Interface in Application/Interfaces/
   - Implement Service in Application/Services/

3. **Add Infrastructure**
   - Create Repository in Infrastructure/Repositories/
   - Implement the interface

4. **Add Presentation**
   - Create Controller in Presentation/Controllers/
   - Create Views in Presentation/Views/
   - Add ViewModel if needed

5. **Update Database**
   ```bash
   dotnet ef migrations add FeatureName
   dotnet ef database update
   ```

### Authentication & Authorization

- Session-based authentication (not stateless JWT)
- Passwords hashed with SHA256
- Role-based authorization (Admin/User)
- CSRF protection with `[ValidateAntiForgeryToken]`

## Performance Notes

- Include() for lazy loading prevention (eager loading)
- Indexing on UserName and Email
- Database connection pooling enabled

## Security Considerations

1. ✅ Password hashing (SHA256)
2. ✅ CSRF tokens on forms
3. ✅ Role-based authorization
4. ✅ Parameterized queries (EF Core)
5. ⚠️ Session-based auth (stateful - not ideal for APIs)

For production, consider:
- JWT/Bearer token authentication
- HTTPS only enforcement
- Content Security Policy headers
- Rate limiting
- Input validation and sanitization

## Next Steps

1. **Explore the Code** - Review how the layers interact
2. **Test Functionality** - Try all CRUD operations
3. **Modify Features** - Add new business logic
4. **Learn Clean Architecture** - Understand the benefits
5. **Expand Project** - Add new entities and features

## Support

- Check `README.md` for detailed API documentation
- Review controllers for endpoint examples
- Check Services for business logic implementation
- Review Repositories for data access patterns

## Useful Commands

```bash
# Build solution
dotnet build

# Run project
dotnet run

# Create migration
dotnet ef migrations add MigrationName --project ../LibraryManagement.Infrastructure

# Remove last migration
dotnet ef migrations remove --project ../LibraryManagement.Infrastructure

# Update database
dotnet ef database update --project ../LibraryManagement.Infrastructure

# View generated SQL
dotnet ef migrations script --project ../LibraryManagement.Infrastructure
```

## Completion Checklist

- [ ] PostgreSQL installed and running
- [ ] Database connection string updated
- [ ] Migrations applied successfully
- [ ] Application builds without errors
- [ ] Application runs on localhost:5001
- [ ] Can login with admin credentials
- [ ] Can browse and search books
- [ ] Can borrow and return books
- [ ] Can manage books as admin
- [ ] Statistics display correctly

Good luck with your exam! This project demonstrates professional ASP.NET Core development patterns.
