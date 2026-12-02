# Appointments API

ASP.NET Core service for a doctor's working hours, schedule exceptions, and appointments. It stores them in one PostgreSQL database.

Persistence uses Dapper. Each use case is a MediatR command or query. HTTP endpoints are not implemented yet.

Target framework: **.NET 10** (`net10.0`). Nullable reference types and implicit usings are enabled in every project.

## Solution layout

```
AppointmentsApi.slnx
AppointmentsApi.Api/              HTTP host
AppointmentsApi.Application/      MediatR commands, queries, validation
AppointmentsApi.Domain/           entities and persistence contracts
AppointmentsApi.Infrastructure/   Dapper, PostgreSQL, repositories, SQL scripts
```

`AppointmentsApi.Domain`, `AppointmentsApi.Application`, and `AppointmentsApi.Infrastructure` are class libraries. Do not set `OutputType` to `Exe`. The API project is the only executable.

Dependency direction:

```
Api ──► Application ──► Domain
 │
 └──► Infrastructure ──► Domain
```

Application does not reference Infrastructure. Infrastructure does not reference Application. Domain and Application do not reference Dapper or Npgsql.

## How a request runs

`Program.cs` calls `AddApplication()` and `AddInfrastructure()`. There is one database. Commands and queries use the same repositories.

A caller sends one request object through `IMediator.Send`. MediatR finds the single handler for that type. Two pipeline behaviors run around the handler:

1. `ValidationBehavior` runs the FluentValidation validator for that request. A failed validator throws `ValidationException` and the handler does not run.
2. `TransactionBehavior` opens `IDbTransactionScope` for a command, then commits after the handler returns. A query does not open a transaction. Each repository call outside a transaction opens and closes its own connection. Inside a transaction, repositories reuse that connection. `CompleteAppointment` updates the appointment and inserts the result in one transaction.

`ICommand<TResponse>` and `IQuery<TResponse>` both extend MediatR `IRequest<TResponse>`. The transaction behavior checks the command interface. MediatR runs the last registered behavior first, so validation is registered after the transaction behavior.

`AppointmentHandlers.cs` contains `AppointmentCommandHandlers` and `AppointmentQueryHandlers`. `SchedulingHandlers` implements every scheduling handler. `AppointmentValidators` and `SchedulingValidators` group one public validator per request. `AddApplication` scans the assembly for handlers and validators. Command records live under `Appointments/Commands` and `Scheduling/Commands`. Query records live under `Appointments/Queries` and `Scheduling/Queries`. Response records sit next to the feature they describe. `Mappings` holds the extension methods that copy a command onto an entity and an entity onto a response.

`ScheduleReader` loads hours, exceptions, and occupying appointments for one doctor and date. `TimeSlotCalculator` turns those into slots. A slot starts at a working-window start and steps by the service duration. `Scheduled` and `Completed` appointments occupy time. `Cancelled` and `NoShow` do not. A day off removes the day. A blocked interval is cut out. Extra hours are added. Booking and rescheduling accept a start only when it is one of those slots and does not overlap another occupying appointment for that doctor.

Service duration and the doctor who offers the service come from Facility through `IServiceCatalog`. This solution does not register an implementation yet. `GetAvailableTimeSlots`, `BookAppointment`, and `RescheduleAppointment` cannot run until Infrastructure provides that client. The other requests use only this database.

List queries use `PageNumber` starting at 0 and `PageSize` from 1 to 100. They return `PagedResult<T>`.

A missing row throws `KeyNotFoundException`. Changing an appointment that is not `Scheduled` throws `InvalidOperationException`.

## Projects

### AppointmentsApi.Domain

Business model and persistence contracts. No reference to the other projects. No NuGet packages.

| Folder | Contents |
| --- | --- |
| `Entities` | `DoctorWorkingHoursEntity`, `ScheduleExceptionEntity`, `AppointmentEntity`, `AppointmentResultEntity` |
| `Enum` | `AppointmentStatus`, `ScheduleExceptionType` |
| `Interfaces` | One repository interface per entity, plus `IDbTransactionScope` |

Entities do not inherit a base type and do not keep navigation properties. `DoctorId`, `PatientId`, and `ServiceId` are `Guid` values from Profiles and Facility. This database has no foreign key to those tables.

`AppointmentStatus` is `Scheduled` (1), `Completed` (2), `Cancelled` (3), `NoShow` (4). `ScheduleExceptionType` is `DayOff` (1), `Blocked` (2), `ExtraHours` (3).

Each repository interface declares `CountAsync`, `GetAsync`, `GetAllAsync`, `AddAsync`, `AddRangeAsync`, `UpdateAsync`, `UpdateRangeAsync`, `RemoveAsync`, and `RemoveRangeAsync`. Read methods take an `Expression` predicate. The interfaces do not share a base interface.

### AppointmentsApi.Application

Use cases. References Domain only.

| Folder | Contents |
| --- | --- |
| `Common` | `ICommand`, `IQuery`, `ValidationBehavior`, `TransactionBehavior`, `PagedResult`, `UtcTime` |
| `Commands` | Command records for scheduling and appointments, under `Scheduling/Commands` and `Appointments/Commands` |
| `Queries` | Query records for scheduling and appointments, under `Scheduling/Queries` and `Appointments/Queries` |
| `Scheduling` | `SchedulingHandlers`, `SchedulingValidators`, `ScheduleReader`, working hours, exceptions, and timeslots |
| `Appointments` | `AppointmentCommandHandlers`, `AppointmentQueryHandlers`, `AppointmentValidators`, book, reschedule, cancel, no-show, complete, and reads |
| `Mappings` | `DoctorWorkingHoursMappingExtensions`, `ScheduleExceptionMappingExtensions`, `AppointmentMappingExtensions`, `AppointmentResultMappingExtensions` |

`DependencyInjection.AddApplication` scans the assembly for MediatR handlers and FluentValidation validators, registers both pipeline behaviors, and registers `ScheduleReader`.

Working hours store `DayOfWeek`, `StartTime`, and `EndTime` as clinic clock times. Appointment `StartsAt` and `EndsAt` are UTC instants. The calculator combines a `DateOnly` with those clock times as UTC.

### AppointmentsApi.Infrastructure

PostgreSQL persistence. References Domain only.

| Folder | Contents |
| --- | --- |
| `Data` | `DatabaseOptions`, `NpgsqlConnectionFactory`, `DbSession`, `DatabaseTransactionScope` |
| `Repositories` | One repository per entity, plus `SqlPredicateBuilder` |
| `Scripts` | `001_init.sql` |

`DatabaseOptions` binds the `AppointmentsDb` section: `Host`, `Port`, `Database`, `Username`, `Password`. `NpgsqlConnectionFactory` builds the Npgsql connection string from those parts. Domain interfaces do not mention connections.

Each repository owns its SQL text. `SqlPredicateBuilder` turns the repository `Expression` into a `WHERE` clause. It supports `string.ToLower()` and `string.Contains()` (`ILIKE`). Insert, update, and delete run immediately. Repositories do not share a base class.

`DependencyInjection.AddInfrastructure` requires every `AppointmentsDb` value and registers the connection factory, the transaction scope, and the four repositories.

`001_init.sql` creates:

| Table | Columns |
| --- | --- |
| `DoctorWorkingHours` | `Id uuid` primary key, `DoctorId uuid` not null, `DayOfWeek integer` not null, `StartTime time` not null, `EndTime time` not null |
| `ScheduleExceptions` | `Id uuid` primary key, `DoctorId uuid` not null, `Date date` not null, `Type integer` not null, `StartTime time` null, `EndTime time` null |
| `Appointments` | `Id uuid` primary key, `DoctorId uuid` not null, `PatientId uuid` not null, `ServiceId uuid` not null, `StartsAt timestamptz` not null, `EndsAt timestamptz` not null, `Status integer` not null, `CreatedAt timestamptz` not null, `UpdatedAt timestamptz` not null |
| `AppointmentResults` | `Id uuid` primary key, `AppointmentId uuid` not null unique, `Title text` not null, `Description text` not null, `Recommendations text` not null |

Column names match the C# property names. `AppointmentId` is unique so an appointment has at most one result.

### AppointmentsApi.Api

The executable web project. References Application and Infrastructure.

`Program.cs` registers the application and infrastructure services and starts the host. There are no controllers, authentication, or Swagger endpoints yet. The process listens on `http://+:5096` in Docker and on the `http` launch profile at `http://localhost:5096`.

## NuGet packages

| Project | Package | Version |
| --- | --- | --- |
| Application | MediatR | 12.5.0 |
| Application | FluentValidation | 12.2.0 |
| Application | FluentValidation.DependencyInjectionExtensions | 12.2.0 |
| Infrastructure | Dapper | 2.1.89 |
| Infrastructure | Npgsql | 10.0.3 |
| Infrastructure | Microsoft.Extensions.Configuration.Abstractions | 10.0.14 |
| Infrastructure | Microsoft.Extensions.Configuration.UserSecrets | 10.0.14 |
| Infrastructure | Microsoft.Extensions.Options.ConfigurationExtensions | 10.0.14 |

Domain has no package references. The API project has no direct package references.

## Configuration

This service is started from the shared Compose stack in `InnoInfrastructure`. Compose creates `appointments-db` and passes these environment variables to `appointments-api`:

| Variable | Value |
| --- | --- |
| `AppointmentsDb__Host` | `appointments-db` |
| `AppointmentsDb__Port` | `5432` |
| `AppointmentsDb__Database` | `APPOINTMENTS_DB` from `.env` |
| `AppointmentsDb__Username` | `APPOINTMENTS_DB_USER` from `.env` |
| `AppointmentsDb__Password` | `APPOINTMENTS_DB_PASSWORD` from `.env` |

ASP.NET Core maps `AppointmentsDb__Host` to `AppointmentsDb:Host`. The same `.env` values set `POSTGRES_DB`, `POSTGRES_USER`, and `POSTGRES_PASSWORD` on the database container. Inside the Docker network the API uses host `appointments-db` and port `5432`. The published host port is `5436`.

`001_init.sql` is mounted into `docker-entrypoint-initdb.d` and runs when the `appointments_db_data` volume is empty.

From `InnoInfrastructure`:

```powershell
docker compose up -d --build appointments-db appointments-api
```

## Setup and commands

From this directory (`AppointmentsApi`):

```powershell
dotnet restore AppointmentsApi.slnx
dotnet build AppointmentsApi.slnx
```

`dotnet run` does not receive the Compose environment variables. Start the API through Compose.
