// <copyright file="AssociationCampaignExpense.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>A cost of a campaign, posted to the general ledger ("assoc_campaign_expenses").</summary>
public sealed class AssociationCampaignExpense : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the campaign identifier.</summary>
    public Guid CampaignId { get; set; }

    /// <summary>Gets or sets the day of the cost.</summary>
    public DateOnly IncurredOn { get; set; }

    /// <summary>Gets or sets the description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the amount.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the expense account.</summary>
    public Guid? ExpenseAccountId { get; set; }

    /// <summary>Gets or sets the payment method ("cash", "bank").</summary>
    public string? PaymentMethod { get; set; }

    /// <summary>Gets or sets the journal entry of the posting.</summary>
    public Guid? JournalEntryId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
