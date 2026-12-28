// <copyright file="ConnectorStatus.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Observability;

/// <summary>The current state of an institutional connector (table "observability_connector_statuses"), one row per connector.</summary>
public sealed class ConnectorStatus : IEntity
{
    /// <summary>Gets or sets the identifier.</summary>
    public Guid Id { get; set; } = Guid.CreateVersion7();

    /// <summary>Gets or sets the connector key.</summary>
    public string ConnectorKey { get; set; } = string.Empty;

    /// <summary>Gets or sets the state, one of <see cref="ConnectorStates"/>.</summary>
    public string Status { get; set; } = ConnectorStates.Operational;

    /// <summary>Gets or sets a value indicating whether an administrator declared maintenance.</summary>
    public bool Maintenance { get; set; }

    /// <summary>Gets or sets the announcement of the maintenance.</summary>
    public string? MaintenanceMessage { get; set; }

    /// <summary>Gets or sets the availability of the last 24 hours, percent.</summary>
    public double Uptime24H { get; set; } = 100;

    /// <summary>Gets or sets the availability of the last 7 days, percent.</summary>
    public double Uptime7D { get; set; } = 100;

    /// <summary>Gets or sets the average latency of the successful probes of 24 hours.</summary>
    public int? AvgLatencyMs { get; set; }

    /// <summary>Gets or sets the latency of the last probe.</summary>
    public int? LastLatencyMs { get; set; }

    /// <summary>Gets or sets the instant of the last probe (UTC).</summary>
    public DateTime? LastCheckedAt { get; set; }

    /// <summary>Gets or sets the failure of the last probe.</summary>
    public string? LastError { get; set; }

    /// <summary>Gets or sets the days until the certificate expires.</summary>
    public int? TlsDaysRemaining { get; set; }

    /// <summary>Gets or sets the instant of the last state change (UTC).</summary>
    public DateTime? StatusChangedAt { get; set; }

    /// <inheritdoc/>
    public void EnsureIdentity()
    {
        if (Id == Guid.Empty)
        {
            Id = Guid.CreateVersion7();
        }
    }
}
