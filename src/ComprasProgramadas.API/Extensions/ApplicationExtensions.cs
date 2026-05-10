using ComprasProgramadas.Application.Cestas.Commands.CadastrarCesta;
using FluentValidation;
using MediatR;

namespace ComprasProgramadas.API.Extensions;

public static class ApplicationExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(typeof(CadastrarCestaCommand).Assembly));

        services.AddValidatorsFromAssembly(typeof(CadastrarCestaValidator).Assembly);

        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        return services;
    }
}
