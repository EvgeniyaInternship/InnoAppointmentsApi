using AppointmentsApi.Domain.Entities;
using AppointmentsApi.Domain.Interfaces;
using AppointmentsApi.Infrastructure.Data;
using Dapper;
using System.Linq.Expressions;

namespace AppointmentsApi.Infrastructure.Repositories;

public sealed class AppointmentRepository(NpgsqlConnectionFactory connectionFactory) : IAppointmentRepository
{
    public async Task<int> CountAsync(Expression<Func<AppointmentEntity, bool>> predicate, CancellationToken cancellationToken = default)
    {
        var (where, parameters) = SqlPredicateBuilder.Build(predicate);
        return await DbSession.ExecuteAsync(
            connectionFactory,
            (connection, transaction, token) => connection.ExecuteScalarAsync<int>(new CommandDefinition(
                $"SELECT COUNT(*) FROM \"Appointments\" WHERE {where}",
                parameters,
                transaction,
                cancellationToken: token)),
            cancellationToken);
    }

    public async Task<AppointmentEntity?> GetAsync(
        Expression<Func<AppointmentEntity, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        var (where, parameters) = SqlPredicateBuilder.Build(predicate);
        return await DbSession.ExecuteAsync(
            connectionFactory,
            (connection, transaction, token) => connection.QueryFirstOrDefaultAsync<AppointmentEntity>(new CommandDefinition(
                $"""
                SELECT "Id", "DoctorId", "PatientId", "ServiceId", "StartsAt", "EndsAt", "Status", "CreatedAt", "UpdatedAt"
                FROM "Appointments"
                WHERE {where}
                LIMIT 1
                """,
                parameters,
                transaction,
                cancellationToken: token)),
            cancellationToken);
    }

    public async Task<IEnumerable<AppointmentEntity>> GetAllAsync(
        Expression<Func<AppointmentEntity, bool>> predicate,
        int pageNumber = 0,
        int pageSize = 0,
        CancellationToken cancellationToken = default)
    {
        var (where, parameters) = SqlPredicateBuilder.Build(predicate);
        var sql = SqlPredicateBuilder.AppendPage(
            $"""
            SELECT "Id", "DoctorId", "PatientId", "ServiceId", "StartsAt", "EndsAt", "Status", "CreatedAt", "UpdatedAt"
            FROM "Appointments"
            WHERE {where}
            """,
            pageNumber,
            pageSize,
            parameters);
        return await DbSession.ExecuteAsync(
            connectionFactory,
            (connection, transaction, token) => connection.QueryAsync<AppointmentEntity>(new CommandDefinition(
                sql,
                parameters,
                transaction,
                cancellationToken: token)),
            cancellationToken);
    }

    public async Task AddAsync(AppointmentEntity entity, CancellationToken cancellationToken = default)
    {
        await DbSession.ExecuteAsync(
            connectionFactory,
            (connection, transaction, token) => connection.ExecuteAsync(new CommandDefinition(
                """
                INSERT INTO "Appointments" ("Id", "DoctorId", "PatientId", "ServiceId", "StartsAt", "EndsAt", "Status", "CreatedAt", "UpdatedAt")
                VALUES (@Id, @DoctorId, @PatientId, @ServiceId, @StartsAt, @EndsAt, @Status, @CreatedAt, @UpdatedAt)
                """,
                entity,
                transaction,
                cancellationToken: token)),
            cancellationToken);
    }

    public async Task AddRangeAsync(IEnumerable<AppointmentEntity> entities, CancellationToken cancellationToken = default)
    {
        if (!entities.Any())
            return;

        await DbSession.ExecuteAsync(
            connectionFactory,
            (connection, transaction, token) => connection.ExecuteAsync(new CommandDefinition(
                """
                INSERT INTO "Appointments" ("Id", "DoctorId", "PatientId", "ServiceId", "StartsAt", "EndsAt", "Status", "CreatedAt", "UpdatedAt")
                VALUES (@Id, @DoctorId, @PatientId, @ServiceId, @StartsAt, @EndsAt, @Status, @CreatedAt, @UpdatedAt)
                """,
                entities,
                transaction,
                cancellationToken: token)),
            cancellationToken);
    }

    public async Task UpdateAsync(AppointmentEntity entity, CancellationToken cancellationToken = default)
    {
        await DbSession.ExecuteAsync(
            connectionFactory,
            (connection, transaction, token) => connection.ExecuteAsync(new CommandDefinition(
                """
                UPDATE "Appointments"
                SET "DoctorId" = @DoctorId,
                    "PatientId" = @PatientId,
                    "ServiceId" = @ServiceId,
                    "StartsAt" = @StartsAt,
                    "EndsAt" = @EndsAt,
                    "Status" = @Status,
                    "CreatedAt" = @CreatedAt,
                    "UpdatedAt" = @UpdatedAt
                WHERE "Id" = @Id
                """,
                entity,
                transaction,
                cancellationToken: token)),
            cancellationToken);
    }

    public async Task UpdateRangeAsync(IEnumerable<AppointmentEntity> entities, CancellationToken cancellationToken = default)
    {
        if (!entities.Any())
            return;

        await DbSession.ExecuteAsync(
            connectionFactory,
            (connection, transaction, token) => connection.ExecuteAsync(new CommandDefinition(
                """
                UPDATE "Appointments"
                SET "DoctorId" = @DoctorId,
                    "PatientId" = @PatientId,
                    "ServiceId" = @ServiceId,
                    "StartsAt" = @StartsAt,
                    "EndsAt" = @EndsAt,
                    "Status" = @Status,
                    "CreatedAt" = @CreatedAt,
                    "UpdatedAt" = @UpdatedAt
                WHERE "Id" = @Id
                """,
                entities,
                transaction,
                cancellationToken: token)),
            cancellationToken);
    }

    public async Task RemoveAsync(AppointmentEntity entity, CancellationToken cancellationToken = default)
    {
        await DbSession.ExecuteAsync(
            connectionFactory,
            (connection, transaction, token) => connection.ExecuteAsync(new CommandDefinition(
                """
                DELETE FROM "Appointments"
                WHERE "Id" = @Id
                """,
                entity,
                transaction,
                cancellationToken: token)),
            cancellationToken);
    }

    public async Task RemoveRangeAsync(IEnumerable<AppointmentEntity> entities, CancellationToken cancellationToken = default)
    {
        if (!entities.Any())
            return;

        await DbSession.ExecuteAsync(
            connectionFactory,
            (connection, transaction, token) => connection.ExecuteAsync(new CommandDefinition(
                """
                DELETE FROM "Appointments"
                WHERE "Id" = @Id
                """,
                entities,
                transaction,
                cancellationToken: token)),
            cancellationToken);
    }
}
