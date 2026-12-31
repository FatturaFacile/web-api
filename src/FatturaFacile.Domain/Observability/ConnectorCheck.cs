// <copyright file="ConnectorCheck.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Observability;

/// <summary>One probe of an institutional connector (table "observability_connector_checks").</summary>
public sealed class ConnectorCheck : IEntity
{
    /// <summary>Gets or sets the identifier.</summary>
    public Guid Id { get; set; } = Guid.CreateVersion7();

    /// <summary>Gets or sets the connector key.</summary>
    public string ConnectorKey { get; set; } = string.Empty;

    /// <summary>Gets or sets a value indicating whether the answer was the expected one.</summary>
    public bool Ok { get; set; }

    /// <summary>Gets or sets the HTTP status.</summary>
    public int? HttpStatus { get; set; }

    /// <summary>Gets or sets the latency in milliseconds.</summary>
    public int? LatencyMs { get; set; }

    /// <summary>Gets or sets the days until the certificate expires.</summary>
    public int? TlsDaysRemaining { get; set; }

    /// <summary>Gets or sets a value indicating whether the certificate is valid.</summary>
    public bool? TlsValid { get; set; }

    /// <summary>Gets or sets the redacted failure.</summary>
    public string? Error { get; set; }

    /// <summary>Gets or sets the instant of the probe (UTC).</summary>
    public DateTime CheckedAt { get; set; }

    /// <inheritdoc/>
    public void EnsureIdentity()
    {
        if (Id == Guid.Empty)
        {
            Id = Guid.CreateVersion7();
        }
    }
}
