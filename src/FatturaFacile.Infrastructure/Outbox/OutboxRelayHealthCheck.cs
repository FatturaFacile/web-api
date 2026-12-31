// <copyright file="OutboxRelayHealthCheck.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Outbox;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Options;

namespace FatturaFacile.Infrastructure.Outbox;

/// <summary>
/// The health of the outbox relay: unhealthy when its storage cannot be read, degraded when messages are dead-lettered
/// or the relay of this host has stopped running.
/// </summary>
/// <param name="store">The relay storage.</param>
/// <param name="state">The heartbeat of the relay.</param>
/// <param name="options">The settings.</param>
/// <param name="time">The clock.</param>
public sealed class OutboxRelayHealthCheck(IOutboxStore store, OutboxRelayState state, IOptions<OutboxOptions> options, TimeProvider time) : IHealthCheck
{
    /// <summary>The name of the check.</summary>
    public const string Name = "outbox_relay";

    /// <summary>A relay silent for this many polling intervals, and at least for the minimum age, is considered stuck.</summary>
    private const int StaleIntervals = 10;

    private static readonly TimeSpan MinimumStaleAge = TimeSpan.FromMinutes(2);

    /// <inheritdoc/>
    [SuppressMessage("Design", "CA1031:Do not catch general exception types", Justification = "A health check reports failures instead of throwing.")]
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        OutboxBacklog backlog;
        try
        {
            backlog = await store.GetBacklogAsync(cancellationToken).ConfigureAwait(false);
        }
        catch (Exception exception) when (!cancellationToken.IsCancellationRequested)
        {
            return HealthCheckResult.Unhealthy("The outbox cannot be read.", exception);
        }

        var data = new Dictionary<string, object>(StringComparer.Ordinal)
        {
            ["pending"] = backlog.Pending,
            ["failed"] = backlog.Failed,
            ["dead_lettered"] = backlog.DeadLettered,
        };
        var settings = options.Value;
        var staleAfter = TimeSpan.FromTicks(Math.Max(settings.PollingInterval.Ticks * StaleIntervals, MinimumStaleAge.Ticks));
        var stale = settings.RelayEnabled && time.GetUtcNow() - (state.LastRunAt ?? state.StartedAt) > staleAfter;
        return (stale, backlog.DeadLettered) switch
        {
            (true, _) => HealthCheckResult.Degraded("The outbox relay has not completed a run recently.", data: data),
            (false, > 0) => HealthCheckResult.Degraded("The outbox has dead letters.", data: data),
            _ => HealthCheckResult.Healthy("The outbox is delivered.", data),
        };
    }
}
