using JasperFx.Events;
using Marten.Events.Aggregation;
using Marten.Metadata;

namespace MartenITrackedTest;

public class Projection : SingleStreamProjection<ProjectionData, Guid>
{
    public static ProjectionData Create(IEvent<Created> _)
    {
        return new ProjectionData();
    }

    public override ProjectionData ApplyMetadata(ProjectionData snapshot, IEvent lastEvent)
    {
        snapshot.CorrelationId = lastEvent.CorrelationId;
        snapshot.CausationId = lastEvent.CausationId;
        snapshot.LastModifiedBy = lastEvent.UserName;
        return snapshot;
    }
}

public record ProjectionData : ITracked
{
    public Guid Id { get; init; }

    public string CorrelationId { get; set; }

    public string CausationId { get; set; }

    public string LastModifiedBy { get; set; }
}

public record Created;