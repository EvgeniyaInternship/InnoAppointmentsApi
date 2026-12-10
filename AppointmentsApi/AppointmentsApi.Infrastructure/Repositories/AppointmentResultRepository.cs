using AppointmentsApi.Domain.Entities;
using AppointmentsApi.Domain.Interfaces;
using AppointmentsApi.Infrastructure.Data;
using Dapper;
using System.Linq.Expressions;

namespace AppointmentsApi.Infrastructure.Repositories;

public sealed class AppointmentResultRepository(NpgsqlConnectionFactory connectionFactory) : IAppointmentResultRepository
{
    public async Task<int> CountAsync(Expression<Func<AppointmentResultEntity, bool>> predicate, CancellationToken cancellationToken = default)
    {
        var (where, parameters) = SqlPredicateBuilder.Build(predicate);
        return await DbSession.ExecuteAsync(
            connectionFactory,
            (connection, transaction, token) => connection.ExecuteScalarAsync<int>(new CommandDefinition(
                $"SELECT COUNT(*) FROM \"AppointmentResults\" WHERE {where}",
                parameters,
                transaction,
                cancellationToken: token)),
            cancellationToken);
    }

    public async Task<AppointmentResultEntity?> GetAsync(
        Expression<Func<AppointmentResultEntity, bool>> predicate,
        CancellationToken cancellationToken = default)
    {
        var (where, parameters) = SqlPredicateBuilder.Build(predicate);
        return await DbSession.ExecuteAsync(
            connectionFactory,
            (connection, transaction, token) => connection.QueryFirstOrDefaultAsync<AppointmentResultEntity>(new CommandDefinition(
                $"""
                SELECT "Id", "AppointmentId", "Title", "Description", "Recommendations"
                FROM "AppointmentResults"
                WHERE {where}
                LIMIT 1
                """,
                parameters,
                transaction,
                cancellationToken: token)),
            cancellationToken);
    }

    public async Task<IEnumerable<AppointmentResultEntity>> GetAllAsync(
        Expression<Func<AppointmentResultEntity, bool>> predicate,
        int pageNumber = 0,
        int pageSize = 0,
        CancellationToken cancellationToken = default)
    {
        var (where, parameters) = SqlPredicateBuilder.Build(predicate);
        var sql = SqlPredicateBuilder.AppendPage(
            $"""
            SELECT "Id", "AppointmentId", "Title", "Description", "Recommendations"
            FROM "AppointmentResults"
            WHERE {where}
            """,
            pageNumber,
            pageSize,
            parameters);
        return await DbSession.ExecuteAsync(
            connectionFactory,
            (connection, transaction, token) => connection.QueryAsync<AppointmentResultEntity>(new CommandDefinition(
                sql,
                parameters,
                transaction,
                cancellationToken: token)),
            cancellationToken);
    }

    public async Task AddAsync(AppointmentResultEntity entity, CancellationToken cancellationToken = default)
    {
        await DbSession.ExecuteAsync(
            connectionFactory,
            (connection, transaction, token) => connection.ExecuteAsync(new CommandDefinition(
                """
                INSERT INTO "AppointmentResults" ("Id", "AppointmentId", "Title", "Description", "Recommendations")
                VALUES (@Id, @AppointmentId, @Title, @Description, @Recommendations)
                """,
                entity,
                transaction,
                cancellationToken: token)),
            cancellationToken);
    }

    public async Task AddRangeAsync(IEnumerable<AppointmentResultEntity> entities, CancellationToken cancellationToken = default)
    {
        if (!entities.Any())
            return;

        await DbSession.ExecuteAsync(
            connectionFactory,
            (connection, transaction, token) => connection.ExecuteAsync(new CommandDefinition(
                """
                INSERT INTO "AppointmentResults" ("Id", "AppointmentId", "Title", "Description", "Recommendations")
                VALUES (@Id, @AppointmentId, @Title, @Description, @Recommendations)
                """,
                entities,
                transaction,
                cancellationToken: token)),
            cancellationToken);
    }

    public async Task UpdateAsync(AppointmentResultEntity entity, CancellationToken cancellationToken = default)
    {
        await DbSession.ExecuteAsync(
            connectionFactory,
            (connection, transaction, token) => connection.ExecuteAsync(new CommandDefinition(
                """
                UPDATE "AppointmentResults"
                SET "AppointmentId" = @AppointmentId,
                    "Title" = @Title,
                    "Description" = @Description,
                    "Recommendations" = @Recommendations
                WHERE "Id" = @Id
                """,
                entity,
                transaction,
                cancellationToken: token)),
            cancellationToken);
    }

    public async Task UpdateRangeAsync(IEnumerable<AppointmentResultEntity> entities, CancellationToken cancellationToken = default)
    {
        if (!entities.Any())
            return;

        await DbSession.ExecuteAsync(
            connectionFactory,
            (connection, transaction, token) => connection.ExecuteAsync(new CommandDefinition(
                """
                UPDATE "AppointmentResults"
                SET "AppointmentId" = @AppointmentId,
                    "Title" = @Title,
                    "Description" = @Description,
                    "Recommendations" = @Recommendations
                WHERE "Id" = @Id
                """,
                entities,
                transaction,
                cancellationToken: token)),
            cancellationToken);
    }

    public async Task<IReadOnlyCollection<Guid>> ListAppointmentIdsAsync(
        IReadOnlyCollection<Guid> appointmentIds,
        CancellationToken cancellationToken = default)
    {
        if (appointmentIds.Count == 0)
            return [];

        var rows = await DbSession.ExecuteAsync(
            connectionFactory,
            (connection, transaction, token) => connection.QueryAsync<Guid>(new CommandDefinition(
                """
                SELECT "AppointmentId"
                FROM "AppointmentResults"
                WHERE "AppointmentId" = ANY(@appointmentIds)
                """,
                new { appointmentIds = appointmentIds.ToArray() },
                transaction,
                cancellationToken: token)),
            cancellationToken);
        return rows.ToArray();
    }

    public async Task RemoveAsync(AppointmentResultEntity entity, CancellationToken cancellationToken = default)
    {
        await DbSession.ExecuteAsync(
            connectionFactory,
            (connection, transaction, token) => connection.ExecuteAsync(new CommandDefinition(
                """
                DELETE FROM "AppointmentResults"
                WHERE "Id" = @Id
                """,
                entity,
                transaction,
                cancellationToken: token)),
            cancellationToken);
    }

    public async Task RemoveRangeAsync(IEnumerable<AppointmentResultEntity> entities, CancellationToken cancellationToken = default)
    {
        if (!entities.Any())
            return;

        await DbSession.ExecuteAsync(
            connectionFactory,
            (connection, transaction, token) => connection.ExecuteAsync(new CommandDefinition(
                """
                DELETE FROM "AppointmentResults"
                WHERE "Id" = @Id
                """,
                entities,
                transaction,
                cancellationToken: token)),
            cancellationToken);
    }
}
