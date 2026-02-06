# Contributing to Library Management System

Thank you for considering contributing to this project! ??

## How to Contribute

### 1. Fork the Repository
Click the "Fork" button at the top right of this page.

### 2. Clone Your Fork
```bash
git clone https://github.com/your-username/Library-Management-System.git
cd Library-Management-System
```

### 3. Create a Branch
```bash
git checkout -b feature/your-feature-name
```

### 4. Make Your Changes
- Follow C# coding conventions
- Add XML documentation comments
- Write clean, readable code
- Include error handling

### 5. Test Your Changes
```bash
dotnet build
dotnet run
```

### 6. Commit Your Changes
```bash
git add .
git commit -m "Add: Description of your changes"
```

**Commit Message Format:**
- `Add: New feature`
- `Fix: Bug fix`
- `Update: Improvements`
- `Docs: Documentation`

### 7. Push to Your Fork
```bash
git push origin feature/your-feature-name
```

### 8. Create Pull Request
Go to the original repository and click "New Pull Request"

## Code Style

### C# Conventions
```csharp
// Class names: PascalCase
public class UserRepository { }

// Method names: PascalCase
public void GetAllUsers() { }

// Variables: camelCase
private string userName;

// Constants: PascalCase
private const int MaxUsers = 100;
```

### XML Documentation
```csharp
/// <summary>
/// Authenticates a user with username and password
/// </summary>
/// <param name="username">User's username</param>
/// <param name="password">User's password</param>
/// <returns>User object if authenticated, null otherwise</returns>
public User? AuthenticateUser(string username, string password)
{
    // implementation
}
```

## What to Contribute

### Good First Issues
- Add input validation
- Improve error messages
- Add unit tests
- Update documentation
- Fix typos

### Feature Requests
- Email notifications
- Dark mode
- Export to PDF
- Multi-language support

### Bug Reports
Please include:
- Steps to reproduce
- Expected behavior
- Actual behavior
- Screenshots (if applicable)
- System information

## Questions?

Open an issue or discussion on GitHub!

Thank you for contributing! ??
