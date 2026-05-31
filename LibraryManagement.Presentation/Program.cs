using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using LibraryManagement.Infrastructure.Data;
using LibraryManagement.Domain.Interfaces;
using LibraryManagement.Infrastructure.Repositories;
using LibraryManagement.Application.Interfaces;
using LibraryManagement.Application.Services;
using LibraryManagement.Domain.Entities;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .WriteTo.Console()
    .WriteTo.File("logs/library-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

builder.Services.AddControllersWithViews();

var connectionString = builder.Configuration.GetConnectionString("PostgreSQL")
    ?? "Host=localhost;Port=5432;Database=LibraryManagement;Username=postgres;Password=28022001";

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddIdentity<AppUser, IdentityRole<int>>(options =>
{
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
    options.SignIn.RequireConfirmedAccount = false;
}).AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Auth/Login";
    options.AccessDeniedPath = "/Auth/Login";
    options.ExpireTimeSpan = TimeSpan.FromDays(7);
});

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<IAuthorService, AuthorService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IBorrowService, BorrowService>();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<int>>>();

        db.Database.Migrate();
        await SeedDataAsync(db, userManager, roleManager);
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Database initialization failed: {ex.Message}");
        Console.WriteLine("Make sure PostgreSQL is running and connection string is correct.");
        Console.WriteLine("Update connection string in appsettings.json");
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();

async Task SeedDataAsync(AppDbContext db, UserManager<AppUser> userManager, RoleManager<IdentityRole<int>> roleManager)
{
    if (!await roleManager.RoleExistsAsync("Admin"))
    {
        await roleManager.CreateAsync(new IdentityRole<int> { Name = "Admin" });
    }

    if (!await roleManager.RoleExistsAsync("User"))
    {
        await roleManager.CreateAsync(new IdentityRole<int> { Name = "User" });
    }

    if (!db.Users.Any())
    {
        var admin = new AppUser { UserName = "admin", Email = "admin@gmail.com" };
        var adminResult = await userManager.CreateAsync(admin, "Admin123!");
        if (adminResult.Succeeded)
        {
            await userManager.AddToRoleAsync(admin, "Admin");
        }

        var user1 = new AppUser { UserName = "user1", Email = "user1@gmail.com" };
        var result1 = await userManager.CreateAsync(user1, "User123!");
        if (result1.Succeeded)
        {
            await userManager.AddToRoleAsync(user1, "User");
        }

        var user2 = new AppUser { UserName = "user2", Email = "user2@gmail.com" };
        var result2 = await userManager.CreateAsync(user2, "User123!");
        if (result2.Succeeded)
        {
            await userManager.AddToRoleAsync(user2, "User");
        }

        var user3 = new AppUser { UserName = "user3", Email = "user3@gmail.com" };
        var result3 = await userManager.CreateAsync(user3, "User123!");
        if (result3.Succeeded)
        {
            await userManager.AddToRoleAsync(user3, "User");
        }
    }

    if (!db.Categories.Any())
    {
        db.Categories.AddRange(
            new Category { Name = "Fiction", Description = "Fictional stories and novels" },
            new Category { Name = "Science", Description = "Scientific and technical books" },
            new Category { Name = "History", Description = "Historical accounts and biographies" },
            new Category { Name = "Mystery", Description = "Mystery and thriller novels" },
            new Category { Name = "Romance", Description = "Romance and love stories" }
        );
        db.SaveChanges();
    }

    if (!db.Authors.Any())
    {
        db.Authors.AddRange(
            new Author { Name = "J.K. Rowling", Email = "jk@example.com", Phone = "1234567890" },
            new Author { Name = "Stephen Hawking", Email = "stephen@example.com", Phone = "0987654321" },
            new Author { Name = "George R.R. Martin", Email = "grrm@example.com", Phone = "1111111111" },
            new Author { Name = "Agatha Christie", Email = "agatha@example.com", Phone = "2222222222" },
            new Author { Name = "Jane Austen", Email = "jane@example.com", Phone = "3333333333" },
            new Author { Name = "Isaac Asimov", Email = "isaac@example.com", Phone = "4444444444" }
        );
        db.SaveChanges();
    }

    if (!db.Books.Any())
    {
        var booksData = new[]
        {
            new { Title = "Harry Potter and the Philosopher's Stone", ISBN = "9780747532699", AuthorName = "J.K. Rowling", CategoryName = "Fiction", Description = "Young wizard Harry Potter discovers he is famous in the magical world and begins his magical education at Hogwarts School. A captivating tale of friendship, magic, and adventure that has enchanted millions worldwide.", TotalCopies = 15, PublishedDate = new DateTime(1997, 6, 26, 0, 0, 0, DateTimeKind.Utc), CoverUrl = "https://covers.openlibrary.org/b/isbn/9780747532699-L.jpg", BookUrl = "https://www.goodreads.com/book/show/3.Harry_Potter_and_the_Philosopher_s_Stone" },
            new { Title = "The Hobbit", ISBN = "9780547928227", AuthorName = "J.R.R. Tolkien", CategoryName = "Fiction", Description = "Bilbo Baggins, a respectable hobbit, is swept into an unexpected adventure with a wizard and dwarves to reclaim their treasure. An epic fantasy quest filled with dragons, elves, and ancient magic.", TotalCopies = 10, PublishedDate = new DateTime(1937, 9, 21, 0, 0, 0, DateTimeKind.Utc), CoverUrl = "https://covers.openlibrary.org/b/isbn/9780547928227-L.jpg", BookUrl = "https://www.gutenberg.org/cache/epub/3825/pg3825.html" },
            new { Title = "1984", ISBN = "9780451524935", AuthorName = "George Orwell", CategoryName = "Fiction", Description = "A dystopian novel depicting a totalitarian society under constant surveillance. A powerful warning about the dangers of absolute government control and the importance of individual freedom.", TotalCopies = 12, PublishedDate = new DateTime(1949, 6, 8, 0, 0, 0, DateTimeKind.Utc), CoverUrl = "https://covers.openlibrary.org/b/isbn/9780451524935-L.jpg", BookUrl = "https://www.goodreads.com/book/show/40961427-1984" },
            new { Title = "Pride and Prejudice", ISBN = "9780141439518", AuthorName = "Jane Austen", CategoryName = "Romance", Description = "A romantic novel following Elizabeth Bennet as she navigates love and marriage in Georgian England. A witty exploration of social class, personal growth, and true love.", TotalCopies = 8, PublishedDate = new DateTime(1813, 1, 28, 0, 0, 0, DateTimeKind.Utc), CoverUrl = "https://covers.openlibrary.org/b/isbn/9780141439518-L.jpg", BookUrl = "https://www.gutenberg.org/cache/epub/1342/pg1342.html" },
            new { Title = "To Kill a Mockingbird", ISBN = "9780061120084", AuthorName = "Harper Lee", CategoryName = "Fiction", Description = "A classic American novel about racial injustice in the American South told through the eyes of a young girl named Scout. A powerful story about morality, courage, and the struggle for justice.", TotalCopies = 12, PublishedDate = new DateTime(1960, 7, 11, 0, 0, 0, DateTimeKind.Utc), CoverUrl = "https://covers.openlibrary.org/b/isbn/9780061120084-L.jpg", BookUrl = "https://www.goodreads.com/book/show/2657.To_Kill_a_Mockingbird" },
            new { Title = "The Great Gatsby", ISBN = "9780743273565", AuthorName = "F. Scott Fitzgerald", CategoryName = "Fiction", Description = "Set in the Jazz Age of the 1920s, this novel explores themes of love, wealth, and the American Dream through the tragic story of Jay Gatsby. A masterpiece of American literature.", TotalCopies = 9, PublishedDate = new DateTime(1925, 4, 10, 0, 0, 0, DateTimeKind.Utc), CoverUrl = "https://covers.openlibrary.org/b/isbn/9780743273565-L.jpg", BookUrl = "https://www.gutenberg.org/cache/epub/4671/pg4671.html" },
            new { Title = "Clean Code", ISBN = "9780132350884", AuthorName = "Robert C. Martin", CategoryName = "Science", Description = "A comprehensive guide to writing clean, maintainable code. Essential reading for professional software developers who want to improve code quality and become better craftsmen.", TotalCopies = 8, PublishedDate = new DateTime(2008, 8, 1, 0, 0, 0, DateTimeKind.Utc), CoverUrl = "https://covers.openlibrary.org/b/isbn/9780132350884-L.jpg", BookUrl = "https://www.goodreads.com/book/show/3735293-clean-code" },
            new { Title = "The Pragmatic Programmer", ISBN = "9780201616224", AuthorName = "Andrew Hunt", CategoryName = "Science", Description = "A must-read for software developers. Filled with practical advice, tips, and techniques for writing better code and becoming a more effective programmer in the real world.", TotalCopies = 7, PublishedDate = new DateTime(1999, 10, 30, 0, 0, 0, DateTimeKind.Utc), CoverUrl = "https://covers.openlibrary.org/b/isbn/9780201616224-L.jpg", BookUrl = "https://www.goodreads.com/book/show/4099.The_Pragmatic_Programmer" },
            new { Title = "Atomic Habits", ISBN = "9780735211292", AuthorName = "James Clear", CategoryName = "History", Description = "Learn how tiny changes can lead to remarkable results. This book provides practical strategies for building good habits, breaking bad ones, and mastering the small behaviors that lead to success.", TotalCopies = 20, PublishedDate = new DateTime(2018, 10, 16, 0, 0, 0, DateTimeKind.Utc), CoverUrl = "https://covers.openlibrary.org/b/isbn/9780735211292-L.jpg", BookUrl = "https://www.goodreads.com/book/show/40121378-atomic-habits" },
            new { Title = "Rich Dad Poor Dad", ISBN = "9781612680194", AuthorName = "Robert Kiyosaki", CategoryName = "History", Description = "Lessons about money and investing with practical guidance for financial success. A bestselling book that has helped millions achieve financial independence.", TotalCopies = 14, PublishedDate = new DateTime(1997, 4, 1, 0, 0, 0, DateTimeKind.Utc), CoverUrl = "https://covers.openlibrary.org/b/isbn/9781612680194-L.jpg", BookUrl = "https://www.goodreads.com/book/show/998.Rich_Dad_Poor_Dad" },
            // Harry Potter Deluxe Edition
            new { Title = "Harry Potter and the Philosopher's Stone (Deluxe Edition)", ISBN = "9780747598732", AuthorName = "J.K. Rowling", CategoryName = "Fiction", Description = "Beautiful deluxe illustrated edition of the first Harry Potter book with stunning artwork and decorative cover.", TotalCopies = 5, PublishedDate = new DateTime(2015, 10, 6, 0, 0, 0, DateTimeKind.Utc), CoverUrl = "https://images-na.ssl-images-amazon.com/images/P/0747598738.01.L.jpg", BookUrl = "https://www.goodreads.com/book/show/3.Harry_Potter_and_the_Philosopher_s_Stone" },
            // Clean Code Deluxe Edition
            new { Title = "Clean Code (Illustrated Edition)", ISBN = "9780136083234", AuthorName = "Robert C. Martin", CategoryName = "Science", Description = "Illustrated edition of Clean Code with visual diagrams and examples for better understanding of code quality principles.", TotalCopies = 6, PublishedDate = new DateTime(2021, 5, 1, 0, 0, 0, DateTimeKind.Utc), CoverUrl = "https://images-na.ssl-images-amazon.com/images/P/0136083234.01.L.jpg", BookUrl = "https://www.goodreads.com/book/show/3735293-clean-code" },
            // The Pragmatic Programmer Anniversary Edition
            new { Title = "The Pragmatic Programmer (20th Anniversary Edition)", ISBN = "9780135957059", AuthorName = "David Thomas", CategoryName = "Science", Description = "20th Anniversary Edition of The Pragmatic Programmer with updated advice and new chapters for modern development.", TotalCopies = 8, PublishedDate = new DateTime(2019, 10, 1, 0, 0, 0, DateTimeKind.Utc), CoverUrl = "https://images-na.ssl-images-amazon.com/images/P/0135957052.01.L.jpg", BookUrl = "https://www.goodreads.com/book/show/4099.The_Pragmatic_Programmer" }
        };

        var books = new List<Book>();

        foreach (var bookData in booksData)
        {
            var author = db.Authors.FirstOrDefault(a => a.Name == bookData.AuthorName);
            if (author == null)
            {
                author = new Author { Name = bookData.AuthorName, Email = $"{bookData.AuthorName.ToLower().Replace(" ", ".")}@example.com", Phone = "0000000000" };
                db.Authors.Add(author);
                db.SaveChanges();
            }

            var category = db.Categories.FirstOrDefault(c => c.Name == bookData.CategoryName);
            if (category == null)
            {
                category = new Category { Name = bookData.CategoryName, Description = $"{bookData.CategoryName} books" };
                db.Categories.Add(category);
                db.SaveChanges();
            }

            books.Add(new Book
            {
                Title = bookData.Title,
                ISBN = bookData.ISBN,
                AuthorId = author.Id,
                CategoryId = category.Id,
                Description = bookData.Description,
                TotalCopies = bookData.TotalCopies,
                AvailableCopies = bookData.TotalCopies,
                PublishedDate = bookData.PublishedDate,
                CoverImagePath = bookData.CoverUrl,
                BookUrl = bookData.BookUrl
            });
        }

        db.Books.AddRange(books);
        db.SaveChanges();

        var allUsers = db.Users.ToList();
        var users = new List<AppUser>();
        foreach (var u in allUsers)
        {
            if (!await userManager.IsInRoleAsync(u, "Admin"))
            {
                users.Add(u);
            }
        }

        if (users.Any() && books.Count >= 5)
        {
            var borrowRecords = new List<BorrowRecord>();

            for (int i = 0; i < Math.Min(5, books.Count); i++)
            {
                borrowRecords.Add(new() { UserId = users[i % users.Count].Id, BookId = books[i].Id, BorrowDate = DateTime.UtcNow.AddDays(-(i + 1)), Status = "Borrowed" });
            }

            foreach (var record in borrowRecords)
            {
                var book = books.First(b => b.Id == record.BookId);
                book.AvailableCopies--;
            }

            db.BorrowRecords.AddRange(borrowRecords);
            db.SaveChanges();
        }
    }
}
