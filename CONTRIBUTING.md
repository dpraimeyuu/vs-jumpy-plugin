# Contributing to Jumpy for Visual Studio

Thank you for your interest in contributing! This document provides guidelines and instructions for contributing to the project.

## Development Setup

### Prerequisites

1. **Visual Studio 2022** (version 17.0 or later)
   - Community, Professional, or Enterprise edition

2. **Visual Studio SDK**
   - Install via Visual Studio Installer
   - Go to: Visual Studio Installer → Modify → Individual Components
   - Search for "Visual Studio extension development"
   - Check the box and install

3. **.NET Framework 4.8 SDK**
   - Usually included with Visual Studio

### Getting Started

1. **Clone the repository**
   ```bash
   git clone https://github.com/dprai/vs-jumpy-plugin.git
   cd vs-jumpy-plugin
   ```

2. **Open the solution**
   - Open `VSJumpyPlugin.sln` in Visual Studio

3. **Build the project**
   - Press `Ctrl+Shift+B` or go to Build → Build Solution

4. **Debug the extension**
   - Press `F5` to start debugging
   - This will launch an experimental instance of Visual Studio
   - The extension will be loaded in this instance
   - You can set breakpoints in your code

## Project Structure

```
vs-jumpy-plugin/
├── *.cs                          # C# source files
├── VSJumpyPlugin.csproj          # Project configuration
├── VSJumpyPluginPackage.vsct     # Command definitions
├── source.extension.vsixmanifest # Extension manifest
└── Resources/                    # Icons and resources
```

### Key Components

- **VSJumpyPluginPackage.cs**: Main package entry point
- **JumpyCommand.cs**: Command handler (Shift+Enter)
- **JumpyModeHandler.cs**: Core logic, state management, keyboard handling
- **JumpyOverlayAdorner.cs**: WPF adorner for rendering labels
- **WordPositionFinder.cs**: Algorithm for finding jump positions
- **LabelGenerator.cs**: Generates two-letter labels

## Making Changes

### Branching Strategy

1. Create a new branch for your feature or fix:
   ```bash
   git checkout -b feature/your-feature-name
   # or
   git checkout -b fix/your-bug-fix
   ```

2. Make your changes

3. Commit with clear messages:
   ```bash
   git commit -m "Add feature: description of feature"
   # or
   git commit -m "Fix: description of bug fix"
   ```

### Code Style

- Follow C# coding conventions
- Use meaningful variable and method names
- Add XML documentation comments for public APIs
- Keep methods focused and single-purpose
- Use async/await for asynchronous operations

Example:
```csharp
/// <summary>
/// Generates a list of two-letter labels.
/// </summary>
/// <param name="count">Number of labels to generate</param>
/// <returns>List of labels in sequence</returns>
public static List<string> GenerateLabels(int count)
{
    // Implementation
}
```

### Testing

1. **Manual Testing**
   - Press F5 to launch experimental instance
   - Test your changes thoroughly
   - Try edge cases (empty files, very long lines, etc.)

2. **Test Scenarios to Cover**
   - Activation via Shift+Enter
   - Typing valid labels
   - Typing invalid labels
   - Pressing Escape to cancel
   - Using Backspace
   - Different file types (C#, XML, text, etc.)
   - Very long files
   - Files with special characters

3. **Future: Unit Tests**
   - We plan to add unit tests for core logic
   - Use MSTest or xUnit framework
   - Focus on LabelGenerator and WordPositionFinder

### Debugging Tips

1. **View Debug Output**
   - View → Output (Ctrl+Alt+O)
   - Select "Debug" from the dropdown
   - Look for messages from `System.Diagnostics.Debug.WriteLine()`

2. **Set Breakpoints**
   - Click in the left margin or press F9
   - Breakpoints work in the experimental instance

3. **Attach to Process**
   - Debug → Attach to Process
   - Select the experimental Visual Studio instance

## Pull Request Process

1. **Before submitting**
   - Ensure your code builds without errors
   - Test your changes in the experimental instance
   - Update documentation if needed
   - Add entry to CHANGELOG.md

2. **Submit Pull Request**
   - Push your branch to GitHub
   - Create a Pull Request from your branch to main
   - Fill out the PR template (description, testing, etc.)
   - Link any related issues

3. **PR Review**
   - Maintainers will review your code
   - Address any feedback or requested changes
   - Once approved, your PR will be merged

## Feature Ideas

Here are some ideas for contributions:

### High Priority
- [ ] Add icon resource (Resources/JumpyCommand.png)
- [ ] Add unit tests
- [ ] Settings/options page for customization
- [ ] Performance optimization for large files

### Medium Priority
- [ ] Alternative labeling schemes (single letter, numbers)
- [ ] Jump to line starts/ends
- [ ] Jump to brackets/parentheses
- [ ] Customizable colors via settings
- [ ] Multi-cursor support

### Low Priority
- [ ] Jump history (go back to previous position)
- [ ] Statistics/telemetry (opt-in)
- [ ] Different activation modes (toggle vs. hold)
- [ ] Sound effects (optional)

## Reporting Bugs

When reporting bugs, please include:

1. **Visual Studio Version**
   - Help → About Microsoft Visual Studio

2. **Extension Version**
   - Extensions → Manage Extensions → Installed → Jumpy

3. **Steps to Reproduce**
   - Clear, numbered steps
   - Expected behavior vs. actual behavior

4. **Screenshots/Videos**
   - If applicable

5. **Error Messages**
   - From Output window or error dialogs

## Questions?

- Open an issue for questions
- Check existing issues and PRs first
- Be respectful and constructive

## License

By contributing, you agree that your contributions will be licensed under the MIT License.

---

Thank you for contributing! 🎉
