// <copyright file="ConnectorStates.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Observability;

/// <summary>The states of an institutional connector.</summary>
public static class ConnectorStates
{
    /// <summary>The connector answers as expected.</summary>
    public const string Operational = "operational";

    /// <summary>The connector answers slowly or irregularly.</summary>
    public const string Degraded = "degraded";

    /// <summary>The connector does not answer.</summary>
    public const string Outage = "outage";

    /// <summary>An administrator declared maintenance.</summary>
    public const string Maintenance = "maintenance";

    /// <summary>The longest state name.</summary>
    public const int MaxLength = 16;

    /// <summary>The worst of some states: outage, then degraded, then maintenance, then operational.</summary>
    /// <param name="states">The states.</param>
    /// <returns>The worst state; operational when there are none.</returns>
    public static string Worst(IEnumerable<string> states)
    {
        ArgumentNullException.ThrowIfNull(states);
        var all = states.ToHashSet(StringComparer.Ordinal);
        string[] bySeverity = [Outage, Degraded, Maintenance];
        return Array.Find(bySeverity, all.Contains) ?? Operational;
    }
}
