# Quick Start Guide - Repository Setup

This guide will get you up and running with both private and public repositories in minutes.

## 🚀 Quick Setup (5 Minutes)

### Option 1: Automated Setup (Recommended)

**For Public Repository:**

```powershell
# Run the automated setup script
.\setup-public-repo.ps1

# Follow the on-screen instructions
```

### Option 2: Manual Setup

#### Step 1: Set Up Private Repository (Everything)

```bash
cd C:\Code\periodic-cleaner

# Initialize git
git init

# Add all files
git add .

# Commit
git commit -m "Initial commit - Full project"

# Create private repository on GitHub, then:
git remote add origin https://github.com/YOURUSERNAME/ephemeral-file-manager-private.git
git branch -M main
git push -u origin main
```

#### Step 2: Set Up Public Repository (Open Source)

```bash
# Navigate to parent directory
cd C:\Code

# Create public copy
mkdir periodic-cleaner-public
cd periodic-cleaner-public

# Initialize git
git init

# Copy files (excluding private folders)
robocopy ..\periodic-cleaner . /E /XD .git .gemini .specify specs bin obj

# Remove private files
del GEMINI.md
del SETUP_REPOSITORIES.md
del setup-public-repo.ps1

# Use public gitignore
copy .gitignore.public .gitignore
del .gitignore.public

# Commit
git add .
git commit -m "Initial public release v1.0.0"

# Create PUBLIC repository on GitHub, then:
git remote add origin https://github.com/YOURUSERNAME/ephemeral-file-manager.git
git branch -M main
git push -u origin main
```

## 📦 Create First Release

### Build the Executable

```bash
cd C:\Code\periodic-cleaner

dotnet publish src/EphemeralFileManager/EphemeralFileManager.csproj ^
  --configuration Release ^
  --runtime win-x64 ^
  --self-contained true ^
  -p:PublishSingleFile=true
```

**Output:** `src\EphemeralFileManager\bin\Release\net8.0-windows\win-x64\publish\EphemeralFileManager.exe`

### Create GitHub Release

1. Go to your **public** repository on GitHub
2. Click **"Releases"** → **"Create a new release"**
3. **Tag**: `v1.0.0`
4. **Title**: `Ephemeral File Manager v1.0.0`
5. **Description**:
   ```
   # 🎉 Initial Release
   
   Lightweight Windows utility for automated file cleanup!
   
   ## Features
   ✨ Monitor folders (Downloads, Desktop, etc.)
   ⏱️ Age-based cleanup rules
   🗑️ Multiple cleanup actions (Recycle, Archive, Delete)
   🔧 Simple system tray application
   
   ## Installation
   Download and run `EphemeralFileManager.exe` - that's it!
   
   ## Requirements
   - Windows 10+ (x64)
   - No .NET installation needed
   ```
6. **Attach** the `EphemeralFileManager.exe` file
7. Click **"Publish release"**

## ✅ Pre-Release Checklist

Before publishing:

- [ ] Update README.md with your GitHub username
- [ ] Test the executable on a clean machine
- [ ] Add screenshot to `docs/screenshot.png`
- [ ] All tests pass: `dotnet test`
- [ ] No build warnings: `dotnet build`

## 📝 Update README

Replace these placeholders in README.md:

```markdown
# Before:
git clone https://github.com/yourusername/ephemeral-file-manager.git
[Your Name](https://github.com/yourusername)

# After:
git clone https://github.com/YOUR_ACTUAL_USERNAME/ephemeral-file-manager.git
[Your Actual Name](https://github.com/YOUR_ACTUAL_USERNAME)
```

## 🎨 Add Screenshot

1. Run the application
2. Add a sample folder
3. Take a screenshot of the main window
4. Save as `docs/screenshot.png`
5. Commit and push

## 🔄 Ongoing Workflow

### When Making Changes

**Private Repository** (all work happens here first):
```bash
cd C:\Code\periodic-cleaner
# Make changes
git add .
git commit -m "Add new feature"
git push origin main
```

**Sync to Public** (after testing):
```bash
# Option 1: Re-run the script
.\setup-public-repo.ps1

# Then in public directory:
cd C:\Code\periodic-cleaner-public
git add .
git commit -m "Add new feature"
git push origin main
```

## 🛡️ What's Excluded from Public Repo

The public repository will NOT include:
- `.gemini/` - AI agent configuration
- `.specify/` - Project specifications
- `specs/` - Internal specs
- `GEMINI.md` - Agent rules
- `setup-public-repo.ps1` - Setup script
- `SETUP_REPOSITORIES.md` - Setup guide

## 📚 Full Documentation

For detailed instructions, see:
- **[SETUP_REPOSITORIES.md](SETUP_REPOSITORIES.md)** - Complete setup guide
- **[RELEASE_CHECKLIST.md](RELEASE_CHECKLIST.md)** - Release checklist
- **[CONTRIBUTING.md](CONTRIBUTING.md)** - Contributing guidelines

## 🆘 Troubleshooting

### "Remote already exists"
```bash
git remote remove origin
git remote add origin https://github.com/YOURUSERNAME/repo.git
```

### Verify what will be excluded
```bash
# In public directory, check:
dir /AD  # Should NOT see .gemini, .specify, specs
dir GEMINI.md  # Should not exist
```

### Test build in public repo
```bash
cd C:\Code\periodic-cleaner-public
dotnet build EphemeralFileManager.sln  # Should work!
```

## 🎯 Next Steps

After initial setup:

1. ⭐ Star your own repository (to make it visible)
2. 📝 Add repository topics: `windows`, `file-management`, `productivity`, `csharp`, `wpf`
3. 📄 Add repository description in GitHub settings
4. 🔧 Enable GitHub Discussions (Settings → Features)
5. 📢 Share with the community!

## ✨ Tips

- **Always develop in private repo first**
- **Test thoroughly before syncing to public**
- **Review files carefully before pushing to public**
- **Use the automated script for consistency**
- **Keep both repos in sync regularly**

---

**Need Help?** Check the full guides:
- Detailed Setup: [SETUP_REPOSITORIES.md](SETUP_REPOSITORIES.md)
- Release Process: [RELEASE_CHECKLIST.md](RELEASE_CHECKLIST.md)