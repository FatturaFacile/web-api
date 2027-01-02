// <copyright file="CrmQuoteConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Crm;

/// <summary>A priced quantity of an opportunity, with its discounts and the approval they require.</summary>
public sealed class CrmQuoteConfiguration : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the opportunity.</summary>
    public Guid? OpportunityId { get; set; }

    /// <summary>Gets or sets the saved product configuration.</summary>
    public Guid? ProductConfigurationId { get; set; }

    /// <summary>Gets or sets the partner.</summary>
    public Guid? PartnerId { get; set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the quantity.</summary>
    public decimal Quantity { get; set; } = 1m;

    /// <summary>Gets or sets the unit price.</summary>
    public decimal UnitPrice { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the discount of the pricing rule.</summary>
    public decimal RuleDiscountPercent { get; set; }

    /// <summary>Gets or sets the discount added by the sales person.</summary>
    public decimal ExtraDiscountPercent { get; set; }

    /// <summary>Gets or sets the total discount.</summary>
    public decimal DiscountPercent { get; set; }

    /// <summary>Gets or sets the net total.</summary>
    public decimal NetTotal { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = CrmQuoteStatuses.Draft;

    /// <summary>Gets or sets the role that must approve the discount.</summary>
    public string? RequiredApproverRole { get; set; }

    /// <summary>Gets or sets the user who decided.</summary>
    public Guid? DecidedByUserId { get; set; }

    /// <summary>Gets or sets when the decision was taken.</summary>
    public DateTime? DecidedAt { get; set; }

    /// <summary>Gets or sets the reason of a rejection.</summary>
    public string? DecisionReason { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
