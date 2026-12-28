// <copyright file="GoodwillSchedule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.GroupConsolidation;

/// <summary>A fiscal year of the first consolidation difference of an entity.</summary>
public sealed class GoodwillSchedule : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the perimeter.</summary>
    public Guid PerimeterId { get; set; }

    /// <summary>Gets or sets the entity.</summary>
    public Guid NodeId { get; set; }

    /// <summary>Gets or sets the fiscal year.</summary>
    public int FiscalYear { get; set; }

    /// <summary>Gets or sets goodwill, badwill, none or pending.</summary>
    public string Kind { get; set; } = string.Empty;

    /// <summary>Gets or sets the initial difference.</summary>
    public decimal InitialDifference { get; set; }

    /// <summary>Gets or sets the fair value step-up.</summary>
    public decimal FairValueStepup { get; set; }

    /// <summary>Gets or sets the opening value.</summary>
    public decimal Opening { get; set; }

    /// <summary>Gets or sets the amortization of the year.</summary>
    public decimal Amortization { get; set; }

    /// <summary>Gets or sets the write-down of the year.</summary>
    public decimal Impairment { get; set; }

    /// <summary>Gets or sets the accumulated reduction.</summary>
    public decimal AccumulatedAmortization { get; set; }

    /// <summary>Gets or sets the net book value.</summary>
    public decimal NetBookValue { get; set; }

    /// <summary>Gets or sets the reason of the write-down.</summary>
    public string? ImpairmentReason { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
