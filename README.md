# MediatR-CQRS-Alternatives

A sample ASP.NET Core API that implements the **CQRS** (Command Query Responsibility Segregation) pattern using **Cortex.Mediator**, a lightweight mediator library alternative to MediatR. The project demonstrates clean architecture with separate Domain and Application layers.

The API exposes two endpoints: `GET /weatherforecast` (a query) and `POST /user` (a command). The query handler returns a random 5-day weather forecast, while the command handler creates a `User` from a `UserDto` payload. Both handlers include a small artificial delay to simulate real-world processing.

The solution uses Cortex.Mediator's `IQuery<T>`/`ICommand<T>` abstractions with default pipeline behaviors, registered via `AddCortexMediator()` in the Application layer's dependency injection.

## Technologies / Libraries

- .NET 9
- ASP.NET Core Minimal APIs
- Cortex.Mediator 2.1 (CQRS/mediator library)
- Swashbuckle / Swagger

## Key Features / Components

- **CQRS with Cortex.Mediator** — Queries (`GetWeatherForecastQuery`) and Commands (`AddUserCommand`) are handled separately with dedicated handler classes.
- **Clean Architecture** — Three projects: Domain (models/DTOs), Application (commands/queries/handlers), and API (endpoints).
- **Pipeline Behaviors** — `AddDefaultBehaviors()` adds cross-cutting concerns like logging/validation to the mediator pipeline.

## How to Run

1. Run the API project. Swagger UI will be available at the root URL in development mode.
2. `GET /weatherforecast` — Returns a list of 5 random weather forecasts.
3. `POST /user` — Accepts a JSON body with `name` and `email`, returns a created `User` with a generated ID.
