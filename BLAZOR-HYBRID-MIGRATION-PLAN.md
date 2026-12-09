# Blazor Hybrid Migration Plan

## Overview
Migrate from Terminal.Gui to Blazor Hybrid for a modern, cross-platform GUI experience.

## Project Structure Changes

### New Project Setup
```
BrowserMigrationTool.Hybrid/
├── BrowserMigrationTool.Hybrid.csproj
├── Program.cs
├── MainWindow.xaml (WPF host)
├── MainWindow.xaml.cs
├── wwwroot/
│   ├── index.html
│   ├── css/
│   └── js/
├── Components/
│   ├── Pages/
│   │   ├── Home.razor
│   │   ├── ProfileManager.razor
│   │   ├── ExportWizard.razor
│   │   └── ImportWizard.razor
│   ├── Shared/
│   │   ├── MainLayout.razor
│   │   ├── NavMenu.razor
│   │   └── ProgressIndicator.razor
│   └── Services/
└── Services/ (shared from CLI)
```

### Dependencies Update
```xml
<PackageReference Include="Microsoft.AspNetCore.Components.WebView.Wpf" Version="8.0.0" />
<PackageReference Include="Microsoft.Extensions.Hosting" Version="8.0.0" />
<PackageReference Include="Microsoft.Extensions.DependencyInjection" Version="8.0.0" />
<PackageReference Include="Blazorise.Bootstrap5" Version="1.5.0" />
<PackageReference Include="Blazorise.Icons.FontAwesome" Version="1.5.0" />
```

## Migration Steps

### Phase 1: Project Setup
1. Create new Blazor Hybrid project
2. Copy existing services from CLI project
3. Set up dependency injection
4. Create basic layout

### Phase 2: Core Components
1. Profile selection component
2. Export wizard with progress tracking
3. Import wizard with validation
4. Settings management

### Phase 3: Advanced Features
1. Real-time progress updates
2. File system integration
3. Native file dialogs
4. System tray integration

## Benefits Over Terminal.Gui

### User Experience
- Modern, responsive design
- Intuitive mouse and keyboard navigation
- Rich data visualization
- Better error handling and validation
- Native file dialogs

### Developer Experience
- Component-based architecture
- Easy styling with CSS/Bootstrap
- Better state management
- Simpler async operations
- Rich debugging tools

### Technical Advantages
- Better cross-platform support
- Easier testing
- More flexible layouts
- Better accessibility support
- Future-proof technology stack

## Implementation Timeline
- Week 1: Project setup and basic layout
- Week 2: Core migration components
- Week 3: Advanced features and polish
- Week 4: Testing and deployment

## Fallback Plan
If Blazor Hybrid proves problematic, Avalonia remains a solid alternative with similar benefits but native UI controls.