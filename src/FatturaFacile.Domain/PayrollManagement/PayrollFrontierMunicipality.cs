// <copyright file="PayrollFrontierMunicipality.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PayrollManagement;

/// <summary>An Italian municipality with its position against the 20 km border zone; a row without tenant is the shared list, a company can add its own.</summary>
public sealed class PayrollFrontierMunicipality : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the ISTAT code (six digits).</summary>
    public string IstatCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the province (two letters).</summary>
    public string? Province { get; set; }

    /// <summary>Gets or sets the distance from the border in kilometres.</summary>
    public decimal? DistanceKm { get; set; }

    /// <summary>Gets or sets a value indicating whether the municipality is in the border zone.</summary>
    public bool InBorderZone { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether the row was compared with the official list.</summary>
    public bool Verified { get; set; }

    /// <summary>Gets or sets where the row comes from.</summary>
    public string? Source { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
