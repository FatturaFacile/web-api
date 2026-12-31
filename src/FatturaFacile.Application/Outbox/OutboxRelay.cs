// <copyright file="OutboxRelay.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Outbox;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Application.Outbox;

/// <summary>
/// Delivers the due outbox messages, at least once. Each message is claimed right before its delivery, so a crash leaves
/// at most one claimed message per relay, which another relay takes over when the lease expires. Only the oldest
/// undelivered event of an aggregate is eligible, which keeps the order per aggregate.
/// </summary>
/// <param name="scopes">The scope factory.</param>
/// <param name="publisher">The publisher.</param>
/// <param name="options">The settings.</param>
/// <param name="state">The heartbeat.</param>
/// <param name="time">The clock.</param>
/// <param name="logger">The logger.</param>
public sealed partial class OutboxRelay(
    IServiceScopeFactory scopes,
    IEventPublisher publisher,
    IOptions<OutboxOptions> options,
    OutboxRelayState state,
    TimeProvider time,
    ILogger<OutboxRelay> logger)
{
    /// <summary>Delivers what is due.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What was done.</returns>
    public async Task<OutboxRelayResult> RunAsync(CancellationToken cancellationToken = default)
    {
        var settings = options.Value;
        var total = new OutboxRelayResult();
        for (var pass = 0; pass < settings.MaxPassesPerRun; pass++)
        {
            var done = new OutboxRelayResult();
            foreach (var candidate in await ListDueAsync(settings, cancellationToken).ConfigureAwait(false))
            {
                done = done.Add(await DispatchAsync(candidate, settings, cancellationToken).ConfigureAwait(false));
            }

            total = total.Add(done);

            // A delivery can make the next event of the same aggregate eligible; without one, nothing new is due.
            if (done.Dispatched == 0)
            {
                break;
            }
        }

        state.RecordRun();
        return total;
    }

    [LoggerMessage(EventId = 3400, Level = LogLevel.Debug, Message = "Event {EventId} of aggregate {AggregateId} delivered for tenant {TenantId} (correlation {CorrelationId})")]
    private static partial void LogDispatched(ILogger logger, Guid eventId, Guid aggregateId, Guid? tenantId, string? correlationId);

    [LoggerMessage(EventId = 3401, Level = LogLevel.Warning, Message = "Delivery {Attempt} of event {EventId} of aggregate {AggregateId} failed for tenant {TenantId} (correlation {CorrelationId})")]
    private static partial void LogFailed(ILogger logger, Exception exception, int attempt, Guid eventId, Guid aggregateId, Guid? tenantId, string? correlationId);

    [LoggerMessage(EventId = 3402, Level = LogLevel.Error, Message = "Event {EventId} of aggregate {AggregateId} dead-lettered for tenant {TenantId} (correlation {CorrelationId})")]
    private static partial void LogDeadLettered(ILogger logger, Guid eventId, Guid aggregateId, Guid? tenantId, string? correlationId);

    [LoggerMessage(EventId = 3403, Level = LogLevel.Warning, Message = "The claim of event {EventId} expired before its outcome was stored; it will be delivered again")]
    private static partial void LogLeaseLost(ILogger logger, Guid eventId);

    private static string Describe(Exception exception) => exception is AggregateException aggregate
        ? string.Join(" | ", aggregate.InnerExceptions.Select(Describe))
        : $"{exception.GetType().Name}: {exception.Message}";

    private async Task<IReadOnlyList<OutboxMessage>> ListDueAsync(OutboxOptions settings, CancellationToken cancellationToken)
    {
        var scope = scopes.CreateAsyncScope();
        await using (scope.ConfigureAwait(false))
        {
            return await scope.ServiceProvider.GetRequiredService<IOutboxStore>()
                .ListDueAsync(time.GetUtcNow().UtcDateTime, settings.BatchSize, settings.DeadLetterBlocksAggregate, cancellationToken)
                .ConfigureAwait(false);
        }
    }

    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "A poison message is recorded and retried; it must not stop the relay.")]
    private async Task<OutboxRelayResult> DispatchAsync(OutboxMessage message, OutboxOptions settings, CancellationToken cancellationToken)
    {
        var scope = scopes.CreateAsyncScope();
        await using (scope.ConfigureAwait(false))
        {
            scope.ServiceProvider.GetRequiredService<ITenantProvider>().SetTenant(message.TenantId);
            var store = scope.ServiceProvider.GetRequiredService<IOutboxStore>();
            var token = Guid.CreateVersion7();
            var now = time.GetUtcNow().UtcDateTime;
            if (!await store.TryClaimAsync(message, token, now + settings.LeaseDuration, now, cancellationToken).ConfigureAwait(false))
            {
                return new OutboxRelayResult();
            }

            try
            {
                await publisher.PublishAsync(EventEnvelope.From(message), cancellationToken).ConfigureAwait(false);
                OutboxStateMachine.MarkDispatched(message, time.GetUtcNow().UtcDateTime);
                LogDispatched(logger, message.Id, message.AggregateId, message.TenantId, message.CorrelationId);
            }
            catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
            {
                OutboxStateMachine.MarkFailed(message, Describe(exception), time.GetUtcNow().UtcDateTime, settings.ToRetryPolicy());
                LogFailed(logger, exception, message.Attempts, message.Id, message.AggregateId, message.TenantId, message.CorrelationId);
                if (message.Status == OutboxMessageStatus.DeadLetter)
                {
                    LogDeadLettered(logger, message.Id, message.AggregateId, message.TenantId, message.CorrelationId);
                }
            }

            // The delivery happened or failed: record it even when the host is stopping.
            if (!await store.TrySaveOutcomeAsync(message, token, CancellationToken.None).ConfigureAwait(false))
            {
                LogLeaseLost(logger, message.Id);
            }

            return message.Status switch
            {
                OutboxMessageStatus.Dispatched => new OutboxRelayResult(Dispatched: 1),
                OutboxMessageStatus.DeadLetter => new OutboxRelayResult(DeadLettered: 1),
                OutboxMessageStatus.Failed or OutboxMessageStatus.Pending => new OutboxRelayResult(Failed: 1),
                _ => new OutboxRelayResult(Failed: 1),
            };
        }
    }
}
