using AutoMapper;
using GerenciamentoDePedidos.Application.Mappings;
using GerenciamentoDePedidos.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace GerenciamentoDePedidos.Tests.Base;

public abstract class BaseTeste : IDisposable
{
    protected readonly PedidoDbContext Context;
    protected readonly IMapper Mapper;

    protected BaseTeste()
    {
        var services = new ServiceCollection();

        services.AddLogging();
        services.AddAutoMapper(cfg => cfg.AddProfile<PedidoProfile>());
        services.AddDbContext<PedidoDbContext>(opt =>
            opt.UseInMemoryDatabase(Guid.NewGuid().ToString()));

        var provider = services.BuildServiceProvider();

        Context = provider.GetRequiredService<PedidoDbContext>();
        Mapper = provider.GetRequiredService<IMapper>();
    }

    protected static ILogger<T> CriarLogger<T>()
    {
        var services = new ServiceCollection();
        services.AddLogging();
        return services.BuildServiceProvider().GetRequiredService<ILogger<T>>();
    }

    public void Dispose() => Context.Dispose();
}
