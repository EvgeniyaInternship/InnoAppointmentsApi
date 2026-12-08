# Appointments API

ASP.NET Core service for a doctor's working hours, schedule exceptions, and appointments. It stores them in one PostgreSQL database.

Persistence uses Dapper. Each use case is a MediatR command or query. Controllers send those requests through `ISender`.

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

`Program.cs` calls `AddLayerServices`, which registers infrastructure and the application. There is one database. Commands and queries use the same repositories.

A caller sends one request object through `IMediator.Send`. MediatR finds the single handler for that type. Two pipeline behaviors run around the handler:

1. `ValidationBehavior` runs the FluentValidation validator for that request. A failed validator throws `ValidationException` and the handler does not run.
2. `TransactionBehavior` opens `IDbTransactionScope` for a command, then commits after the handler returns. A query does not open a transaction. Each repository call outside a transaction opens and closes its own connection. Inside a transaction, repositories reuse that connection. `UpdateAppointment` changes the appointment and writes its result in one transaction.

`ICommand<TResponse>` and `IQuery<TResponse>` both extend MediatR `IRequest<TResponse>`. The transaction behavior checks the command interface. MediatR runs the last registered behavior first, so validation is registered after the transaction behavior.

`AppointmentHandlers.cs` contains `AppointmentCommandHandlers` and `AppointmentQueryHandlers`. `SchedulingHandlers.cs` contains `SchedulingCommandHandlers` and `SchedulingQueryHandlers`. `AppointmentValidators` and `SchedulingValidators` group one public validator per request. `AddApplication` scans the assembly for handlers and validators. Each area keeps `Commands.cs` and `Queries.cs` in `Requests`, and its mappers in `Mappings`. Response records sit next to the feature they describe.

`ScheduleReader` loads hours, exceptions, and occupying appointments for one doctor and date. `TimeSlotCalculator` turns those into slots. A slot starts at a working-window start and steps by the service duration. `Scheduled` and `Completed` appointments occupy time. `Cancelled` and `NoShow` do not. A day off removes the day. A blocked interval is cut out. Extra hours are added. Creating an appointment and moving its start accept a time only when it is one of those slots and does not overlap another occupying appointment for that doctor.

Service duration and the doctor who offers the service come from Facility through `IServiceCatalog`. `FacilityServiceCatalog` calls `GET /Service/{id}` and keeps the service only when it is active. `GetAvailableTimeSlots`, `CreateAppointment`, and a start-time change on `UpdateAppointment` use that duration. The other requests use only this database.

List queries use `PageNumber` starting at 0 and `PageSize` from 1 to 100. They return `PagedResult<T>`.

A missing row throws `NotFoundException`. Changing the time or status of an appointment that is not `Scheduled` throws `ConflictException`.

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
| `Scheduling` | `SchedulingCommandHandlers`, `SchedulingQueryHandlers`, `SchedulingValidators`, `Requests`, `Mappings`, `ScheduleReader`, working hours, exceptions, and timeslots |
| `Appointments` | `AppointmentCommandHandlers`, `AppointmentQueryHandlers`, `AppointmentValidators`, `Requests`, `Mappings`, book, reschedule, cancel, no-show, complete, and reads |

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

| Folder | Contents |
| --- | --- |
| `Authorization` | `Policies` holds the role names. `AppointmentAccess` limits only the Doctor and Patient roles |
| `Controllers` | `Appointment`, `DoctorSchedule`, `ScheduleException`, `TimeSlot` |
| `Extensions` | Keycloak JWT authentication, layer registration, Swagger, exception handler, middleware order |
| `Middlewares` | `GlobalExceptionHandler` writes `ProblemDetails` |
| `Options` | `KeycloakOptions` bound from the `Keycloak` section |

`Program.cs` follows the Facility host: Serilog, JWT authentication, controllers, Swagger, HTTP logging, and the exception handler. A request must be authenticated. Appointment reads, create, and update use `[Authorize]` because every role can call them. `ScheduleEditors` is Admin and Doctor. It protects schedule updates and deletes, schedule-exception writes, and appointment delete. Appointment authorization stays in the API and checks only the `Doctor` and `Patient` roles. Any other role, including `Admin` and `Receptionist`, can read and change every appointment. A `Doctor` is allowed when `sub` equals that appointment's doctor id. A `Patient` is allowed when `sub` equals that appointment's patient id. Updating an appointment requires the doctor match, so a patient who can see the row receives 403. A hidden appointment is reported as not found. Creating an appointment writes `sub` into `doctorId` for a doctor and into `patientId` for a patient. `GetAll` applies the same match as `OwnerDoctorId` or `OwnerPatientId`, which are not HTTP parameters. `HasResult` tells the doctor list whether the result button updates or creates. Handlers do not read the caller. Unexpected handler failures are logged and rethrown as `ServerException`. `NotFoundException`, `ConflictException`, `ForbiddenException`, and `ServerException` live in the domain and are mapped to problem responses by `GlobalExceptionHandler`. Reads of the doctor schedule, exceptions, and timeslots require an authenticated user. The token is read from the `Authorization` header, the `accessToken` cookie, or the `access_token` query. Realm roles `Admin`, `Receptionist`, `Doctor`, and `Patient` are mapped onto the `role` claim.

`ValidationException` returns 400. `ConflictException` returns 400. `ForbiddenException` returns 403. `NotFoundException` returns 404. `ServerException` and any other exception return 500 with a generic detail. Swagger is available in Development at `/swagger`.

The process listens on `http://+:5096` in Docker and on the `http` launch profile at `http://localhost:5096`. The image forwards `127.0.0.1:8080` to the `keycloak` container so `Keycloak:BaseUrl` can stay `http://localhost:8080`. Logs go to the MongoDB `appointments` collection.

## NuGet packages

| Project | Package | Version |
| --- | --- | --- |
| Application | MediatR | 12.5.0 |
| Application | FluentValidation | 12.2.0 |
| Application | FluentValidation.DependencyInjectionExtensions | 12.2.0 |
| Application | SharpGrip.FluentValidation.AutoValidation.Mvc | 2.0.0 |
| Api | FluentValidation | 12.2.0 |
| Api | Microsoft.AspNetCore.Authentication.JwtBearer | 10.0.14 |
| Api | Microsoft.AspNetCore.OpenApi | 10.0.12 |
| Api | Serilog.AspNetCore | 11.0.0 |
| Api | Serilog.Sinks.MongoDB | 8.0.0 |
| Api | Swashbuckle.AspNetCore | 10.2.3 |
| Infrastructure | Dapper | 2.1.89 |
| Infrastructure | Npgsql | 10.0.3 |
| Infrastructure | Microsoft.Extensions.Configuration.Abstractions | 10.0.14 |
| Infrastructure | Microsoft.Extensions.Configuration.UserSecrets | 10.0.14 |
| Infrastructure | Microsoft.Extensions.Options.ConfigurationExtensions | 10.0.14 |

Domain has no package references.

## Configuration

This service is started from the shared Compose stack in `InnoInfrastructure`. Compose creates `appointments-db` and passes these environment variables to `appointments-api`:

| Variable | Value |
| --- | --- |
| `AppointmentsDb__Host` | `appointments-db` |
| `AppointmentsDb__Port` | `5432` |
| `AppointmentsDb__Database` | `APPOINTMENTS_DB` from `.env` |
| `AppointmentsDb__Username` | `APPOINTMENTS_DB_USER` from `.env` |
| `AppointmentsDb__Password` | `APPOINTMENTS_DB_PASSWORD` from `.env` |
| `FacilityApi__BaseUrl` | `http://facility-api:5035` |
| `Keycloak__BaseUrl` | `KEYCLOAK_BASE_URL` from `.env` |
| `Keycloak__Realm` | `KEYCLOAK_REALM` from `.env` |
| `Keycloak__Audience` | `KEYCLOAK_CLIENT_ID` from `.env` |
| `Keycloak__RequireHttpsMetadata` | `false` |
| `Serilog__WriteTo__0__Args__databaseUrl` | MongoDB URL for `logs-db` |

ASP.NET Core maps `AppointmentsDb__Host` to `AppointmentsDb:Host`. The same `.env` values set `POSTGRES_DB`, `POSTGRES_USER`, and `POSTGRES_PASSWORD` on the database container. Inside the Docker network the API uses host `appointments-db` and port `5432`. The published host port is `5436`. `FacilityApi__BaseUrl` is the Facility service used to read an active service and its duration. Inside Compose that address is `http://facility-api:5035`.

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
