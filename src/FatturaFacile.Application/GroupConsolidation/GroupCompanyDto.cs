// <copyright file="GroupCompanyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>A company of the platform that can be an entity of a perimeter.</summary>
public sealed record GroupCompanyDto
{
    /// <summary>Gets the company.</summary>
    public Guid TenantId { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the country.</summary>
    public string Country { get; init; } = string.Empty;

    /// <summary>Gets the default currency.</summary>
    public string Currency { get; init; } = string.Empty;
}
