# DesktopDate

DesktopDate is a Windows desktop widget built with C# and WPF.

V1 scope:
- Display the current weekday.
- Display the current full date.
- Optionally display the current time.
- Run as a lightweight transparent desktop element with local settings and tray control.

Current implementation state:
- Phase 0 inspection completed.
- Initial DesktopDate application shell implemented.
- Self-contained `win-x64` publish generated.
- Installer script prepared, but Inno Setup is not installed yet.

Environment selected during inspection:
- .NET SDK: 10.0.302
- Target framework: `net10.0-windows`
- Architecture target: `win-x64`
- Development OS: Windows 11 Pro, build 10.0.26100

Build:

```powershell
dotnet build .\DesktopDate.sln
```

Test:

```powershell
dotnet test .\DesktopDate.sln
```

Publish:

```powershell
dotnet publish .\src\DesktopDate\DesktopDate.csproj `
  -c Release `
  -r win-x64 `
  --self-contained true `
  -p:PublishSingleFile=true `
  -p:IncludeNativeLibrariesForSelfExtract=true `
  -o .\artifacts\publish\win-x64
```

Current publish output:
- `artifacts/publish/win-x64/DesktopDate.exe`

Installer:
- Script: `installer/DesktopDate.iss`
- Output target: `artifacts/installer/DesktopDate-Setup-x64.exe`
- Status: not generated yet because Inno Setup is not installed on this machine.
