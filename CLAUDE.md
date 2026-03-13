# Goals — Personal Goal Tracker

A personal goal tracking Android app built with .NET MAUI. All data is stored locally on the device using SQLite. No remote API.

## Tech Stack

| Layer | Choice |
|---|---|
| Language | C# 12 / .NET 9 |
| Framework | .NET MAUI (Android target) |
| Local DB | SQLite via `sqlite-net-pcl` |
| Architecture | MVVM (ViewModels + Services) |
| UI | MAUI controls + XAML |

## Project Structure

```
Goals/
├── Models/             # Plain data classes mapped to SQLite tables
│   ├── Goal.cs
│   ├── Milestone.cs
│   └── GoalTask.cs
├── Services/           # Business logic and data access
│   ├── IDatabaseService.cs
│   └── DatabaseService.cs
├── ViewModels/         # MVVM view models (INotifyPropertyChanged)
│   ├── BaseViewModel.cs
│   └── GoalListViewModel.cs
├── Views/              # MAUI Pages and controls (XAML + code-behind)
├── Platforms/          # Platform-specific Android code
└── Goals.csproj
```

## Bootstrapping the Project

If starting fresh, create the MAUI project first, then add sqlite-net-pcl:

```bash
# Create the MAUI project
dotnet new maui -n Goals

# Add SQLite package
dotnet add package sqlite-net-pcl
dotnet add package SQLitePCLRaw.provider.dynamic_cdecl
```

## Development Commands

```bash
# Build for Android
dotnet build -f net9.0-android

# Run on connected device or emulator
dotnet run -f net9.0-android

# Run tests
dotnet test

# Restore packages
dotnet restore
```

## Architecture

- **Models** are plain C# classes decorated with `sqlite-net-pcl` attributes (`[Table]`, `[PrimaryKey]`, etc.)
- **DatabaseService** owns the `SQLiteAsyncConnection` and exposes async CRUD methods
- **ViewModels** depend on `IDatabaseService` (injected), never on `DatabaseService` directly
- **Views** bind to ViewModels via MAUI data binding — no logic in code-behind

### Data Model

```
Goal
 └── Milestone (many per goal, ordered)
      └── GoalTask (many per milestone, ordered)
```

Progress on a Goal is derived from the completion ratio of its Tasks.

## Conventions

- All database access is async (`sqlite-net-pcl` async API)
- ViewModels expose `ObservableCollection<T>` for list data
- Use `IsBusy` guard in ViewModels to prevent concurrent loads
- Prefer `IDatabaseService` over `DatabaseService` in all consumers
- Commit messages: imperative mood — "Add goal detail page", not "added goal detail page"

## Notes for Claude

- Android-only; do not add iOS/Windows targets
- No remote API — all persistence is local SQLite
- Keep it simple: avoid over-engineering for a personal app
- When adding a new screen: create Model (if needed) → Service method → ViewModel → View
