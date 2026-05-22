# Library Management System

A modern, fully functional Library Management System built with .NET 9 Blazor Interactive Server, Entity Framework Core, and MudBlazor.

## 🚀 Features
- **Admin/Librarian Portal**: Manage books, authors, categories, users, and view system-wide reports.
- **Member Portal**: Browse library, borrow books, and reserve items in a priority-based queue.
- **Automated Systems**: Background service for reservation expiration and pickup window management.
- **Security**: Secure authentication with role-based access control and BCrypt password hashing.
- **Inventory Management**: Real-time stock tracking and availability validation.

## 🛠 Prerequisites
Before setting up the project on a new laptop, ensure you have the following installed:
- **.NET 9.0 SDK**: [Download here](https://dotnet.microsoft.com/download/dotnet/9.0)
- **MySQL or MariaDB Server**: (e.g., XAMPP, WAMP, or standalone MySQL)
- **Git**: [Download here](https://git-scm.com/)
- **Visual Studio 2022** (v17.12+) or **VS Code** with C# Dev Kit.

## ⚙️ Setup Instructions

### 1. Clone the Repository
```bash
git clone <repository-url>
cd LibraryManagement
```

### 2. Database Configuration
1. Start your MySQL/MariaDB server.
2. Open `appsettings.json` and update the `DefaultConnection` string with your database credentials:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Database=library_db;User=root;Password=your_password;"
   }
   ```

### 3. Initialize the Database
The application is configured to automatically apply migrations and seed initial data on the first run. However, you can manually apply them using the .NET CLI:
```bash
dotnet tool install --global dotnet-ef
dotnet ef database update
```

### 4. Run the Application
```bash
dotnet run
```
The application will be available at `https://localhost:7026` (or the port specified in your console).

## 🔑 Default Credentials
Upon initial setup, the system seeds the following accounts:
- **Admin**: `admin` / `admin123`
- **Sample Member**: `johndoe` / `user123`

## 🧪 Running Tests
The project includes a suite of unit tests for core business logic:
```bash
dotnet test
```

## 📚 Documentation
For detailed information on how to use the member portal features (Borrowing, Reservations, etc.), refer to the [MEMBER_PORTAL_GUIDE.md](./MEMBER_PORTAL_GUIDE.md).

---
*Developed as a modern solution for library inventory and member management.*
