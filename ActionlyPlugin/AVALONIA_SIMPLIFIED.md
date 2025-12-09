# Avalonia In-Process Implementation (Simplified)

## Overview

The ActionlyPlugin now uses **Pure C# Avalonia UI** running **in-process** for cross-platform compatibility (Windows & macOS). No XAML, no separate processes, no IPC complexity.

## Architecture

```
┌─────────────────────────────────────┐
│   ActionlyPlugin (net8.0)           │
│   ├─ Plugin Logic                   │
│   ├─ AvaloniaPopupHost               │
│   │   └─ Dedicated UI Thread (STA)  │
│   └─ Avalonia Views (Pure C#)       │
│       ├─ PopUpWindow                 │
│       ├─ DefaultView                 │
│       ├─ LoadingView                 │
│       ├─ ConfirmView                 │
│       └─ SettingsView                │
└─────────────────────────────────────┘
```

## Key Features

✅ **Cross-Platform**: Works on both Windows and macOS
✅ **In-Process**: No separate process or IPC needed
✅ **Pure C#**: All UI built in code, no XAML compilation issues
✅ **Simple**: Similar pattern to the old WPF implementation
✅ **Threadsafe**: Dedicated STA thread for Avalonia UI

## Files

### Core Files
- `Helpers/AvaloniaPopupHost.cs` - Manages Avalonia UI thread (like WpfPopupHost)
- `Actions/PromptCommandAvalonia.cs` - Main command using Avalonia UI

### View Files (Pure C#)
- `AvaloniaViews/PopUpWindow.cs` - Main window container
- `AvaloniaViews/DefaultView.cs` - Initial input view
- `AvaloniaViews/LoadingView.cs` - AI processing indicator
- `AvaloniaViews/ConfirmView.cs` - Action confirmation
- `AvaloniaViews/SettingsView.cs` - Settings configuration

## How It Works

1. **UI Thread Initialization**
   ```csharp
   AvaloniaPopupHost.ShowDialog(() =>
   {
       var window = new PopUpWindow();
       window.SetState(PopUpState.Default, pluginPath);
       return window;
   });
   ```

2. **Dedicated Thread**
   - AvaloniaPopupHost creates a dedicated STA thread for Avalonia
   - Thread runs Avalonia application with `ShutdownMode.OnExplicitShutdown`
   - Windows are created on-demand via `Dispatcher.UIThread`

3. **Pure C# UI**
   ```csharp
   var button = new Button
   {
       Width = 32,
       Content = new TextBlock { Text = "➤" },
       Background = new SolidColorBrush(Color.Parse("#FF2A8BF2"))
   };
   button.Click += (s, e) => HandleSubmit();
   ```

4. **State Management**
   - `PopUpWindow.SetState(PopUpState state)` switches between views
   - States: Default → Loading → Confirm
   - Settings accessible from any state

## Usage Example

```csharp
// In your command
var popup = AvaloniaPopupHost.ShowDialog(() =>
{
    var window = new PopUpWindow { PluginPath = path };
    window.SetState(PopUpState.Default, path);
    return window;
});

// Get user input
var userText = popup.EnteredText;

// Show loading
AvaloniaPopupHost.Invoke(() => popup.SetState(PopUpState.Loading));

// Process AI
var aiResponse = await aiClient.GenerateAsync(userText);
popup.AiResponse = aiResponse;

// Show confirmation
AvaloniaPopupHost.Invoke(() => popup.SetState(PopUpState.Confirm));

// Execute if confirmed
if (popup.AiResponse != null)
{
    executor.ExecuteCombination();
}
```

## Building

```bash
cd src
dotnet build
```

That's it! No separate UI project to build.

## Platform Support

### Windows (net8.0-windows)
- Full support
- WindowsForms available for mouse tracking
- Screenshots via System.Drawing

### macOS (net8.0)
- Full Avalonia UI support
- Mouse position defaults to center
- Screenshots need alternative implementation

## Advantages Over Previous Approaches

### vs. WPF (Original)
- ✅ Cross-platform (macOS support)
- ✅ Better threading model
- ✅ Modern UI framework

### vs. Separate Process Avalonia
- ✅ Much simpler (no IPC)
- ✅ Faster startup
- ✅ Easier debugging
- ✅ Fewer moving parts

### vs. XAML Avalonia
- ✅ No code generation conflicts
- ✅ Simpler build process
- ✅ More explicit control
- ✅ Easier to understand

## Dependencies

```xml
<PackageReference Include="Avalonia" Version="11.3.9" />
<PackageReference Include="Avalonia.Desktop" Version="11.3.9" />
<PackageReference Include="Avalonia.Themes.Fluent" Version="11.3.9" />
```

## Known Limitations

1. **Mouse Position**: Currently defaults to center on macOS (needs platform-specific implementation)
2. **Screenshots**: System.Drawing APIs are Windows-only (needs cross-platform alternative)
3. **SetApartmentState**: Warning on macOS (functionally works, just uses different threading)

## Future Enhancements

1. Cross-platform mouse cursor tracking
2. Cross-platform screenshot capture (using Avalonia or SkiaSharp)
3. Animated loading indicator
4. Keyboard shortcuts
5. Theme customization

## Troubleshooting

### UI doesn't appear
- Check logs for Avalonia initialization errors
- Ensure plugin has UI permissions

### Window positioning issues
- Avalonia uses `WindowStartupLocation.CenterScreen` by default
- Can be customized per-platform if needed

### Build errors
- Ensure all Avalonia packages are version 11.3.9
- Clean and rebuild: `dotnet clean && dotnet build`

## Migration Notes

If migrating from WPF:
1. Remove WPF-specific code (already excluded in csproj)
2. Use `PromptCommandAvalonia` instead of `PromptCommand`
3. Test on both platforms
4. Logo file copied to `AvaloniaViews/actionly-logo.png`

## Summary

This implementation provides the best balance of:
- **Simplicity**: In-process, pure C#
- **Cross-platform**: Windows & macOS support
- **Maintainability**: Single codebase, no XAML
- **Reliability**: Proven Avalonia framework

Perfect for plugins that need cross-platform UI without complexity!
