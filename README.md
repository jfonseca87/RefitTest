# RefitTest

A .NET 9 solution demonstrating **Refit**, the REST client interface generator for .NET. The solution contains two projects: a **Client API** that consumes a remote service using Refit-generated HTTP clients, and a **Server API** that provides a weather forecast endpoint with API key authentication.

The client uses Refit's `IWeatherForecastService` interface decorated with `[Get("/weatherforecast")]` to automatically generate an `HttpClient`-based implementation. A custom `TokenHeaderHandler` (`DelegatingHandler`) injects an `X-Api-Key` header into every outgoing request.

## Technologies / Libraries

- **.NET 9** (ASP.NET Core Minimal API)
- **Refit** 8.0.0 / **Refit.HttpClientFactory** 8.0.0 — REST client generation
- **Swashbuckle.AspNetCore** 9.0.6 — Swagger UI (both projects)
- **Microsoft.AspNetCore.OpenApi** 9.0.9

## Key Features

- **Refit interface** — `IWeatherForecastService` with `[Get("/weatherforecast")]` attribute, returning `ApiResponse<IEnumerable<WeatherForecast>>`.
- **Authentication handler** — `TokenHeaderHandler` adds `X-Api-Key: security-header-abc123z` to all outgoing requests.
- **Server API** — validates the `X-Api-Key` header (expected: `security-header-abc123`) and returns 401 Unauthorized on mismatch. Returns 5-day weather forecasts on success.
- **Client proxy** — client project acts as a BFF (Backend-for-Frontend), forwarding requests to the server.

## How to Run

1. Start the **Server API** first:
   ```bash
   dotnet run --project RefitTest.Server.API
   ```
   (runs on `http://localhost:5058` by default)

2. Start the **Client API** (in a separate terminal):
   ```bash
   dotnet run --project RefitTest.API
   ```
   (runs on a different port, e.g., `http://localhost:5000`)

3. Access the client's Swagger UI and call `GET /weatherforecast`. The client will forward the request to the server with the API key header.
