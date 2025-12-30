using JasperFx.Events.Daemon;
using JasperFx.Events.Projections;
using Marten;
using MartenITrackedTest;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var host = Host.CreateDefaultBuilder().ConfigureServices(ConfigureServices);

void ConfigureServices(HostBuilderContext context, IServiceCollection services)
{
    services.AddMarten(opt =>
    {
        opt.DatabaseSchemaName = "MartenITrackedTest";
        opt.Connection("Host=localhost;Port=5432;User ID=postgres;Password=postgres");

        opt.Events.MetadataConfig.CorrelationIdEnabled = true;
        opt.Events.MetadataConfig.CausationIdEnabled = true;
        opt.Events.MetadataConfig.UserNameEnabled = true;
        opt.Events.MetadataConfig.HeadersEnabled = true;

        opt.Projections.Add<Projection>(ProjectionLifecycle.Async);

        opt.Schema.For<ProjectionData>().Metadata(m =>
            {
                m.CorrelationId.MapTo(x => x.CorrelationId);
                m.CausationId.MapTo(x => x.CausationId);
                m.LastModifiedBy.MapTo(x => x.LastModifiedBy);
            });

        opt.DisableNpgsqlLogging = true;
    })
        .UseLightweightSessions()
        .AddAsyncDaemon(DaemonMode.Solo);

    services.AddHostedService<RunnerService>();
}

var app = host.Build();

await app.RunAsync();

public class RunnerService(IDocumentSession session) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        session.CorrelationId = Guid.NewGuid().ToString();
        session.CausationId = Guid.NewGuid().ToString();
        session.LastModifiedBy = "User Name";
        session.Events.StartStream<Projection>(Guid.NewGuid(), new Created());

        await session.SaveChangesAsync(stoppingToken);
    }
}