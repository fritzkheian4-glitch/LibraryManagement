using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.EntityFrameworkCore;
using MudBlazor.Services;
using LibraryManagement.Components;
using LibraryManagement.Features.Data;
using LibraryManagement.Features.Helpers;
using LibraryManagement.Features.Repositories.Implementations;
using LibraryManagement.Features.Repositories.Interfaces;
using LibraryManagement.Features.Services.Implementations;
using LibraryManagement.Features.Services.Interfaces;
using LibraryManagement.Features.Data.Models;
using LibraryManagement.Features.Data.Enums;

var builder = WebApplication.CreateBuilder(args);

// Add MudBlazor services
builder.Services.AddMudServices();

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddCascadingAuthenticationState();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection"))
        ));

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IFineService, FineService>();
builder.Services.AddScoped<BackupService>();
builder.Services.AddScoped<ReportService>();
builder.Services.AddScoped<IAuthRepository, AuthRepository>();
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<IAuthorRepository, AuthorRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IBorrowRepository, BorrowRepository>();
builder.Services.AddScoped<IReservationRepository, ReservationRepository>();
builder.Services.AddHostedService<ReservationCleanupService>();

builder.Services.AddScoped<AuthStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp =>
        sp.GetRequiredService<AuthStateProvider>());

builder.Services.AddAuthorizationCore();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

// app.UseAuthentication();
// app.UseAuthorization();

app.UseAntiforgery();

// Seed the database
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    try
    {
        // This will create the database and apply migrations if they don't exist
        await context.Database.MigrateAsync();

        // Check if we need to replace old sample data
        bool hasOldData = await context.Books.AnyAsync(b => b.Title == "Harry Potter and the Sorcerer's Stone");
        if (hasOldData)
        {
            // Remove old sample data to make room for real-life data
            context.BorrowRecords.RemoveRange(context.BorrowRecords);
            context.Reservations.RemoveRange(context.Reservations);
            context.Books.RemoveRange(context.Books);
            context.Authors.RemoveRange(context.Authors);
            context.Categories.RemoveRange(context.Categories);
            await context.SaveChangesAsync();
        }

        // Check if there are any users, if not, add an admin user
        if (!await context.Users.AnyAsync(u => u.Username == "admin"))
        {
            context.Users.Add(new User
            {
                Name = "Administrator",
                Email = "admin@library.com",
                Username = "admin",
                Password = BCrypt.Net.BCrypt.HashPassword("admin123"),
                Role = Roles.Admin,
                IsActive = true
            });
            await context.SaveChangesAsync();
        }

        // Check if there are any categories, if not, add real-life ones
        if (!await context.Categories.AnyAsync())
        {
            context.Categories.AddRange(new List<Category>
            {
                new Category { Name = "Computer Science" },
                new Category { Name = "Philosophy" },
                new Category { Name = "Science" },
                new Category { Name = "Literature" },
                new Category { Name = "History" },
                new Category { Name = "Biography" },
                new Category { Name = "Business & Economics" }
            });
            await context.SaveChangesAsync();
        }

        // Check if there are any authors, if not, add real-life ones
        if (!await context.Authors.AnyAsync())
        {
            context.Authors.AddRange(new List<Author>
            {
                new Author { Name = "Robert C. Martin", Biography = "Known as 'Uncle Bob', a software engineer and author of 'Clean Code'." },
                new Author { Name = "Carl Sagan", Biography = "American astronomer, planetary scientist, and author of 'Cosmos'." },
                new Author { Name = "Fyodor Dostoevsky", Biography = "Russian novelist, short story writer, and philosopher." },
                new Author { Name = "Yuval Noah Harari", Biography = "Israeli public intellectual, historian and professor." },
                new Author { Name = "Marcus Aurelius", Biography = "Roman emperor from 161 to 180 and a Stoic philosopher." },
                new Author { Name = "Walter Isaacson", Biography = "American author, journalist, and professor." },
                new Author { Name = "Stephen Hawking", Biography = "English theoretical physicist, cosmologist, and author." }
            });
            await context.SaveChangesAsync();
        }

        // Check if there are any books, if not, add real-life ones
        if (!await context.Books.AnyAsync())
        {
            var authors = await context.Authors.ToDictionaryAsync(a => a.Name, a => a.Id);
            var categories = await context.Categories.ToDictionaryAsync(c => c.Name, c => c.Id);

            context.Books.AddRange(new List<Book>
            {
                new Book { Title = "Clean Code", AuthorId = authors["Robert C. Martin"], CategoryId = categories["Computer Science"], ISBN = "9780132350884", Publisher = "Prentice Hall", PublicationYear = 2008, TotalCopies = 5, AvailableCopies = 5 },
                new Book { Title = "Cosmos", AuthorId = authors["Carl Sagan"], CategoryId = categories["Science"], ISBN = "9780345331359", Publisher = "Random House", PublicationYear = 1980, TotalCopies = 3, AvailableCopies = 3 },
                new Book { Title = "Crime and Punishment", AuthorId = authors["Fyodor Dostoevsky"], CategoryId = categories["Literature"], ISBN = "9780140449136", Publisher = "The Russian Messenger", PublicationYear = 1866, TotalCopies = 4, AvailableCopies = 4 },
                new Book { Title = "Sapiens", AuthorId = authors["Yuval Noah Harari"], CategoryId = categories["History"], ISBN = "9780062316097", Publisher = "Harvill Secker", PublicationYear = 2011, TotalCopies = 6, AvailableCopies = 6 },
                new Book { Title = "Meditations", AuthorId = authors["Marcus Aurelius"], CategoryId = categories["Philosophy"], ISBN = "9780140449334", Publisher = "Ancient Rome", PublicationYear = 180, TotalCopies = 2, AvailableCopies = 2 },
                new Book { Title = "Steve Jobs", AuthorId = authors["Walter Isaacson"], CategoryId = categories["Biography"], ISBN = "9781451648539", Publisher = "Simon & Schuster", PublicationYear = 2011, TotalCopies = 4, AvailableCopies = 4 },
                new Book { Title = "A Brief History of Time", AuthorId = authors["Stephen Hawking"], CategoryId = categories["Science"], ISBN = "9780553380163", Publisher = "Bantam Books", PublicationYear = 1988, TotalCopies = 5, AvailableCopies = 5 }
            });
            await context.SaveChangesAsync();
        }

        // Add a sample member user
        if (!await context.Users.AnyAsync(u => u.Role == Roles.Member))
        {
            context.Users.Add(new User
            {
                Name = "Alice Smith",
                Email = "alice@example.com",
                Username = "alice",
                Password = BCrypt.Net.BCrypt.HashPassword("password123"),
                Role = Roles.Member,
                IsActive = true,
                MembershipStartDate = DateTime.Now.AddMonths(-3)
            });
            await context.SaveChangesAsync();
        }

        // Add sample borrow records
        if (!await context.BorrowRecords.AnyAsync())
        {
            var book = await context.Books.FirstOrDefaultAsync(b => b.Title == "Clean Code");
            var user = await context.Users.FirstOrDefaultAsync(u => u.Username == "alice");

            if (book != null && user != null)
            {
                context.BorrowRecords.Add(new BorrowRecord
                {
                    BookId = book.Id,
                    UserId = user.Id,
                    BorrowDate = DateTime.Now.AddDays(-5),
                    DueDate = DateTime.Now.AddDays(9),
                    Status = BorrowStatus.Borrowed
                });

                // Update book availability
                book.AvailableCopies--;
                await context.SaveChangesAsync();
            }
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"An error occurred while seeding the database: {ex.Message}");
    }
}

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
