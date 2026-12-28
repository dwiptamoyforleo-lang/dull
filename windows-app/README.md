# DULL Windows app

DULL is a small Windows desktop app that can apply a deliberately low-quality red, black and white wallpaper, then close itself.

## Safety and behavior

- It changes the wallpaper only after the user presses **Apply wallpaper and exit** and confirms.
- It does not close other applications.
- It does not run in the background, start with Windows, or install persistence.
- It saves the wallpaper that was active before the change when Windows provides its path.
- **Restore previous wallpaper** attempts to restore that saved wallpaper.
- The generated wallpaper is saved visibly as `Pictures/DULL-Wallpaper.bmp`.

## Build

Open this folder on a Windows computer with the .NET 8 SDK installed and run:

```powershell
dotnet publish DULL.WindowsApp.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish
```

The executable will be `publish/DULL.exe`.

## GitHub Actions

The workflow at `.github/workflows/build-windows.yml` builds the executable on GitHub. Open the repository's **Actions** tab, select **Build DULL for Windows**, and download the `DULL-Windows-x64` artifact after the run succeeds.
