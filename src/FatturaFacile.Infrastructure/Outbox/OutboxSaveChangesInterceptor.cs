// <copyright file="OutboxSaveChangesInterceptor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Outbox;
using FatturaFacile.Domain.Outbox;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Infrastructure.Outbox;

/// <summary>
/// Writes the collected events to the outbox in the same save, and so in the same transaction, as the change that raised
/// them: either both are committed or neither.
/// </summary>
/// <remarks>It acts only on the context of the scope (<see cref="ApplicationDbContext.CollectsDomainEvents"/>).</remarks>
/// <param name="events">The collected events.</param>
/// <param name="correlation">The correlation id of the current request.</param>
/// <param name="time">The clock.</param>
/// <param name="logger">The logger.</param>
public sealed partial class OutboxSaveChangesInterceptor(
    IDomainEventCollector events,
    ICorrelationIdProvider correlation,
    TimeProvider time,
    ILogger<OutboxSaveChangesInterceptor> logger) : SaveChangesInterceptor
{
    /// <inheritdoc/>
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        ArgumentNullException.ThrowIfNull(eventData);
        if (ShouldWrite(eventData.Context) is { } context)
        {
            var positions = new Dictionary<(Guid Tenant, Guid Aggregate), long>();
            foreach (var domainEvent in events.Pending)
            {
                var stream = (domainEvent.TenantId, domainEvent.AggregateId);
                if (!positions.ContainsKey(stream))
                {
                    positions[stream] = Math.Max(Stored(context, stream.TenantId, stream.AggregateId).Max() ?? 0, Tracked(context, stream.TenantId, stream.AggregateId));
                }
            }

            Write(context, positions);
        }

        return base.SavingChanges(eventData, result);
    }

    /// <inheritdoc/>
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(eventData);
        return ShouldWrite(eventData.Context) is { } context
            ? WriteAsync(context, eventData, result, cancellationToken)
            : base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    [LoggerMessage(EventId = 3420, Level = LogLevel.Information, Message = "Event {EventId} ({EventType}) of aggregate {AggregateId} written to the outbox for tenant {TenantId} (correlation {CorrelationId})")]
    private static partial void LogWritten(ILogger logger, Guid eventId, string eventType, Guid aggregateId, Guid tenantId, string? correlationId);

    /// <summary>The position is scoped to the tenant of the event explicitly, so the active tenant cannot hide earlier events.</summary>
    /// <param name="context">The context that saves.</param>
    /// <param name="tenantId">The tenant of the event.</param>
    /// <param name="aggregateId">The aggregate of the event.</param>
    /// <returns>The positions already stored for the aggregate.</returns>
    private static IQueryable<long?> Stored(ApplicationDbContext context, Guid tenantId, Guid aggregateId) =>
        context.Set<OutboxMessage>()
            .IgnoreQueryFilters()
            .Where(m => m.TenantId == tenantId && m.AggregateId == aggregateId)
            .Select(m => (long?)m.Sequence);

    private static long Tracked(ApplicationDbContext context, Guid tenantId, Guid aggregateId) =>
        context.ChangeTracker.Entries<OutboxMessage>()
            .Where(e => e.State == EntityState.Added && e.Entity.TenantId == tenantId && e.Entity.AggregateId == aggregateId)
            .Select(e => e.Entity.Sequence)
            .DefaultIfEmpty()
            .Max();

    private ApplicationDbContext? ShouldWrite(DbContext? context) =>
        context is ApplicationDbContext { CollectsDomainEvents: true } scoped && events.Pending.Count > 0 ? scoped : null;

    private async ValueTask<InterceptionResult<int>> WriteAsync(
        ApplicationDbContext context,
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken)
    {
        var positions = new Dictionary<(Guid Tenant, Guid Aggregate), long>();
        foreach (var domainEvent in events.Pending)
        {
            var stream = (domainEvent.TenantId, domainEvent.AggregateId);
            if (!positions.ContainsKey(stream))
            {
                var stored = await Stored(context, stream.TenantId, stream.AggregateId).MaxAsync(cancellationToken).ConfigureAwait(false);
                positions[stream] = Math.Max(stored ?? 0, Tracked(context, stream.TenantId, stream.AggregateId));
            }
        }

        Write(context, positions);
        return await base.SavingChangesAsync(eventData, result, cancellationToken).ConfigureAwait(false);
    }

    private void Write(ApplicationDbContext context, Dictionary<(Guid Tenant, Guid Aggregate), long> positions)
    {
        var now = time.GetUtcNow().UtcDateTime;
        var correlationId = correlation.CorrelationId;
        if (correlationId?.Length > OutboxMessageConfiguration.CorrelationIdMaxLength)
        {
            correlationId = correlationId[..OutboxMessageConfiguration.CorrelationIdMaxLength];
        }

        var messages = new List<OutboxMessage>(events.Pending.Count);
        foreach (var domainEvent in events.Pending)
        {
            var stream = (domainEvent.TenantId, domainEvent.AggregateId);
            var sequence = Math.Max(positions[stream] + 1, now.Ticks);
            positions[stream] = sequence;
            messages.Add(new OutboxMessage
            {
                Id = domainEvent.EventId,
                TenantId = domainEvent.TenantId,
                AggregateId = domainEvent.AggregateId,
                EventType = domainEvent.EventType,
                EventVersion = domainEvent.Version,
                Payload = EventSerialization.Serialize(domainEvent),
                CorrelationId = correlationId,
                OccurredAt = domainEvent.OccurredAt.UtcDateTime,
                CreatedAt = now,
                NextAttemptAt = now,
                Sequence = sequence,
                Status = OutboxMessageStatus.Pending,
            });
        }

        context.Set<OutboxMessage>().AddRange(messages);

        // Forgotten only once the rows are tracked: a failure above keeps the events pending.
        events.DiscardSince(0);
        foreach (var message in messages)
        {
            LogWritten(logger, message.Id, message.EventType, message.AggregateId, message.TenantId!.Value, correlationId);
        }
    }
}
