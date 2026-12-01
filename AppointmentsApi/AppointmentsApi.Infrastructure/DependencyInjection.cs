using AppointmentsApi.Domain.Interfaces;
using AppointmentsApi.Infrastructure.Data;
using AppointmentsApi.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AppointmentsApi.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<DatabaseOptions>()
            .Bind(configuration.GetSection(DatabaseOptions.SectionName))
            .Validate(options => !string.IsNullOrWhiteSpace(options.Host), "AppointmentsDb:Host is required.")
            .Validate(options => options.Port is > 0 and <= 65535, "AppointmentsDb:Port is required.")
            .Validate(options => !string.IsNullOrWhiteSpace(options.Database), "AppointmentsDb:Database is required.")
            .Validate(options => !string.IsNullOrWhiteSpace(options.Username), "AppointmentsDb:Username is required.")
            .Validate(options => !string.IsNullOrWhiteSpace(options.Password), "AppointmentsDb:Password is required.")
            .ValidateOnStart();

        services.AddSingleton<NpgsqlConnectionFactory>();
        services.AddScoped<IDbTransactionScope, DatabaseTransactionScope>();
        services.AddScoped<IDoctorWorkingHoursRepository, DoctorWorkingHoursRepository>();
        services.AddScoped<IScheduleExceptionRepository, ScheduleExceptionRepository>();
        services.AddScoped<IAppointmentRepository, AppointmentRepository>();
        services.AddScoped<IAppointmentResultRepository, AppointmentResultRepository>();

        return services;
    }
}
