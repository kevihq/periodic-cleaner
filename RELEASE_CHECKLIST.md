# Release Checklist

Use this checklist when preparing a new release of Ephemeral File Manager.

## Pre-Release Preparation

### Code Quality
- [ ] All unit tests pass (`dotnet test EphemeralFileManager.sln`)
- [ ] No build warnings or errors
- [ ] Code follows project coding standards (see CONTRIBUTING.md)
- [ ] All new features are documented
- [ ] README.md is up to date

### Version Update
- [ ] Update version number in project file (if applicable)
- [ ] Update CHANGELOG.md (or create one) with release notes
- [ ] Review and update README.md roadmap if features were completed

### Testing
- [ ] Manually test all core features:
  - [ ] Add folder functionality
  - [ ] Edit folder functionality
  - [ ] Remove folder functionality
  - [ ] Folder browser dialog works
  - [ ] Age threshold validation works
  - [ ] All cleanup actions work (Recycle Bin, Archive, Delete)
  - [ ] System tray icon functions correctly
  - [ ] Configuration persists between sessions
- [ ] Test on Windows 10
- [ ] Test on Windows 11 (if possible)
- [ ] Test with various folder paths (including special characters, long paths)

### Documentation
- [ ] Screenshot is current and reflects latest UI
- [ ] All documentation links work
- [ ] CONTRIBUTING.md is accurate
- [ ] Issue templates are appropriate

## Build Release Executable

### Create Release Build
```bash
dotnet publish src/EphemeralFileManager/EphemeralFileManager.csproj \
  --configuration Release \
  --runtime win-x64 \
  --self-contained true \
  -p:PublishSingleFile=true
```

### Verify Executable
- [ ] Executable runs without .NET installed (test on clean VM if possible)
- [ ] File size is reasonable (~60-150 MB)
- [ ] Executable is at: `src\EphemeralFileManager\bin\Release\net8.0-windows\win-x64\publish\EphemeralFileManager.exe`
- [ ] Test the executable on a clean machine (or in a VM)

### Optional: Create Additional Builds
- [ ] ARM64 build for Surface devices (if needed)
  ```bash
  dotnet publish src/EphemeralFileManager/EphemeralFileManager.csproj \
    --configuration Release \
    --runtime win-arm64 \
    --self-contained true \
    -p:PublishSingleFile=true
  ```

## Repository Preparation

### Private Repository
- [ ] All changes committed
- [ ] Version tagged (e.g., `git tag v1.0.0`)
- [ ] Pushed to GitHub
  ```bash
  git push origin main
  git push origin --tags
  ```

### Public Repository
- [ ] Run `setup-public-repo.ps1` to create clean copy
- [ ] Review all files to ensure no private data included
- [ ] Verify .gitignore is correct
- [ ] Test build in public repository copy
- [ ] All changes committed
- [ ] Version tagged (same as private repo)
- [ ] Pushed to GitHub

## GitHub Release

### Create Release on GitHub
1. [ ] Go to public repository on GitHub
2. [ ] Click "Releases" → "Create a new release"
3. [ ] Choose tag version (e.g., `v1.0.0`)
4. [ ] Release title: `Ephemeral File Manager v1.0.0`
5. [ ] Write release notes (see template below)
6. [ ] Attach `EphemeralFileManager.exe`
7. [ ] Mark as "Latest release" (if applicable)
8. [ ] Mark as "Pre-release" (if beta/alpha)
9. [ ] Click "Publish release"

### Release Notes Template
```markdown
## 🎉 Ephemeral File Manager v1.0.0

[Brief description of what's new in this release]

### ✨ New Features
- Feature 1
- Feature 2

### 🐛 Bug Fixes
- Fix 1
- Fix 2

### 🔧 Improvements
- Improvement 1
- Improvement 2

### 📦 Installation

**Download `EphemeralFileManager.exe` and run it - no installation required!**

### 📋 Requirements
- Windows 10 or later (x64)
- No .NET runtime required (self-contained)

### 🔗 Links
- [Documentation](../../wiki)
- [Report Issues](../../issues)
- [Contribute](../../blob/main/CONTRIBUTING.md)

### 💬 Feedback
Please report any issues or suggest features in our [Issues](../../issues) section!
```

## Post-Release

### Announcements
- [ ] Update repository description and topics (if first release)
- [ ] Post announcement in Discussions (if enabled)
- [ ] Share on relevant forums/communities (optional)
- [ ] Update personal website/portfolio (optional)

### Repository Maintenance
- [ ] Close completed issues referenced in release
- [ ] Update project board (if using GitHub Projects)
- [ ] Review and respond to any immediate feedback

### Documentation
- [ ] Add release to CHANGELOG.md
- [ ] Update installation instructions if needed
- [ ] Archive old releases (if applicable)

## Rollback Plan (If Issues Arise)

If critical issues are discovered post-release:

1. [ ] Mark release as "Pre-release" on GitHub
2. [ ] Add warning to release notes
3. [ ] Create hotfix branch
4. [ ] Fix issue
5. [ ] Create new patch release (e.g., v1.0.1)
6. [ ] Follow this checklist again for hotfix release

## Version Numbering

Follow [Semantic Versioning](https://semver.org/):
- **MAJOR** version (1.x.x): Incompatible API changes
- **MINOR** version (x.1.x): New features, backwards compatible
- **PATCH** version (x.x.1): Bug fixes, backwards compatible

### Examples
- `v1.0.0`: Initial release
- `v1.1.0`: Added new feature (e.g., custom schedules)
- `v1.1.1`: Fixed critical bug
- `v2.0.0`: Breaking change (e.g., new config file format)

## Notes

- Always test the release build before publishing
- Keep release notes clear and user-friendly
- Respond promptly to issues reported after release
- Consider creating a discussion thread for each major release
- Back up the release executable in a safe location

---

**Last Updated**: 2024
**Template Version**: 1.0