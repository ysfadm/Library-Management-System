# ?? Library Management System

<div align="center">

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet)
![C#](https://img.shields.io/badge/C%23-14.0-239120?style=for-the-badge&logo=c-sharp)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge&logo=microsoft-sql-server)
![License](https://img.shields.io/badge/License-MIT-green?style=for-the-badge)

**A comprehensive, professional Windows Forms application for managing library operations**

[Features](#-features) • [Installation](#-installation) • [Usage](#-usage) • [Security](#-security)

</div>

---

## ?? Overview

Library Management System is a production-ready desktop application built with **.NET 10** and **C# 14.0**. It implements **BCrypt password hashing**, role-based access control, and follows the **Repository Pattern** for clean architecture.

### Key Highlights

- ? **Secure**: BCrypt password hashing + SQL injection protection
- ? **Scalable**: Repository pattern with clean separation of concerns  
- ? **Feature-Rich**: Complete CRUD operations + advanced reporting
- ? **Professional**: Modern UI with real-time statistics

---

## ? Features

### ?? Authentication & Security
- Secure login with **BCrypt password hashing**
- **Role-based access control** (Admin, Librarian, Member)
- Session management
- SQL injection protection

### ?? Book Management
- Complete CRUD operations
- Advanced search (title, author, ISBN, category)
- Real-time availability tracking
- ISBN validation
- Shelf location management

### ?? Issue & Return
- Book lending with customizable loan periods
- Automatic overdue detection
- Fine calculation system ($1/day configurable)
- Return processing
- Complete issue history

### ?? User Management (Admin)
- User CRUD operations
- Role assignment
- Search & filtering
- Active/Inactive status management
- Password reset

### ?? Dashboard
- Real-time statistics
- Visual cards (total books, available, issued, overdue)
- Member count
- Quick actions

### ?? Reports & Analytics
1. **Most Borrowed Books** - Ranking by popularity
2. **Overdue Books** - With fine calculations
3. **Active Members** - Borrowing statistics
4. **Books by Category** - Distribution & utilization
5. **Monthly Statistics** - All operations

**Report Features:**
- CSV Export
- Summary statistics
- Print-ready

---

## ??? Technology Stack

| Technology | Version |
|-----------|---------|
| .NET | 10.0 |
| C# | 14.0 |
| Windows Forms | Latest |
| SQL Server | 2019+ |
| ADO.NET | - |
| BCrypt.Net-Next | 4.0.3 |

**Design Patterns:** Repository, Singleton, Factory

---

## ?? Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [SQL Server](https://www.microsoft.com/sql-server) (LocalDB/Express/Full)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or VS Code
- Windows 10/11

---

## ?? Installation

```bash
# Clone repository
git clone https://github.com/ysfadm/Library-Management-System.git
cd Library-Management-System

# Restore & build
dotnet restore
dotnet build

# Run
dotnet run
```

### Database Setup

**Automatic (Default):** Database creates automatically on first run.

**Manual Setup:**
```sql
CREATE DATABASE LibraryDB;
```

**Custom Server:** Edit `Data/DatabaseConnection.cs`:
```csharp
private static readonly string connectionString = 
    @"Data Source=YOUR_SERVER;Initial Catalog=LibraryDB;...";
```

---

## ?? Usage

### Default Login

| Role | Username | Password |
|------|----------|----------|
| Admin | `admin` | `admin123` |

?? **Change password after first login!**

### User Roles

**?? Administrator**
- Full system access
- User management
- All operations

**?? Librarian**
- Book management
- Issue/Return
- Reports
- ? No user management

**?? Member**
- View books only
- Search books
- ? No management

---

## ??? Architecture

```
Library-Management-System/
??? Models/                    # Entities
??? Data/                      # Repositories
??? Forms/                     # Windows Forms UI
?   ??? Controls/             # User Controls
??? Utils/                     # Utilities
?   ??? SessionManager.cs
?   ??? PasswordHelper.cs     # BCrypt
??? Program.cs
```

### Database Schema

```sql
Users (UserId, Username, Password[BCrypt], FullName, Email, Role, IsActive)
Books (BookId, ISBN, Title, Author, TotalCopies, AvailableCopies)
BookIssues (IssueId, BookId, UserId, IssueDate, DueDate, ReturnDate, Status, Fine)
```

---

## ?? Security

### Password Security
```csharp
// BCrypt hashing (work factor: 11)
string hash = PasswordHelper.HashPassword("password");
bool valid = PasswordHelper.VerifyPassword("password", hash);
```

### SQL Injection Protection
```csharp
// Parameterized queries everywhere
cmd.Parameters.AddWithValue("@Username", username);
```

---

## ?? Screenshots

> Add your screenshots in a `screenshots/` folder

- Login Screen
- Dashboard
- Book Management
- Reports

---

## ?? Configuration

**Loan Period** (IssueReturnControl.cs):
```csharp
numDays.Value = 14; // days
```

**Fine Rate** (BookIssueRepository.cs):
```csharp
fineAmount = overdueDays * 1.0m; // $1 per day
```

---

## ?? Troubleshooting

**Database Connection Failed:**
- Check SQL Server is running
- Verify connection string
- Use SQL Server Express if LocalDB fails

**Login Failed:**
- Delete database and recreate
- Ensure BCrypt package is installed

**Build Errors:**
```bash
dotnet restore
dotnet clean
dotnet build
```

---

## ?? Roadmap

- [ ] Email notifications
- [ ] Barcode scanning
- [ ] PDF export
- [ ] Dark mode
- [ ] REST API
- [ ] Unit tests
- [ ] Docker support

---

## ?? Contributing

1. Fork the repo
2. Create feature branch (`git checkout -b feature/Feature`)
3. Commit changes (`git commit -m 'Add Feature'`)
4. Push (`git push origin feature/Feature`)
5. Open Pull Request

**Coding Standards:**
- XML documentation
- C# conventions
- Error handling

---

## ?? License

MIT License - see [LICENSE](LICENSE)

---

## ????? Author

**Yusuf Admin**
- GitHub: [@ysfadm](https://github.com/ysfadm)
- Repo: [Library-Management-System](https://github.com/ysfadm/Library-Management-System)

---

## ?? Stats

- **Lines of Code**: 5,000+
- **Files**: 20+ C# files
- **Features**: 25+ implemented
- **Security**: BCrypt + SQL protection

---

## ?? Support

1. Check [Troubleshooting](#-troubleshooting)
2. Search [Issues](https://github.com/ysfadm/Library-Management-System/issues)
3. Create new issue
4. **Star the repo** if helpful! ?

---

<div align="center">

**Made with ?? by [ysfadm](https://github.com/ysfadm)**

? **Star this repo if you found it helpful!**

</div>
