using Cortex.Mediator.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace MediatR_CQRS_Alternatives.Application;

public static class ConfigurationServices
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddCortexMediator(
            configuration,
            [typeof(ConfigurationServices)],
            options => options.AddDefaultBehaviors()
        );

        return services;
    }
}
