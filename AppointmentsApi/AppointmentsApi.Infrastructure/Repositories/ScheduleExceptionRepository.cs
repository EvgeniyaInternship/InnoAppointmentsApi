using AppointmentsApi.Domain.Entities;
using AppointmentsApi.Domain.Interfaces;
using AppointmentsApi.Infrastructure.Data;
using Dapper;
using System.Linq.Expressions;

namespace AppointmentsApi.Infrastructure.Repositories;

public sealed class ScheduleExceptionRepository(NpgsqlConnectionFactory connectionFactory) : IScheduleExceptionRepository
{
    public async Task<int> CountAsync(Expression<Func<ScheduleExceptionEntity, bool>> predicate, CancellationToken cancellationToken = default)
    {
        var (where, parameters) = SqlPredicateBuilder.Build(predicate);
        return await DbSession.ExecuteAsync(
            connectionFactory,
            (connection, transaction, token) => connection.ExecuteScalarAsync<int>(new CommandDefinition(
                $"SELECT COUNT(*) FROM \"ScheduleExceptions\" WHERE {where}",
                parameters,
                transaction,
                cancellationToken: token)),
            cancellationToken);
    }

    public async Task<ScheduleExceptionEntity?> GetAsync(
        Expression<Func<ScheduleExceptionEntity, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        var (where, parameters) = SqlPredicateBuilder.Build(predicate);
        return await DbSession.ExecuteAsync(
            connectionFactory,
            (connection, transaction, token) => connection.QueryFirstOrDefaultAsync<ScheduleExceptionEntity>(new CommandDefinition(
                $"""
                SELECT "Id", "DoctorId", "Date", "Type", "StartTime", "EndTime"
                FROM "ScheduleExceptions"
                WHERE {where}
                LIMIT 1
                """,
                parameters,
                transaction,
                cancellationToken: token)),
            cancellationToken);
    }

    public async Task<IEnumerable<ScheduleExceptionEntity>> GetAllAsync(
        Expression<Func<ScheduleExceptionEntity, bool>> predicate,
        int pageNumber = 0,
        int pageSize = 0,
        CancellationToken cancellationToken = default)
    {
        var (where, parameters) = SqlPredicateBuilder.Build(predicate);
        var sql = SqlPredicateBuilder.AppendPage(
            $"""
            SELECT "Id", "DoctorId", "Date", "Type", "StartTime", "EndTime"
            FROM "ScheduleExceptions"
            WHERE {where}
            """,
            pageNumber,
            pageSize,
            parameters);
        return await DbSession.ExecuteAsync(
            connectionFactory,
            (connection, transaction, token) => connection.QueryAsync<ScheduleExceptionEntity>(new CommandDefinition(
                sql,
                parameters,
                transaction,
                cancellationToken: token)),
            cancellationToken);
    }

    public async Task AddAsync(ScheduleExceptionEntity entity, CancellationToken cancellationToken = default)
    {
        await DbSession.ExecuteAsync(
            connectionFactory,
            (connection, transaction, token) => connection.ExecuteAsync(new CommandDefinition(
                """
                INSERT INTO "ScheduleExceptions" ("Id", "DoctorId", "Date", "Type", "StartTime", "EndTime")
                VALUES (@Id, @DoctorId, @Date, @Type, @StartTime, @EndTime)
                """,
                entity,
                transaction,
                cancellationToken: token)),
            cancellationToken);
    }

    public async Task AddRangeAsync(IEnumerable<ScheduleExceptionEntity> entities, CancellationToken cancellationToken = default)
    {
        if (!entities.Any())
            return;

        await DbSession.ExecuteAsync(
            connectionFactory,
            (connection, transaction, token) => connection.ExecuteAsync(new CommandDefinition(
                """
                INSERT INTO "ScheduleExceptions" ("Id", "DoctorId", "Date", "Type", "StartTime", "EndTime")
                VALUES (@Id, @DoctorId, @Date, @Type, @StartTime, @EndTime)
                """,
                entities,
                transaction,
                cancellationToken: token)),
            cancellationToken);
    }

    public async Task UpdateAsync(ScheduleExceptionEntity entity, CancellationToken cancellationToken = default)
    {
        await DbSession.ExecuteAsync(
            connectionFactory,
            (connection, transaction, token) => connection.ExecuteAsync(new CommandDefinition(
                """
                UPDATE "ScheduleExceptions"
                SET "DoctorId" = @DoctorId,
                    "Date" = @Date,
                    "Type" = @Type,
                    "StartTime" = @StartTime,
                    "EndTime" = @EndTime
                WHERE "Id" = @Id
                """,
                entity,
                transaction,
                cancellationToken: token)),
            cancellationToken);
    }

    public async Task UpdateRangeAsync(IEnumerable<ScheduleExceptionEntity> entities, CancellationToken cancellationToken = default)
    {
        if (!entities.Any())
            return;

        await DbSession.ExecuteAsync(
            connectionFactory,
            (connection, transaction, token) => connection.ExecuteAsync(new CommandDefinition(
                """
                UPDATE "ScheduleExceptions"
                SET "DoctorId" = @DoctorId,
                    "Date" = @Date,
                    "Type" = @Type,
                    "StartTime" = @StartTime,
                    "EndTime" = @EndTime
                WHERE "Id" = @Id
                """,
                entities,
                transaction,
                cancellationToken: token)),
            cancellationToken);
    }

    public async Task RemoveAsync(ScheduleExceptionEntity entity, CancellationToken cancellationToken = default)
    {
        await DbSession.ExecuteAsync(
            connectionFactory,
            (connection, transaction, token) => connection.ExecuteAsync(new CommandDefinition(
                """
                DELETE FROM "ScheduleExceptions"
                WHERE "Id" = @Id
                """,
                entity,
                transaction,
                cancellationToken: token)),
            cancellationToken);
    }

    public async Task RemoveRangeAsync(IEnumerable<ScheduleExceptionEntity> entities, CancellationToken cancellationToken = default)
    {
        if (!entities.Any())
            return;

        await DbSession.ExecuteAsync(
            connectionFactory,
            (connection, transaction, token) => connection.ExecuteAsync(new CommandDefinition(
                """
                DELETE FROM "ScheduleExceptions"
                WHERE "Id" = @Id
                """,
                entities,
                transaction,
                cancellationToken: token)),
            cancellationToken);
    }
}
