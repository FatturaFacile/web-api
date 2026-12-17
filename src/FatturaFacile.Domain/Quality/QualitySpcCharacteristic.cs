// <copyright file="QualitySpcCharacteristic.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Quality;

/// <summary>A measured characteristic with its specification limits, tracked on an X-bar/R control chart.</summary>
public sealed class QualitySpcCharacteristic : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code, unique in the company.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the unit of measure.</summary>
    public string? Unit { get; set; }

    /// <summary>Gets or sets the lower specification limit.</summary>
    public decimal? LowerSpecLimit { get; set; }

    /// <summary>Gets or sets the upper specification limit.</summary>
    public decimal? UpperSpecLimit { get; set; }

    /// <summary>Gets or sets the target value.</summary>
    public decimal? Target { get; set; }

    /// <summary>Gets or sets the number of measurements of a subgroup (2 to 10).</summary>
    public int SubgroupSize { get; set; }

    /// <summary>Gets or sets the instrument usually used.</summary>
    public Guid? InstrumentId { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = QualityVocabulary.ActiveStatus;

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
