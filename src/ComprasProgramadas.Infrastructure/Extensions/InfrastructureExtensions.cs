using ComprasProgramadas.Application.Motor.Services;
using ComprasProgramadas.Application.Rebalanceamento.Services;
using ComprasProgramadas.Application.Shared;
using ComprasProgramadas.Domain.Cestas;
using ComprasProgramadas.Domain.Clientes;
using ComprasProgramadas.Domain.Cotacoes;
using ComprasProgramadas.Domain.Custodias;
using ComprasProgramadas.Domain.Fiscal;
using ComprasProgramadas.Domain.Ordens;
using ComprasProgramadas.Infrastructure.BackgroundJobs;
using ComprasProgramadas.Infrastructure.Cotacoes;
using ComprasProgramadas.Infrastructure.Messaging;
using ComprasProgramadas.Infrastructure.Persistence;
using ComprasProgramadas.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Quartz;

namespace ComprasProgramadas.Infrastructure.Extensions;

public static class InfrastructureExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<ComprasDbContext>(options =>
            options.UseMySql(
                configuration.GetConnectionString("MySQL"),
                ServerVersion.AutoDetect(configuration.GetConnectionString("MySQL")),
                mysql => mysql.MigrationsAssembly(typeof(ComprasDbContext).Assembly.FullName)));

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<IClienteRepository, ClienteRepository>();
        services.AddScoped<ICestaRepository, CestaRepository>();
        services.AddScoped<ICustodiaRepository, CustodiaRepository>();
        services.AddScoped<IOrdemRepository, OrdemRepository>();
        services.AddScoped<ICotacaoRepository, CotacaoRepository>();
        services.AddScoped<IEventoIRRepository, EventoIRRepository>();

        services.AddScoped<IMotorCompraService, MotorCompraService>();
        services.AddScoped<IRebalanceamentoService, RebalanceamentoService>();

        services.AddScoped<ICotahistService>(sp =>
            new CotahistParser(
                sp.GetRequiredService<ICotacaoRepository>(),
                sp.GetRequiredService<IUnitOfWork>(),
                sp.GetRequiredService<Microsoft.Extensions.Logging.ILogger<CotahistParser>>(),
                configuration["Cotacoes:Pasta"] ?? "cotacoes"));

        services.AddSingleton<IEventPublisher>(sp =>
            new KafkaEventPublisher(
                configuration["Kafka:BootstrapServers"] ?? "localhost:9092",
                sp.GetRequiredService<Microsoft.Extensions.Logging.ILogger<KafkaEventPublisher>>()));

        services.AddQuartz(q =>
        {
            var jobKey = new JobKey("MotorCompraJob");
            q.AddJob<MotorCompraJob>(opts => opts.WithIdentity(jobKey));

            q.AddTrigger(opts => opts
                .ForJob(jobKey)
                .WithIdentity("MotorCompra-trigger")
                .WithCronSchedule("0 0 10 * * ?"));
        });

        services.AddQuartzHostedService(q => q.WaitForJobsToComplete = true);

        return services;
    }
}
