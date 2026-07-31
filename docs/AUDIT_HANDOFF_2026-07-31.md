# DesktopDate Audit Handoff

Date: 2026-07-31

## Local Paths

- Local repository root:
  `C:\Users\user\OneDrive\Documents\New project`
- Current solution:
  `C:\Users\user\OneDrive\Documents\New project\DesktopDate.sln`
- Latest publish output:
  `C:\Users\user\OneDrive\Documents\New project\artifacts\publish\win-x64\DesktopDate.exe`
- Latest installer output:
  `C:\Users\user\OneDrive\Documents\New project\artifacts\installer\DesktopDate-Setup-x64.exe`
- Installed application path used by the user during testing:
  `C:\Users\user\AppData\Local\Programs\DesktopDate\DesktopDate.exe`
- Runtime logs:
  `C:\Users\user\AppData\Local\DesktopDate\logs\`

## Repository and Publish State

- GitHub repository provided by user:
  `https://github.com/cesarenegro/DKDT`
- Pushed branch:
  `codex/desktopdate-v1`
- Verified successful commands during work:
  - `dotnet build .\DesktopDate.sln`
  - `dotnet test .\DesktopDate.sln`
  - `dotnet publish .\src\DesktopDate\DesktopDate.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o .\artifacts\publish\win-x64`
  - `C:\Program Files\Inno Setup 7\ISCC.exe .\installer\DesktopDate.iss`

## What Was Implemented

The repository was bootstrapped and turned into a WPF Windows desktop application with:

- widget window
- settings window
- about window
- tray icon service
- settings persistence service
- autostart service
- monitor service
- window interaction service
- single-instance service
- restart service
- logging service
- self-contained publish flow
- Inno Setup installer script

Main source areas:

- `src/DesktopDate/App.xaml.cs`
- `src/DesktopDate/Views/`
- `src/DesktopDate/ViewModels/`
- `src/DesktopDate/Services/`
- `installer/DesktopDate.iss`

## Verified Crash Causes

Two distinct crash causes were verified from runtime logs and source inspection.

### Crash 1: Save in Settings closed the app

Verified exception:

`System.InvalidOperationException: DialogResult can be set only after Window is created and shown as dialog.`

Verified cause:

- `SettingsWindow` was opened with `Show()`
- `Save_Click` and `Cancel_Click` set `DialogResult`
- WPF only allows `DialogResult` for windows shown via `ShowDialog()`

Verified source location that previously caused the crash:

- `src/DesktopDate/Views/SettingsWindow.xaml.cs`

Verified corrective change in source:

- `DialogResult = true;` removed from `Save_Click`
- `DialogResult = false;` removed from `Cancel_Click`
- handlers now only invoke events and call `Close()`

Current source status:

- This bug is fixed in source.

### Crash 2: Opening Settings failed after icon work

Verified exception:

`System.Windows.Markup.XamlParseException`

Inner exception:

`System.IO.IOException: Cannot locate resource 'views/resources/desktopdate.ico'.`

Verified cause:

- XAML window icon used a relative resource path
- WPF resolved that path relative to the `Views` folder
- the settings and about windows attempted to load a non-existent resource path

Verified source locations involved:

- `src/DesktopDate/Views/SettingsWindow.xaml`
- `src/DesktopDate/Views/AboutWindow.xaml`

Corrective action taken:

- the XAML `Icon=...` attribute was removed entirely from those windows

Current source status:

- This icon-related XAML crash path has been removed at the source level.
- Icon remains configured at the application/exe and installer level, not in settings/about window XAML.

## Why the User Still Saw Failures

The user tested multiple installed builds over time.

Verified mismatch observed during investigation:

- installed exe at
  `C:\Users\user\AppData\Local\Programs\DesktopDate\DesktopDate.exe`
  had an older timestamp than the regenerated publish/installer outputs during one of the checks

Conclusion:

- at least one observed runtime failure came from an older installed build that did not match the latest source state
- later a second verified failure came from the XAML icon resource issue

## Current Source-Level Risk Assessment

From verified source and logs, the two known fatal settings-window crashes were:

1. invalid `DialogResult` usage on a non-modal window
2. invalid WPF icon resource resolution from XAML

Both have been addressed in source.

This does not prove the application is fully stable in all runtime scenarios, but it does remove the two verified fatal causes discovered during this debugging session.

## Current Cleanup State

A cleanup attempt was started to remove installed DesktopDate files, local data, Start Menu entries, autostart entry, and workspace build artifacts.

Verified blocker during cleanup:

- deletion of
  `C:\Users\user\AppData\Local\Programs\DesktopDate\DesktopDate.exe`
  failed with access denied because the file was in use

This means the local environment may still contain a running or locked installed copy.

## Auditor Verification Checklist

Suggested deterministic checks for an auditor:

1. Inspect current source:
   - `src/DesktopDate/Views/SettingsWindow.xaml.cs`
   - `src/DesktopDate/Views/SettingsWindow.xaml`
   - `src/DesktopDate/Views/AboutWindow.xaml`
2. Confirm that:
   - `Save_Click` and `Cancel_Click` do not set `DialogResult`
   - settings/about window XAML does not reference the icon through a relative or pack URI
3. Build from source:
   - `dotnet build .\DesktopDate.sln`
4. Run tests:
   - `dotnet test .\DesktopDate.sln`
5. Publish:
   - `dotnet publish .\src\DesktopDate\DesktopDate.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o .\artifacts\publish\win-x64`
6. If validating installer:
   - compile `installer\DesktopDate.iss`
7. Before runtime validation, ensure no previous DesktopDate process or installed copy remains locked.
8. Validate:
   - open app
   - open settings
   - change a setting
   - click `Save`
   - confirm no crash

## Files Most Relevant To Audit

- `C:\Users\user\OneDrive\Documents\New project\src\DesktopDate\App.xaml.cs`
- `C:\Users\user\OneDrive\Documents\New project\src\DesktopDate\Views\SettingsWindow.xaml`
- `C:\Users\user\OneDrive\Documents\New project\src\DesktopDate\Views\SettingsWindow.xaml.cs`
- `C:\Users\user\OneDrive\Documents\New project\src\DesktopDate\Views\AboutWindow.xaml`
- `C:\Users\user\OneDrive\Documents\New project\src\DesktopDate\Services\TrayIconService.cs`
- `C:\Users\user\OneDrive\Documents\New project\src\DesktopDate\DesktopDate.csproj`
- `C:\Users\user\OneDrive\Documents\New project\installer\DesktopDate.iss`

## Bottom Line

Verified from evidence:

- the original settings save crash cause was real and source-fixed
- the later WPF icon resource crash cause was real and source-fixed by removing the window-level icon dependency
- runtime confusion was compounded by stale installed builds and at least one locked installed executable

This document is intended to give an analyst or auditor a source-grounded, evidence-based starting point without relying on assumptions.
