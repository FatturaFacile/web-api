// <copyright file="QualitySpcSample.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Quality;

/// <summary>A rational subgroup of measurements of one characteristic.</summary>
public sealed class QualitySpcSample : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the characteristic.</summary>
    public Guid CharacteristicId { get; set; }

    /// <summary>Gets or sets when the subgroup was measured (UTC).</summary>
    public DateTime SampledAt { get; set; }

    /// <summary>Gets or sets the lot.</summary>
    public string? Lot { get; set; }

    /// <summary>Gets or sets the measurements as a JSON array.</summary>
    public string Measurements { get; set; } = "[]";

    /// <summary>Gets or sets the mean of the subgroup.</summary>
    public decimal Mean { get; set; }

    /// <summary>Gets or sets the range of the subgroup.</summary>
    public decimal Range { get; set; }

    /// <summary>Gets or sets the instrument used.</summary>
    public Guid? InstrumentId { get; set; }

    /// <summary>Gets or sets who recorded the subgroup.</summary>
    public Guid? RecordedBy { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
