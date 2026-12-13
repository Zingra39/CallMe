using CallMe.Application.Contacts.Queries;
using CallMe.Domain.Interfaces;
using CallMe.Infrastructure.Data;
using CallMe.Infrastructure.Queries;
using CallMe.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace CallMe.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connString)
    {
        services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connString));

        services.AddScoped<IContactRepository, ContactRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddSingleton(NpgsqlDataSource.Create(connString));
        services.AddScoped<IContactQueries, ContactQueries>();

        return services;
    }

}
