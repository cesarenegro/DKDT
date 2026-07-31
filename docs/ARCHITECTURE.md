# Architecture

## Overview

DesktopDate is a Windows-only WPF application targeting `net10.0-windows`.

The application will be organized around a small MVVM-style structure with isolated services for:
- settings persistence;
- startup registration;
- tray icon management;
- monitor and DPI handling;
- desktop window interaction and Win32 interop;
- single-instance coordination;
- logging and restart flow.

Current implementation wiring:
- `App.xaml.cs` composes the application services and windows directly.
- `WidgetViewModel` drives the desktop widget text and appearance.
- `SettingsViewModel` provides live-edit bindings for the settings window preview.
- `SettingsService`, `StartupService`, `MonitorService`, `WindowInteractionService`, `TrayIconService`, and `SingleInstanceService` isolate platform concerns from the view layer.

## Repository Layout

```text
DesktopDate.sln

src/
└── DesktopDate/
    ├── Models/
    ├── ViewModels/
    ├── Views/
    ├── Services/
    ├── Interop/
    ├── Resources/
    └── Utilities/

tests/
└── DesktopDate.Tests/

installer/
└── DesktopDate.iss

docs/
artifacts/
```

## Current Technical Decisions

- UI framework: WPF
- Language: C#
- Selected SDK: .NET 10.0.302
- Selected target framework: `net10.0-windows`
- Installer technology: Inno Setup
- Default desktop host target for implementation: `StandardOverlay`
- WorkerW support: implemented as an isolated best-effort fallback path, not yet validated as a production default

## External Packages

Current package inventory:

1. `MSTest` version `4.0.2`
Purpose: test framework for the repository test project.
Licence: Microsoft package licence terms via NuGet.
Maintenance status: active Microsoft-maintained test framework distributed with current .NET templates.
Reason built-in APIs are insufficient: the .NET SDK does not include a built-in unit test runner or assertion framework without test packages.
