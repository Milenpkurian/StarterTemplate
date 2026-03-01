# Copilot Instructions for StarterApp

## Architecture Overview

This is a **.NET Aspire** microservices application using .NET 10.0 with the Aspire.AppHost.Sdk pattern for service orchestration.

### Project Structure
- **StarterApp.AppHost**: Aspire orchestrator that manages the application lifecycle, service discovery, and dependencies. Always run this project to start the entire application.
- **StarterApp.ApiService**: Minimal API backend serving endpoints with OpenAPI support.
- **StarterApp.Web**: Blazor Server application with interactive server components.
- **StarterApp.ServiceDefaults**: Shared library providing OpenTelemetry, health checks, service discovery, and HTTP resilience to all services.

### Service Communication
Services use Aspire's service discovery with the `https+http://` URL scheme (HTTPS preferred, HTTP fallback). Example from [StarterApp.Web/Program.cs](src/StarterApp.Web/Program.cs#L15):
```csharp
client.BaseAddress = new("https+http://apiservice");
```

The service name `"apiservice"` matches the name registered in [StarterApp.AppHost/Program.cs](src/StarterApp.AppHost/Program.cs#L3-L4).

## Development Workflows

### Running the Application
1. **Start**: Run the `StarterApp.AppHost` project. This launches all services and the Aspire Dashboard.
2. **Monitor**: Access the Aspire Dashboard (URL shown in console) to view telemetry, logs, traces, and service health.
3. **Debug**: Set breakpoints in any service. The AppHost manages all services in development.

### Adding New Services
1. Create the project and reference `StarterApp.ServiceDefaults`.
2. Add `builder.AddServiceDefaults()` in Program.cs.
3. Register in AppHost using `builder.AddProject<Projects.YourService>("servicename")`.
4. Use `.WaitFor()` and `.WithReference()` for service dependencies.

### API Testing
Use `.http` files for endpoint testing. See [StarterApp.ApiService.http](src/StarterApp.ApiService/StarterApp.ApiService.http) for examples.

## Code Conventions

### Strict Analysis & Quality
- **All warnings are errors** ([Directory.Build.props](src/Directory.Build.props)). Three analyzers run: Meziantou, SonarAnalyzer, Roslynator.
- Code analysis is enforced in build (`EnforceCodeStyleInBuild: true`).
- Address all analyzer warnings before committing.

### C# Patterns
- **Nullable reference types** are enabled globally. Always handle null cases.
- **Implicit usings** are enabled. Common namespaces are auto-imported.
- **ConfigureAwait(false)**: Always use on `await` calls to prevent deadlocks. Example: `await app.RunAsync().ConfigureAwait(false);`
- **Primary constructors**: Prefer for simple dependency injection (see [WeatherApiClient.cs](src/StarterApp.Web/WeatherApiClient.cs#L8-L11)).
- **Sealed classes**: Use `sealed` for classes not intended for inheritance.
- **Extension methods**: Place service configuration extensions in the `Microsoft.Extensions.Hosting` namespace ([ServiceDefaultExtensions.cs](src/StarterApp.ServiceDefaults/ServiceDefaultExtensions.cs)).

### JSON Serialization
Use source generation for performance. Define `JsonSerializerContext` classes:
```csharp
[JsonSerializable(typeof(YourType[]))]
internal sealed partial class YourSerializationContext : JsonSerializerContext { }
```
See [WeatherSerializationContext.cs](src/StarterApp.Web/Models/WeatherSerializationContext.cs).

### Blazor Pages
- Use `@attribute [StreamRendering(true)]` for progressive rendering.
- Use `@attribute [OutputCache(Duration = X)]` for caching responses.
- Inject typed HttpClients directly (see [Weather.razor](src/StarterApp.Web/Components/Pages/Weather.razor#L6)).

## Dependency Management

**Central Package Management** is enabled ([Directory.Packages.props](src/Directory.Packages.props)).
- Never specify versions in `.csproj` files.
- Add all package versions to `Directory.Packages.props` using `<PackageVersion Include="..." Version="..." />`.
- Reference packages in projects with `<PackageReference Include="..." />` (no Version attribute).

## Built-in Features

### Service Defaults (`builder.AddServiceDefaults()`)
Automatically configures:
- **OpenTelemetry**: Metrics, traces, and logs with automatic instrumentation.
- **Health Checks**: `/health` (all checks) and `/alive` (liveness only) endpoints in development.
- **Service Discovery**: Resolve service names to endpoints.
- **HTTP Resilience**: Retry, timeout, and circuit breaker patterns on all HttpClients.

### Health Checks
Add custom checks to the health check builder. Tag with `"live"` for liveness-only checks:
```csharp
builder.Services.AddHealthChecks()
    .AddCheck("database", () => /* check */, ["live"]);
```

### Endpoint Configuration
- Use `.MapDefaultEndpoints()` to add health check endpoints.
- Use `.WithName()` for all Minimal API endpoints for OpenAPI naming.

## Runtime Configuration

- **Target runtime**: linux-x64 (set in [Directory.Build.props](src/Directory.Build.props#L9)).
- **Launch profiles**: Aspire Dashboard endpoints are preconfigured in [launchSettings.json](src/StarterApp.AppHost/Properties/launchSettings.json).

## Common Tasks

- **Add HTTP client**: Register with `builder.Services.AddHttpClient<T>()` and set BaseAddress using service discovery scheme.
- **Add middleware**: Insert between `app.UseHttpsRedirection()` and endpoint mapping.
- **Add Razor component**: Create in `Components/Pages/` with `@page` directive.
- **Add API endpoint**: Use `app.MapGet/Post/etc()` with `.WithName()` in ApiService Program.cs.
