# Jumpy - Visual Studio Extension

A Visual Studio extension that enables lightning-fast cursor navigation using labeled jumps. Inspired by similar plugins for other IDEs.

## Features

- **Quick Navigation**: Press `Shift+Enter` to activate jump mode
- **Visual Labels**: Every visible word gets a two-letter label (aa, ab, ac, etc.)
- **Instant Jump**: Type the two letters to instantly move your cursor to that location
- **CamelCase Support**: Detects and creates jump points at CamelCase boundaries
- **Visual Feedback**: Labels highlight as you type, showing matching options

## Demo

1. Press `Shift+Enter` while editing a file
2. Every word in the visible viewport gets a yellow label
3. Type two letters (e.g., "ab")
4. Your cursor instantly jumps to that location
5. Press `Escape` at any time to cancel

## Installation

### From Source

1. **Prerequisites**:
   - Visual Studio 2022 (17.0 or later)
   - Visual Studio SDK (install via Visual Studio Installer → Individual Components)
   - .NET Framework 4.8

2. **Build**:
   ```bash
   # Clone or navigate to the project directory
   cd vs-jumpy-plugin

   # Open in Visual Studio
   # Build → Build Solution (Ctrl+Shift+B)
   ```

3. **Install**:
   - After building, locate the `.vsix` file in `bin/Debug/` or `bin/Release/`
   - Double-click the `.vsix` file to install
   - Restart Visual Studio

### From VSIX Package

1. Download the latest `.vsix` file from releases
2. Double-click to install
3. Restart Visual Studio

## Usage

### Keyboard Shortcuts

| Shortcut | Action |
|----------|--------|
| `Shift+Enter` | Activate Jumpy mode |
| `a-z` (x2) | Jump to labeled position |
| `Escape` | Cancel without jumping |
| `Backspace` | Remove last typed character |

### Customizing the Keyboard Shortcut

1. Go to **Tools → Options → Environment → Keyboard**
2. Search for "Jumpy"
3. Select "Edit.ActivateJumpyMode" or similar
4. Assign your preferred keyboard shortcut
5. Click **Assign** and **OK**

## How It Works

### Architecture

The plugin consists of several key components:

1. **LabelGenerator**: Generates two-letter combinations (aa, ab, ..., zz)
2. **WordPositionFinder**: Finds word boundaries in visible text using regex and CamelCase detection
3. **JumpyOverlayAdorner**: WPF adorner that renders labels on top of the editor
4. **JumpyModeHandler**: Manages state and handles keyboard input
5. **JumpyCommand**: Registers the keyboard shortcut and activates the mode

### Word Detection

The plugin detects jump positions at:
- **Standard word boundaries**: Transition from non-word to word character
- **CamelCase boundaries**:
  - Lowercase → Uppercase (e.g., `myVariable` → `my`, `Variable`)
  - Multiple uppercase → Lowercase (e.g., `XMLParser` → `XML`, `Parser`)

### Visual Design

- **Default labels**: Yellow background (rgba(255, 255, 100, 0.78))
- **Highlighted labels**: Orange background when typing matches prefix
- **Matching prefix**: Shown in red text
- **Font**: Bold Consolas/Monospace, 12pt
- **Borders**: Dark gray rounded rectangles

## Development

### Project Structure

```
vs-jumpy-plugin/
├── VSJumpyPlugin.csproj          # Project file
├── source.extension.vsixmanifest # VSIX manifest
├── VSJumpyPluginPackage.vsct     # Command registration
├── VSJumpyPluginPackage.cs       # Main package class
├── JumpyCommand.cs               # Command handler
├── JumpyModeHandler.cs           # Core logic and state management
├── JumpyOverlayAdorner.cs        # UI rendering (WPF adorner)
├── WordPositionFinder.cs         # Word detection algorithm
├── LabelGenerator.cs             # Label generation
├── JumpPosition.cs               # Data model
├── Resources/                    # Icons and resources
├── LICENSE.txt                   # MIT License
└── README.md                     # This file
```

### Building from Source

```bash
# Using Visual Studio
# 1. Open VSJumpyPlugin.csproj or the .sln file
# 2. Build → Build Solution (Ctrl+Shift+B)

# Using MSBuild (command line)
msbuild VSJumpyPlugin.csproj /p:Configuration=Release
```

### Debugging

1. Press `F5` in Visual Studio
2. This launches an experimental instance of Visual Studio
3. The extension will be loaded in the experimental instance
4. You can set breakpoints in the source code

### Adding Features

Some ideas for future enhancements:
- Configurable label colors in settings
- Support for other jump targets (line starts, end of lines, brackets)
- Different labeling schemes (single letter, numbers, etc.)
- Jump history navigation
- Multi-cursor support

## Based On

This Visual Studio extension is based on the [Rider Jumpy Plugin](https://github.com/dprai/rider-jumpy-plugin), which provides similar functionality for JetBrains Rider.

### Comparison with Rider Plugin

| Feature | Rider Plugin | VS Plugin |
|---------|-------------|-----------|
| Language | Kotlin | C# |
| UI Framework | Swing | WPF |
| Editor API | IntelliJ Platform | VS Text Editor API |
| Default Shortcut | Shift+Enter | Shift+Enter |
| Label Rendering | Custom JPanel | WPF Adorner Layer |
| Word Detection | ✓ | ✓ |
| CamelCase Detection | ✓ | ✓ |

## Compatibility

- **Visual Studio**: 2022 (version 17.0+)
- **Platform**: Windows (x64)
- **Editions**: Community, Professional, Enterprise
- **.NET Framework**: 4.8

## Known Issues

- Icon resource (`Resources/JumpyCommand.png`) needs to be added manually
- May not work correctly in split view scenarios
- Performance on very large files (>10,000 lines) not optimized

## Contributing

Contributions are welcome! Please feel free to submit issues or pull requests.

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Submit a pull request

## License

This project is licensed under the MIT License - see the [LICENSE.txt](LICENSE.txt) file for details.

## Acknowledgments

- Inspired by AceJump for IntelliJ IDEA
- Based on the Rider Jumpy Plugin architecture
- Thanks to the Visual Studio extensibility team for the excellent SDK

## Support

If you encounter any issues or have questions:
- Open an issue on GitHub
- Check the Visual Studio Output window (View → Output) for debug messages
- Ensure Visual Studio SDK is properly installed

## Roadmap

- [ ] Add icon resource
- [ ] Publish to Visual Studio Marketplace
- [ ] Add unit tests
- [ ] Add configuration UI for customizing colors and behavior
- [ ] Support for multi-monitor setups
- [ ] Optimization for very large files
- [ ] Telemetry and usage analytics (opt-in)

---

**Happy jumping!** 🚀
