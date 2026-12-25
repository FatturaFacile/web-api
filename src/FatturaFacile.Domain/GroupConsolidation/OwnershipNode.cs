// <copyright file="OwnershipNode.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.GroupConsolidation;

/// <summary>An entity of the ownership tree of a perimeter. Without a company tenant it is external and reports by an imported package.</summary>
public sealed class OwnershipNode : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the perimeter.</summary>
    public Guid PerimeterId { get; set; }

    /// <summary>Gets or sets the parent node; <see langword="null"/> for the holding.</summary>
    public Guid? ParentNodeId { get; set; }

    /// <summary>Gets or sets the code, unique in the perimeter.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the company of the platform, for an internal entity.</summary>
    public Guid? CompanyTenantId { get; set; }

    /// <summary>Gets or sets the ISO country code.</summary>
    public string Country { get; set; } = string.Empty;

    /// <summary>Gets or sets the functional currency.</summary>
    public string FunctionalCurrency { get; set; } = string.Empty;

    /// <summary>Gets or sets the percentage held by the parent.</summary>
    public decimal DirectOwnershipPct { get; set; } = 100m;

    /// <summary>Gets or sets the consolidation method.</summary>
    public string ConsolidationMethod { get; set; } = GroupConsolidationVocabulary.MethodFull;

    /// <summary>Gets or sets the date of acquisition.</summary>
    public DateOnly? AcquisitionDate { get; set; }

    /// <summary>Gets or sets the acquisition cost.</summary>
    public decimal AcquisitionCost { get; set; }

    /// <summary>Gets or sets the net equity at acquisition.</summary>
    public decimal NetEquityAtAcquisition { get; set; }

    /// <summary>Gets or sets the fair value step-up of the acquired assets.</summary>
    public decimal FairValueStepup { get; set; }

    /// <summary>Gets or sets the goodwill policy.</summary>
    public string GoodwillPolicy { get; set; } = GroupConsolidationVocabulary.GoodwillAmortize;

    /// <summary>Gets or sets the amortization years, when the goodwill is amortized.</summary>
    public int? GoodwillAmortizationYears { get; set; }

    /// <summary>Gets or sets the tax rate used for deferred taxes.</summary>
    public decimal TaxRatePct { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
