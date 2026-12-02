using AppointmentsApi.Application.Common.Behaviors;
using AppointmentsApi.Application.Scheduling;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using SharpGrip.FluentValidation.AutoValidation.Mvc.Extensions;

namespace AppointmentsApi.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;
        services.AddMediatR(configuration =>
        {
            configuration.RegisterServicesFromAssembly(assembly);
            configuration.Lifetime = ServiceLifetime.Scoped;
            configuration.AddOpenBehavior(typeof(TransactionBehavior<,>));
            configuration.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });
        services.AddValidatorsFromAssembly(assembly);
        services.AddFluentValidationAutoValidation(configuration =>
        {
            configuration.EnableCustomBindingSourceAutomaticValidation = true;
            configuration.EnableNullBindingSourceAutomaticValidation = true;
        });
        services.AddScoped<ScheduleReader>();
        return services;
    }
}
