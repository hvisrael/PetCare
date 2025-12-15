using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PetCare.Application.Interfaces.Repositories;
using PetCare.Infrastructure.Persistence;
using PetCare.Infrastructure.Repositories;

namespace PetCare.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<ISqlConnectionFactory, SqlConnectionFactory>();

        // Registro genérico para cualquier T
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

        // Si más adelante quieres repos específicos, los registras aquí:
        // services.AddScoped<IPetRepository, PetRepository>();

        return services;
    }
}
