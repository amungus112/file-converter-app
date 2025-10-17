# Contributing to FileConverter

Thank you for your interest in contributing to FileConverter! This document provides guidelines for contributing to the project.

## Getting Started

### Prerequisites

- .NET 8 SDK
- Git
- Windows machine or access to one (for testing and building installer)
- Inno Setup 6 (for building installer)
- Code editor (Visual Studio, VS Code, or Rider)

### Setting Up Development Environment

1. Fork and clone the repository:
```bash
git clone https://github.com/your-username/FileConverter.git
cd FileConverter
```

2. Restore dependencies:
```bash
cd src/FileConverter
dotnet restore
```

3. Build the project:
```bash
dotnet build
```

4. Run the application:
```bash
dotnet run
```

## Project Structure

```
FileConverter/
├── src/FileConverter/          # Main application
│   ├── MainForm.cs             # GUI implementation
│   ├── Program.cs              # Entry point
│   └── FileConverter.csproj    # Project configuration
├── installer/                  # Installer scripts
│   ├── FileConverterSetup.iss  # Inno Setup script
│   └── resources/              # Installer assets
├── publish/                    # Build output (generated)
├── output/                     # Installer output (generated)
└── build scripts               # Build automation
```

## How to Contribute

### Reporting Bugs

1. Check if the bug has already been reported in Issues
2. If not, create a new issue with:
   - Clear title and description
   - Steps to reproduce
   - Expected vs actual behavior
   - Screenshots if applicable
   - System information (Windows version, etc.)

### Suggesting Features

1. Check if the feature has been suggested
2. Create a new issue with:
   - Clear description of the feature
   - Use case and benefits
   - Possible implementation approach

### Code Contributions

1. Create a new branch:
```bash
git checkout -b feature/your-feature-name
```

2. Make your changes following our coding standards

3. Test your changes:
```bash
dotnet build
dotnet test
```

4. Commit with clear messages:
```bash
git commit -m "Add feature: brief description"
```

5. Push and create a Pull Request:
```bash
git push origin feature/your-feature-name
```

## Coding Standards

### C# Style Guidelines

- Follow Microsoft C# coding conventions
- Use meaningful variable and method names
- Add XML documentation comments for public APIs
- Keep methods focused and concise
- Use async/await for I/O operations

### Example:

```csharp
/// <summary>
/// Converts an image file to the specified format.
/// </summary>
/// <param name="inputPath">Path to the input image file</param>
/// <param name="outputPath">Path where the converted file will be saved</param>
/// <param name="format">Target image format</param>
public async Task ConvertImageAsync(string inputPath, string outputPath, ImageFormat format)
{
    // Implementation
}
```

### Windows Forms Guidelines

- Use descriptive control names (e.g., `btnConvert`, `txtInputFile`)
- Implement proper disposal patterns
- Handle exceptions gracefully with user-friendly messages
- Provide visual feedback for long operations (progress bars, status labels)

## Adding New Features

### Adding a New File Format

1. Update `MainForm.cs`:
   - Add format to `cmbOutputFormat` dropdown
   - Add conversion method
   - Update `ConvertFile` method to handle new format

2. Add required NuGet packages to `FileConverter.csproj`

3. Update documentation:
   - README.md supported formats list
   - installer/resources/README.txt

### Example: Adding WebP Support

```csharp
// In MainForm.cs InitializeComponent()
cmbOutputFormat.Items.Add("WebP Image (.webp)");

// Add conversion method
private void ConvertToWebP(string inputPath, string outputPath)
{
    using (var image = SixLabors.ImageSharp.Image.Load(inputPath))
    using (var outputStream = File.OpenWrite(outputPath))
    {
        image.Save(outputStream, new SixLabors.ImageSharp.Formats.Webp.WebpEncoder());
    }
}

// Update ConvertFile method
else if (extension == ".webp")
{
    ConvertToWebP(inputPath, outputPath);
}
```

## Testing

### Manual Testing Checklist

- [ ] Application launches without errors
- [ ] File browser opens and allows file selection
- [ ] All format conversions work correctly
- [ ] Progress indicators display during conversion
- [ ] Success/error messages are appropriate
- [ ] Converted files are valid and openable
- [ ] Application handles large files
- [ ] UI remains responsive during conversion

### Testing the Installer

1. Build installer:
```powershell
.\build.ps1
```

2. Test on clean Windows VM:
   - Fresh Windows 10/11 installation
   - No .NET pre-installed
   - Run FileConverterSetup.exe
   - Complete wizard
   - Test application functionality
   - Test uninstaller

## Documentation

When adding features, update:

1. **README.md**: Main documentation
2. **QUICKSTART.md**: If user workflow changes
3. **INSTALLER_GUIDE.md**: If installer changes
4. **Code comments**: For complex logic
5. **installer/resources/README.txt**: End-user documentation

## Pull Request Process

1. Ensure your code builds without errors:
```bash
dotnet build --configuration Release
```

2. Update documentation as needed

3. Fill out the PR template with:
   - Description of changes
   - Related issue numbers
   - Testing performed
   - Screenshots (if UI changes)

4. Wait for review from maintainers

5. Address any requested changes

6. Once approved, your PR will be merged!

## Commit Message Guidelines

Use clear, descriptive commit messages:

```
Add support for WebP image format

- Add WebP to supported formats list
- Implement WebP conversion method
- Update documentation
- Add SixLabors.ImageSharp.Formats.Webp package
```

Format:
- First line: Brief summary (50 chars or less)
- Blank line
- Detailed description with bullet points
- Reference issues: "Fixes #123" or "Closes #456"

## Code Review Process

All submissions require review before merging:

1. **Automated checks**: Must pass
   - Build success
   - No compiler warnings
   - Code formatting

2. **Manual review**: Maintainer will check
   - Code quality
   - Follows guidelines
   - Proper testing
   - Documentation updated

3. **Feedback**: May request changes
   - Be open to suggestions
   - Discuss alternatives
   - Make requested updates

## Community

- Be respectful and professional
- Help others in issues and discussions
- Share knowledge and best practices
- Report security issues privately

## License

By contributing, you agree that your contributions will be licensed under the same license as the project (MIT License).

## Questions?

- Open an issue for questions about contributing
- Check existing issues and documentation first
- Be patient - maintainers are volunteers!

## Recognition

Contributors will be:
- Listed in CONTRIBUTORS.md
- Mentioned in release notes
- Credited in commit history

Thank you for contributing to FileConverter! 🎉
