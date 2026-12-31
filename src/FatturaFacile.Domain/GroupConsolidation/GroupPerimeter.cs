// <copyright file="GroupPerimeter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.GroupConsolidation;

/// <summary>A consolidation perimeter of one fiscal year: the entities of its ownership tree are consolidated into one presentation currency.</summary>
public sealed class GroupPerimeter : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code, unique among the live perimeters of the tenant.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the entity that heads the group.</summary>
    public Guid HoldingTenantId { get; set; }

    /// <summary>Gets or sets the presentation currency.</summary>
    public string PresentationCurrency { get; set; } = "CHF";

    /// <summary>Gets or sets the accounting standard.</summary>
    public string AccountingStandard { get; set; } = string.Empty;

    /// <summary>Gets or sets the fiscal year.</summary>
    public int FiscalYear { get; set; }

    /// <summary>Gets or sets the first day of the period.</summary>
    public DateOnly PeriodStart { get; set; }

    /// <summary>Gets or sets the last day of the period.</summary>
    public DateOnly PeriodEnd { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = GroupConsolidationVocabulary.StatusDraft;

    /// <summary>Gets or sets the accepted exchange difference of a reciprocal pair.</summary>
    public decimal FxTolerance { get; set; } = 1m;

    /// <summary>Gets or sets the accepted in transit difference of a reciprocal pair.</summary>
    public decimal InTransitTolerance { get; set; } = 1m;

    /// <summary>Gets or sets when the consolidation was last executed.</summary>
    public DateTime? ExecutedAt { get; set; }

    /// <summary>Gets or sets when the perimeter was finalized.</summary>
    public DateTime? FinalizedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
