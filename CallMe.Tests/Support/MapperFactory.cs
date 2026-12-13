using AutoMapper;
using CallMe.Application.Mappings;
using Microsoft.Extensions.DependencyInjection;

namespace CallMe.Tests.Support;

/// <summary>
/// AutoMapper real, registrado do mesmo jeito que na aplicação.
/// Assim os testes também cobrem a normalização feita no <see cref="ContactProfile"/>.
/// </summary>
public static class MapperFactory
{
    public static IMapper Create()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        services.AddAutoMapper(typeof(ContactProfile).Assembly);
        return services.BuildServiceProvider().GetRequiredService<IMapper>();
    }
}
