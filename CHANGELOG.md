# Changelog

All notable changes to the "Jumpy" Visual Studio extension will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added
- Initial release of Jumpy for Visual Studio
- Quick cursor navigation using two-letter labels
- Keyboard shortcut activation (Shift+Enter)
- Word boundary detection
- CamelCase boundary detection
- Visual overlay with color-coded labels
- Keyboard input handling with visual feedback
- Escape key to cancel
- Backspace support for correcting input

### Known Issues
- Icon resource needs to be added
- Not yet tested with split view scenarios
- Performance on very large files not optimized

## [1.0.0] - TBD

### Added
- First stable release
- Core functionality:
  - Label generation (aa-zz, up to 676 positions)
  - Word position finding in visible viewport
  - WPF adorner-based overlay rendering
  - Keyboard input interception
  - Cursor navigation and scrolling
- Based on Rider Jumpy Plugin architecture
- MIT License

---

## Release Process

1. Update version in `source.extension.vsixmanifest`
2. Update this CHANGELOG with release date
3. Build in Release configuration
4. Test the .vsix file
5. Tag the commit with version number
6. Create GitHub release with .vsix attached
7. (Future) Publish to Visual Studio Marketplace
