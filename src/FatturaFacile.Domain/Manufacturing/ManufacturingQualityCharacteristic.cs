// <copyright file="ManufacturingQualityCharacteristic.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>A characteristic measured by an inspection plan.</summary>
public sealed class ManufacturingQualityCharacteristic : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the plan.</summary>
    public Guid QualityPlanId { get; set; }

    /// <summary>Gets or sets the order within the plan.</summary>
    public int Position { get; set; }

    /// <summary>Gets or sets the name.</summary>
    public string CharacteristicName { get; set; } = string.Empty;

    /// <summary>Gets or sets the target.</summary>
    public decimal? TargetValue { get; set; }

    /// <summary>Gets or sets the lower tolerance.</summary>
    public decimal? MinTolerance { get; set; }

    /// <summary>Gets or sets the upper tolerance.</summary>
    public decimal? MaxTolerance { get; set; }

    /// <summary>Gets or sets the unit of measure.</summary>
    public string Uom { get; set; } = "MM";

    /// <summary>Gets or sets the method.</summary>
    public string? InspectionMethod { get; set; }

    /// <summary>Gets or sets a value indicating whether a failure fails the inspection.</summary>
    public bool IsCritical { get; set; }

    /// <summary>Tells whether a measured value is within the tolerances.</summary>
    /// <param name="value">The measured value.</param>
    /// <returns><see langword="true"/> when conforming.</returns>
    public bool IsWithinTolerance(decimal value) => (MinTolerance is not { } low || value >= low) && (MaxTolerance is not { } high || value <= high);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
