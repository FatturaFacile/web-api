// <copyright file="QmcConditionReading.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.QualityMaintenance;

/// <summary>A value measured against a condition rule.</summary>
public sealed class QmcConditionReading : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the asset.</summary>
    public Guid AssetId { get; set; }

    /// <summary>Gets or sets the rule.</summary>
    public Guid RuleId { get; set; }

    /// <summary>Gets or sets the measured value.</summary>
    public decimal Value { get; set; }

    /// <summary>Gets or sets when the value was measured.</summary>
    public DateTime ReadAt { get; set; }

    /// <summary>Gets or sets the evaluation.</summary>
    public string Status { get; set; } = "normal";

    /// <summary>Gets or sets the work order opened by the reading.</summary>
    public Guid? WorkOrderId { get; set; }

    /// <summary>Gets or sets the origin of the value.</summary>
    public string Source { get; set; } = "manual";

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
