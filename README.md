# EventEase Blazor App

## Project Overview
EventEase is a Blazor WebAssembly app for managing and registering for events. Users can browse events, view details, register, and track attendance. The app demonstrates modern Blazor development with Microsoft Copilot assistance.

## Features
- Event Card component with fields and two-way data binding
- Routing between event list, details, and registration pages
- Input validation and error handling
- Registration form with validation
- State management for user sessions
- Attendance tracker for event participation
- Responsive UI and accessibility improvements

## How Copilot Assisted
- Generated foundational components and data binding logic
- Suggested routing setup and NotFound page
- Helped debug and optimize for performance and reliability
- Guided implementation of advanced features (forms, state management, attendance)
- Provided code for error handling, UI polish, and accessibility

## Getting Started
1. Clone the repository
2. Run `dotnet restore` to install dependencies
3. Run `dotnet run --project MyBlazorApp/MyBlazorApp.csproj`
4. Open the provided localhost URL in your browser

## Deployment
To publish for production:
```
dotnet publish -c Release --project MyBlazorApp/MyBlazorApp.csproj
```

## License
MIT
