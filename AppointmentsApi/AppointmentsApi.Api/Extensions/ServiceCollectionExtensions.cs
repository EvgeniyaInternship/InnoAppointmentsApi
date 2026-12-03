using AppointmentsApi.Api.Clients;
using AppointmentsApi.Api.Middlewares;
using AppointmentsApi.Api.Options;
using AppointmentsApi.Application;
using AppointmentsApi.Application.Scheduling;
using AppointmentsApi.Infrastructure;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;

namespace AppointmentsApi.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddLayerServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddInfrastructure(configuration);
        services.AddApplication();
        services.AddFacilityApiClient(configuration);

        return services;
    }

    public static IServiceCollection AddFacilityApiClient(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<FacilityApiOptions>()
            .Bind(configuration.GetSection(FacilityApiOptions.SectionName))
            .Validate(options => Uri.TryCreate(options.BaseUrl, UriKind.Absolute, out _), "FacilityApi:BaseUrl must be an absolute URI.")
            .ValidateOnStart();

        services.AddHttpClient<IServiceCatalog, FacilityServiceCatalog>((serviceProvider, client) =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<FacilityApiOptions>>().Value;
            client.BaseAddress = new Uri(options.BaseUrl.TrimEnd('/') + "/");
            client.Timeout = TimeSpan.FromSeconds(30);
        });

        return services;
    }

    public static IServiceCollection AddApiControllers(this IServiceCollection services)
    {
        services.AddControllers();
        services.AddEndpointsApiExplorer();

        return services;
    }

    public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services, IConfiguration configuration)
    {
        var authority = KeycloakAuthority(configuration);
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new() { Title = "Appointments API", Version = "v1" });
            options.AddSecurityDefinition("Keycloak", new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.OpenIdConnect,
                OpenIdConnectUrl = new Uri($"{authority}/.well-known/openid-configuration")
            });
            options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
            {
                [new OpenApiSecuritySchemeReference("Keycloak", document)] = ["openid"]
            });
        });

        return services;
    }

    public static IServiceCollection AddExceptionHandler(this IServiceCollection services)
    {
        services.AddProblemDetails();
        services.AddExceptionHandler<GlobalExceptionHandler>();

        return services;
    }

    private static string KeycloakAuthority(IConfiguration configuration)
    {
        var options = configuration.GetSection(KeycloakOptions.SectionName).Get<KeycloakOptions>() ?? new KeycloakOptions();
        if (string.IsNullOrWhiteSpace(options.BaseUrl) || string.IsNullOrWhiteSpace(options.Realm))
            throw new InvalidOperationException("Keycloak authentication settings are incomplete.");

        return $"{options.BaseUrl.TrimEnd('/')}/realms/{options.Realm}";
    }
}
