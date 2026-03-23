using Wevent.DataAccess.Context;
using Wevent.DataAccess.Repositories;
using Wevent.Domain.Interfaces;
using Wevent.Domain.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DataAccess;

public static class DataBaseExtension
{
    public static IServiceCollection AddDataBase(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<WeventDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DataBaseConnect")));
        services.AddRepositories();
        services.AddScoped<IUnitOfWork, EfUnitOfWork>();
        return services;
    }
}
