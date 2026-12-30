// <copyright file="OutboxRelayState.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Outbox;

/// <summary>The heartbeat of the relay of this host, read by its health check.</summary>
/// <param name="time">The clock.</param>
public sealed class OutboxRelayState(TimeProvider time)
{
    private long _lastRunTicks;

    /// <summary>Gets when this host started (UTC).</summary>
    public DateTimeOffset StartedAt { get; } = time.GetUtcNow();

    /// <summary>Gets when the last run completed (UTC), or <see langword="null"/> before the first one.</summary>
    public DateTimeOffset? LastRunAt => Interlocked.Read(ref _lastRunTicks) is var ticks and > 0 ? new DateTimeOffset(ticks, TimeSpan.Zero) : null;

    /// <summary>Records a completed run.</summary>
    public void RecordRun() => Interlocked.Exchange(ref _lastRunTicks, time.GetUtcNow().UtcTicks);
}
