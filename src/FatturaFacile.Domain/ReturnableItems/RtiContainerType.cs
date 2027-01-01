// <copyright file="RtiContainerType.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ReturnableItems;

/// <summary>A kind of returnable container.</summary>
public sealed class RtiContainerType : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the category.</summary>
    public string Category { get; set; } = "other";

    /// <summary>Gets or sets the tracking mode.</summary>
    public string TrackingMode { get; set; } = RtiVocabulary.PoolQuantitative;

    /// <summary>Gets or sets the pool provider.</summary>
    public string? PoolProvider { get; set; }

    /// <summary>Gets or sets the tare weight kg.</summary>
    public decimal? TareWeightKg { get; set; }

    /// <summary>Gets or sets the capacity liters.</summary>
    public decimal? CapacityLiters { get; set; }

    /// <summary>Gets or sets the dimensions cm.</summary>
    public string? DimensionsCm { get; set; }

    /// <summary>Gets or sets the replacement value.</summary>
    public decimal ReplacementValue { get; set; }

    /// <summary>Gets or sets the deposit amount.</summary>
    public decimal DepositAmount { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the default free days.</summary>
    public int DefaultFreeDays { get; set; } = 30;

    /// <summary>Gets or sets the default daily demurrage rate.</summary>
    public decimal DefaultDailyDemurrageRate { get; set; }

    /// <summary>Gets or sets the billing cycle.</summary>
    public string BillingCycle { get; set; } = RtiVocabulary.Monthly;

    /// <summary>Gets or sets a value indicating whether the record is requires sanitation on return.</summary>
    public bool RequiresSanitationOnReturn { get; set; }

    /// <summary>Gets or sets the max uses before sanitation.</summary>
    public int MaxUsesBeforeSanitation { get; set; } = 1;

    /// <summary>Gets or sets a value indicating whether the record is requires periodic inspection.</summary>
    public bool RequiresPeriodicInspection { get; set; }

    /// <summary>Gets or sets the inspection interval months.</summary>
    public int? InspectionIntervalMonths { get; set; }

    /// <summary>Gets or sets a value indicating whether the record is active.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
