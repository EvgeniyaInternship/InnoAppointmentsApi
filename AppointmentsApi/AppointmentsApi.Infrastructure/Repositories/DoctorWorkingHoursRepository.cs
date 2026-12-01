using AppointmentsApi.Domain.Entities;
using AppointmentsApi.Domain.Interfaces;
using AppointmentsApi.Infrastructure.Data;
using Dapper;
using System.Linq.Expressions;

namespace AppointmentsApi.Infrastructure.Repositories;

public sealed class DoctorWorkingHoursRepository(NpgsqlConnectionFactory connectionFactory) : IDoctorWorkingHoursRepository
{
    public async Task<int> CountAsync(Expression<Func<DoctorWorkingHoursEntity, bool>> predicate, CancellationToken cancellationToken = default)
    {
        var (where, parameters) = SqlPredicateBuilder.Build(predicate);
        return await DbSession.ExecuteAsync(
            connectionFactory,
            (connection, transaction, token) => connection.ExecuteScalarAsync<int>(new CommandDefinition(
                $"SELECT COUNT(*) FROM \"DoctorWorkingHours\" WHERE {where}",
                parameters,
                transaction,
                cancellationToken: token)),
            cancellationToken);
    }

    public async Task<DoctorWorkingHoursEntity?> GetAsync(
        Expression<Func<DoctorWorkingHoursEntity, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        var (where, parameters) = SqlPredicateBuilder.Build(predicate);
        return await DbSession.ExecuteAsync(
            connectionFactory,
            (connection, transaction, token) => connection.QueryFirstOrDefaultAsync<DoctorWorkingHoursEntity>(new CommandDefinition(
                $"""
                SELECT "Id", "DoctorId", "DayOfWeek", "StartTime", "EndTime"
                FROM "DoctorWorkingHours"
                WHERE {where}
                LIMIT 1
                """,
                parameters,
                transaction,
                cancellationToken: token)),
            cancellationToken);
    }

    public async Task<IEnumerable<DoctorWorkingHoursEntity>> GetAllAsync(
        Expression<Func<DoctorWorkingHoursEntity, bool>> predicate,
        int pageNumber = 0,
        int pageSize = 0,
        CancellationToken cancellationToken = default)
    {
        var (where, parameters) = SqlPredicateBuilder.Build(predicate);
        var sql = SqlPredicateBuilder.AppendPage(
            $"""
            SELECT "Id", "DoctorId", "DayOfWeek", "StartTime", "EndTime"
            FROM "DoctorWorkingHours"
            WHERE {where}
            """,
            pageNumber,
            pageSize,
            parameters);
        return await DbSession.ExecuteAsync(
            connectionFactory,
            (connection, transaction, token) => connection.QueryAsync<DoctorWorkingHoursEntity>(new CommandDefinition(
                sql,
                parameters,
                transaction,
                cancellationToken: token)),
            cancellationToken);
    }

    public async Task AddAsync(DoctorWorkingHoursEntity entity, CancellationToken cancellationToken = default)
    {
        await DbSession.ExecuteAsync(
            connectionFactory,
            (connection, transaction, token) => connection.ExecuteAsync(new CommandDefinition(
                """
                INSERT INTO "DoctorWorkingHours" ("Id", "DoctorId", "DayOfWeek", "StartTime", "EndTime")
                VALUES (@Id, @DoctorId, @DayOfWeek, @StartTime, @EndTime)
                """,
                entity,
                transaction,
                cancellationToken: token)),
            cancellationToken);
    }

    public async Task AddRangeAsync(IEnumerable<DoctorWorkingHoursEntity> entities, CancellationToken cancellationToken = default)
    {
        if (!entities.Any())
            return;

        await DbSession.ExecuteAsync(
            connectionFactory,
            (connection, transaction, token) => connection.ExecuteAsync(new CommandDefinition(
                """
                INSERT INTO "DoctorWorkingHours" ("Id", "DoctorId", "DayOfWeek", "StartTime", "EndTime")
                VALUES (@Id, @DoctorId, @DayOfWeek, @StartTime, @EndTime)
                """,
                entities,
                transaction,
                cancellationToken: token)),
            cancellationToken);
    }

    public async Task UpdateAsync(DoctorWorkingHoursEntity entity, CancellationToken cancellationToken = default)
    {
        await DbSession.ExecuteAsync(
            connectionFactory,
            (connection, transaction, token) => connection.ExecuteAsync(new CommandDefinition(
                """
                UPDATE "DoctorWorkingHours"
                SET "DoctorId" = @DoctorId,
                    "DayOfWeek" = @DayOfWeek,
                    "StartTime" = @StartTime,
                    "EndTime" = @EndTime
                WHERE "Id" = @Id
                """,
                entity,
                transaction,
                cancellationToken: token)),
            cancellationToken);
    }

    public async Task UpdateRangeAsync(IEnumerable<DoctorWorkingHoursEntity> entities, CancellationToken cancellationToken = default)
    {
        if (!entities.Any())
            return;

        await DbSession.ExecuteAsync(
            connectionFactory,
            (connection, transaction, token) => connection.ExecuteAsync(new CommandDefinition(
                """
                UPDATE "DoctorWorkingHours"
                SET "DoctorId" = @DoctorId,
                    "DayOfWeek" = @DayOfWeek,
                    "StartTime" = @StartTime,
                    "EndTime" = @EndTime
                WHERE "Id" = @Id
                """,
                entities,
                transaction,
                cancellationToken: token)),
            cancellationToken);
    }

    public async Task RemoveAsync(DoctorWorkingHoursEntity entity, CancellationToken cancellationToken = default)
    {
        await DbSession.ExecuteAsync(
            connectionFactory,
            (connection, transaction, token) => connection.ExecuteAsync(new CommandDefinition(
                """
                DELETE FROM "DoctorWorkingHours"
                WHERE "Id" = @Id
                """,
                entity,
                transaction,
                cancellationToken: token)),
            cancellationToken);
    }

    public async Task RemoveRangeAsync(IEnumerable<DoctorWorkingHoursEntity> entities, CancellationToken cancellationToken = default)
    {
        if (!entities.Any())
            return;

        await DbSession.ExecuteAsync(
            connectionFactory,
            (connection, transaction, token) => connection.ExecuteAsync(new CommandDefinition(
                """
                DELETE FROM "DoctorWorkingHours"
                WHERE "Id" = @Id
                """,
                entities,
                transaction,
                cancellationToken: token)),
            cancellationToken);
    }
}
