// <copyright file="AuditReadinessDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Plm.Compliance;

/// <summary>The readiness for a quality standard.</summary>
public sealed record AuditReadinessDto
{
    /// <summary>Gets the standard.</summary>
    public string Standard { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the revision is ready.</summary>
    public bool Ready { get; init; }

    /// <summary>Gets the checks.</summary>
    public AuditChecksDto Checks { get; init; } = new();
}
