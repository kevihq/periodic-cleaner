# Contributing to Ephemeral File Manager

Thank you for considering contributing to Ephemeral File Manager! We appreciate your time and effort in making this project better.

## Code of Conduct

This project and everyone participating in it is expected to:
- Be respectful and considerate
- Welcome newcomers and help them learn
- Focus on what is best for the community
- Show empathy towards other community members

## How Can I Contribute?

### Reporting Bugs

Before creating bug reports, please check the existing issues to avoid duplicates.

When you create a bug report, include as many details as possible:

- **Use a clear and descriptive title**
- **Describe the exact steps to reproduce the problem**
- **Provide specific examples** (screenshots, code snippets, etc.)
- **Describe the behavior you observed** and what you expected instead
- **Include details about your environment**:
  - Windows version
  - .NET version
  - Application version

### Suggesting Features

Feature suggestions are tracked as GitHub issues. When creating a feature request:

- **Use a clear and descriptive title**
- **Provide a detailed description** of the suggested feature
- **Explain why this feature would be useful** to most users
- **List any alternatives** you've considered

### Pull Requests

1. **Fork the repository** and create your branch from `main`
2. **Follow the coding standards** (see below)
3. **Test your changes** thoroughly
4. **Update documentation** if needed
5. **Write clear commit messages**
6. **Submit a pull request**

## Development Process

### Setting Up Your Development Environment

1. Install [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
2. Clone your fork:
   ```bash
   git clone https://github.com/your-username/ephemeral-file-manager.git
   cd ephemeral-file-manager
   ```
3. Build the solution:
   ```bash
   dotnet build EphemeralFileManager.sln
   ```
4. Run tests:
   ```bash
   dotnet test EphemeralFileManager.sln
   ```

### Coding Standards

#### General Principles

- **Simplicity First**: Always choose the simplest solution that works
- **Self-Documenting Code**: Write code that explains itself; avoid unnecessary comments
- **Single Responsibility**: Each file/class should have one clear purpose
- **File Size Limit**: Keep individual files under 1000 lines

#### Code Style

- Use **PascalCase** for class names, methods, and properties
- Use **camelCase** for local variables and parameters
- Use **_camelCase** for private fields
- Enable nullable reference types and handle nullability properly
- Use `var` when the type is obvious from the right side
- Place opening braces on new lines (Allman style)

#### Comments

- **Don't**: Add comments that restate what the code does
  ```csharp
  // BAD: Loop through users
  foreach (var user in users)
  ```
  
- **Do**: Add comments that explain WHY something is done
  ```csharp
  // GOOD: We must process payments before updating inventory to prevent race conditions
  await ProcessPaymentsAsync();
  ```

- **Do**: Add TODO comments for future improvements
  ```csharp
  // TODO: Refactor this to use the new UserService once it's available
  ```

#### Testing

- Write unit tests for new features
- Ensure existing tests pass before submitting PR
- Aim for meaningful test coverage, not 100% coverage
- Use descriptive test method names that explain what is being tested

### Commit Messages

Write clear, concise commit messages:

```
Add folder browse dialog to Add Folder functionality

- Created AddFolderDialog.xaml and code-behind
- Integrated FolderBrowserDialog for folder selection
- Added validation for user inputs
```

## Project Structure

```
ephemeral-file-manager/
├── src/
│   ├── EphemeralFileManager/
│   │   ├── Models/              # Data classes and enums
│   │   ├── Services/            # Business logic and file operations
│   │   ├── ViewModels/          # MVVM ViewModels and commands
│   │   ├── Views/               # XAML UI and code-behind
│   │   ├── App.xaml[.cs]        # Application entry point
│   │   └── MainWindow.xaml[.cs] # Main application window
│   └── EphemeralFileManager.Tests/  # Unit tests
├── guidelines/                   # Development documentation
├── CONTRIBUTING.md              # This file
├── LICENSE                      # MIT License
└── README.md                    # Project documentation
```

## Building and Testing

### Build Commands

```bash
# Debug build
dotnet build EphemeralFileManager.sln

# Release build
dotnet build EphemeralFileManager.sln --configuration Release

# Run all tests
dotnet test EphemeralFileManager.sln

# Run tests with detailed output
dotnet test EphemeralFileManager.sln --verbosity detailed
```

### Creating a Release Build

```bash
dotnet publish src/EphemeralFileManager/EphemeralFileManager.csproj \
  --configuration Release \
  --runtime win-x64 \
  --self-contained true \
  -p:PublishSingleFile=true
```

## Adding New Features

When adding a new feature:

1. **Create an issue first** to discuss the feature
2. **Keep it simple**: Start with the minimal viable implementation
3. **Follow MVVM pattern**: 
   - Models for data
   - ViewModels for logic
   - Views for UI
4. **Update README.md** if the feature affects user-facing functionality
5. **Add tests** for the new functionality
6. **Update the roadmap** in README.md if applicable

## Areas That Need Help

We especially welcome contributions in these areas:

- **Testing**: Expanding test coverage
- **Documentation**: Improving README, adding tutorials
- **UI/UX**: Improving the user interface
- **Performance**: Optimizing file scanning and cleanup
- **Features**: Implementing items from the roadmap
- **Bug Fixes**: Resolving open issues

## Questions?

If you have questions about contributing, feel free to:

- Open a [GitHub Discussion](../../discussions)
- Comment on an existing issue
- Create a new issue with the "question" label

## Recognition

Contributors will be recognized in:
- The project README
- Release notes
- GitHub's contributor list

Thank you for contributing! 🎉