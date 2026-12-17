// <copyright file="MrpShutdownPeriod.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.MrpPlanning;

/// <summary>A closure of a supplier, of a country of suppliers or of every supplier.</summary>
public sealed class MrpShutdownPeriod : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the supplier.</summary>
    public Guid? SupplierId { get; set; }

    /// <summary>Gets or sets the ISO country.</summary>
    public string? Country { get; set; }

    /// <summary>Gets or sets the first closed day.</summary>
    public DateOnly StartsOn { get; set; }

    /// <summary>Gets or sets the last closed day.</summary>
    public DateOnly EndsOn { get; set; }

    /// <summary>Gets or sets the label.</summary>
    public string Label { get; set; } = string.Empty;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
