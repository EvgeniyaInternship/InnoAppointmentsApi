using Microsoft.Extensions.Options;
using Npgsql;

namespace AppointmentsApi.Infrastructure.Data;

public sealed class NpgsqlConnectionFactory(IOptions<DatabaseOptions> options)
{
    public NpgsqlConnection CreateConnection()
    {
        var settings = options.Value;
        var connectionString = new NpgsqlConnectionStringBuilder
        {
            Host = settings.Host,
            Port = settings.Port,
            Database = settings.Database,
            Username = settings.Username,
            Password = settings.Password
        }.ConnectionString;
        var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        return connection;
    }
}
