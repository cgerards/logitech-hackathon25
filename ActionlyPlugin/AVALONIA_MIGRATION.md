# Avalonia Migration Guide

## Overview

The ActionlyPlugin has been migrated from WPF to **Avalonia UI** to support cross-platform compatibility (Windows and macOS). The UI now runs in a separate process and communicates with the plugin via inter-process communication (IPC).

## Architecture

### Before (WPF)
- UI ran in the same process as the plugin
- Used `WpfPopupHost` with threading workarounds
- Windows-only (WPF + WindowsForms dependencies)

### After (Avalonia)
```
┌─────────────────────────────────┐
│   ActionlyPlugin (net8.0)        │
│   - Runs in Loupedeck service    │
│   - Handles plugin logic          │
│   - IPC Client                    │
└────────────┬────────────────────┘
             │
             │ Named Pipes IPC
             │
┌────────────┴────────────────────┐
│   ActionlyUI (net8.0)            │
│   - Separate Avalonia process    │
│   - Cross-platform UI            │
│   - IPC Server                   │
└─────────────────────────────────┘
```

## Key Components

### 1. ActionlyUI Project (New)
Location: `ActionlyPlugin/ActionlyUI/`

A standalone Avalonia application that provides the cross-platform UI:
- **Views**: DefaultView, LoadingView, ConfirmView, SettingsView
- **Services**: IPCServer for communication
- **Models**: UIMessage, UIResponse, AIResponse

### 2. IPC Communication
- **Protocol**: Named Pipes (`ActionlyUI_Pipe`)
- **Messages**: JSON-serialized messages
- **Flow**:
  1. Plugin sends `ShowPopup` message with state and data
  2. UI process displays appropriate view
  3. User interacts with UI
  4. UI sends response back to plugin
  5. Plugin processes response and executes actions

### 3. Process Management
- `AvaloniaUIHost`: Manages the Avalonia UI process lifecycle
- Starts process on-demand
- Monitors process health
- Handles cross-platform executable paths

### 4. New Command Implementation
- Old: `PromptCommand.cs` (deprecated)
- New: `PromptCommandNew.cs` (uses Avalonia UI via IPC)

## File Changes

### Added Files
```
ActionlyUI/
├── ActionlyUI.csproj
├── Program.cs
├── App.axaml
├── App.axaml.cs
├── Models/
│   └── UIMessage.cs
├── Services/
│   └── IPCServer.cs
└── Views/
    ├── PopUpWindow.axaml
    ├── PopUpWindow.axaml.cs
    ├── DefaultView.axaml
    ├── DefaultView.axaml.cs
    ├── LoadingView.axaml
    ├── LoadingView.axaml.cs
    ├── ConfirmView.axaml
    ├── ConfirmView.axaml.cs
    ├── SettingsView.axaml
    └── SettingsView.axaml.cs

src/
├── Helpers/
│   ├── IPCClient.cs
│   └── AvaloniaUIHost.cs
└── Actions/
    └── PromptCommandNew.cs
```

### Modified Files
- `ActionlyPlugin.csproj`: Removed WPF dependencies, added Avalonia UI build target
- Excluded old WPF files from build

### Deprecated Files (Not compiled)
- `Actions/PopUp.xaml.cs`
- `Actions/PromptCommand.cs`
- `Helpers/WpfPopupHost.cs`
- `Views/*.xaml.cs`

## Building

The project now builds in two stages:

```bash
# 1. Build Avalonia UI
cd ActionlyUI
dotnet build

# 2. Build Plugin (automatically builds Avalonia UI first)
cd ../src
dotnet build
```

The build process automatically:
1. Builds ActionlyUI project
2. Copies ActionlyUI binaries to plugin output directory
3. Creates plugin link file
4. Reloads plugin in Loupedeck service

## Cross-Platform Notes

### Windows
- Target Framework: `net8.0-windows`
- WindowsForms available for Control.MousePosition
- Executable: `ActionlyUI.exe`

### macOS
- Target Framework: `net8.0`
- WindowsForms NOT available
- Mouse position defaults to (100, 100)
- Executable: `ActionlyUI`

### Platform-Specific Code
The `ActionlyPlugin.csproj` now uses conditional compilation:

```xml
<TargetFramework Condition="$(OS) == 'Windows_NT'">net8.0-windows</TargetFramework>
<TargetFramework Condition="$(OS) != 'Windows_NT'">net8.0</TargetFramework>
<UseWindowsForms Condition="$(OS) == 'Windows_NT'">true</UseWindowsForms>
```

## Migration Checklist

- [x] Create Avalonia UI project structure
- [x] Port all XAML views to Avalonia syntax
- [x] Implement IPC communication (Named Pipes)
- [x] Create process launcher (AvaloniaUIHost)
- [x] Update plugin command to use IPC
- [x] Remove WPF dependencies
- [x] Configure cross-platform builds
- [x] Test on macOS (builds successfully)

## Testing

### Manual Testing
1. Build the plugin: `cd src && dotnet build`
2. The plugin will be linked and reloaded in Loupedeck service
3. Trigger the PromptCommandNew action
4. Verify:
   - ActionlyUI process starts
   - UI appears on screen
   - Input is captured correctly
   - AI response is displayed
   - Confirmation works
   - Commands execute properly

### Known Issues
- Mouse position tracking not implemented on macOS (uses default position)
- Old WPF files still present but excluded from build

## Future Improvements

1. **Mouse Position**: Implement cross-platform mouse cursor tracking
2. **Cleanup**: Remove deprecated WPF files completely
3. **IPC**: Consider HTTP/gRPC for more robust IPC
4. **Performance**: Optimize process startup time
5. **Testing**: Add unit tests for IPC communication

## Dependencies

### ActionlyPlugin
- .NET 8.0
- Google.GenAI
- System.Drawing.Common (cross-platform screenshot support)

### ActionlyUI
- .NET 8.0
- Avalonia 11.3.9
- Avalonia.Desktop
- Avalonia.Themes.Fluent

## Questions?

For issues or questions about this migration, please refer to:
- Avalonia Documentation: https://docs.avaloniaui.net/
- .NET IPC Documentation: https://learn.microsoft.com/en-us/dotnet/standard/io/pipe-operations
