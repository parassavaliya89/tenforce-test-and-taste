# TenForce – Test & Taste Developer Exercise

This repository contains the **original TenForce Test & Taste starter project**, extended in-place for the requested exercise. The existing solution and console application structure have been preserved.

## Exercise implementation

The requested extension is:

> List all planets that have at least one moon and show the average temperature of those moons.

### Changes made

- Added `AverageTemperature` to `MoonDto` and `Moon`.
- Added `Planet.AverageMoonTemperature` to calculate the average of available moon temperatures.
- Temperatures without a value are ignored instead of being treated as zero.
- Added a bulk body-temperature API request that loads all body temperatures in one call.
- Replaced the original one-request-per-moon approach with an in-memory moon-temperature lookup, reducing network calls substantially.
- Used a dedicated `BodyTemperatureDto` so the bulk temperature response does not depend on the nested moon-reference JSON converter.
- Added HTTP status/error handling for the bulk moon-temperature request.
- Replaced the original placeholder `AverageMoonGravity` output with the requested average moon temperature output.
- Kept the existing planet/moon and moon/mass outputs intact.
- Added execution progress messages such as `Loading...`, `Writing...`, and `Processing completed.`.
- Kept the existing DTO, domain object, service and output-service separation.

## Design motivation

The calculation belongs in the domain model because average temperature is a property derived from a planet's moons. The output service is responsible only for presenting the result. API/JSON concerns remain in DTOs and services.

The average is calculated only from moons that contain a temperature value. Returning `null` when no moon has a temperature prevents a missing API value from incorrectly affecting the average.

The implementation intentionally extends the supplied project rather than replacing it with a new application.

## Project

- Solution: `Test-Taste-Console-Application.sln`
- Console project: `Test-Taste-Console-Application`
- Target framework: .NET 5.0 (preserved from the supplied starter project)
- JSON: Newtonsoft.Json
- Dependency injection: Microsoft.Extensions.DependencyInjection
- Logging: log4net

## Run

The original exercise was written before the Solar System API introduced mandatory authentication. The current API requires a free bearer token for every API call.

The interviewer confirmed that, for this exercise, the token should be hardcoded in the submitted project.

Open:

`Test-Taste-Console-Application/Domain/Services/HttpClientService.cs`

and replace:

```csharp
private const string ApiToken = "PASTE_YOUR_API_TOKEN_HERE";
```

with the token generated for the email used for the exercise.

The application displays:

1. Planets with at least one moon and their average moon temperature in Kelvin.
2. All moons and their mass.
3. All planets and their moons.

The temperature calculation ignores moons for which the API does not provide a temperature instead of treating missing data as zero.

The planet-temperature operation loads moon temperatures in one API request and maps them to the existing planet/moon relationships in memory.

## Git workflow used for the exercise

The exercise asks for a `main` branch and an intermediate branch named `TenForce-yourinitials`. For this submission the initials are represented as `PS`, so the working branch is `TenForce-PS`.

Recommended commands:

```bash
git checkout -b TenForce-PS
git add .
git commit -m "Implement average moon temperature"
git checkout main
git merge TenForce-PS
git push -u origin main
```

## API token for this exercise

The current Solar System API requires a bearer token. The interviewer confirmed that the token generated for the exercise email should be hardcoded in the submitted test project. Replace the placeholder in `HttpClientService.cs` before running and submitting the project.

Submission branch: TenForce-PS.
