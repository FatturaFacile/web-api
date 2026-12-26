// <copyright file="KpiCubeState.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections.Concurrent;

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>The data version of each company's figures; requests close together are folded into one.</summary>
public sealed class KpiCubeState
{
    /// <summary>The window in which a second refresh is folded into the first.</summary>
    public static readonly TimeSpan Debounce = TimeSpan.FromSeconds(5);

    private readonly ConcurrentDictionary<Guid, (long Version, DateTime At)> _states = new();

    /// <summary>Raises the version of a company unless it was just raised.</summary>
    /// <param name="tenantId">The company.</param>
    /// <param name="now">The current instant.</param>
    /// <returns>Whether it was refreshed, and the version.</returns>
    public (bool Refreshed, long Version) Refresh(Guid tenantId, DateTime now)
    {
        var next = _states.AddOrUpdate(
            tenantId,
            static (_, at) => (1L, at),
            static (_, current, at) => at - current.At < Debounce ? current : (current.Version + 1, at),
            now);
        return (next.At == now, next.Version);
    }
}
