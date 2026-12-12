# Module 9 – Serilog Logging for Student API

This is the Module 6 Student API pattern with structured logging added.

## NuGet packages
The project file includes:
- `Serilog.AspNetCore`
- `Serilog.Sinks.Console`
- `Serilog.Sinks.File`

## Logging configuration
`Program.cs` configures both console output and daily rolling files at `logs/student-api-.txt`. The actual generated filename includes the date, for example `student-api-20261211.txt`.

## Controller logging
- `LogInformation`: successful student retrieval and other successful operations.
- `LogWarning`: missing student IDs and duplicate IDs.
- `LogError`: unexpected exception, including the exception object and stack trace.

Structured placeholders such as `{StudentId}` are used instead of string interpolation. This allows log systems to store the ID as a searchable property.

Run `dotnet run`. To test:
- `GET /api/students/1` – information log.
- `GET /api/students/999` – warning log and 404.
- `GET /api/students/9999?simulateError=true` – simulated exception, error log and 500.

The simulated error query parameter is included only to demonstrate the required exception logging; remove it in a real production API.
