// <copyright file="DatabaseGauges.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>The state of the database; the statistics are known on PostgreSQL only.</summary>
/// <param name="Healthy">Whether it answers.</param>
/// <param name="Connections">The connections in use.</param>
/// <param name="MaxConnections">The connection limit.</param>
public sealed record DatabaseGauges(bool Healthy, int? Connections, int? MaxConnections)
{
    /// <summary>Gets the buffer cache hit ratio, from 0 to 1.</summary>
    public double? CacheHitRatio { get; init; }

    /// <summary>Gets the size of the database in bytes.</summary>
    public long? SizeBytes { get; init; }

    /// <summary>Gets the deadlocks since the statistics reset.</summary>
    public long? Deadlocks { get; init; }
}
