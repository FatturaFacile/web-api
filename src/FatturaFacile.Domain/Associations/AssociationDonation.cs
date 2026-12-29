// <copyright file="AssociationDonation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>A donation of money or in kind ("assoc_donations").</summary>
public sealed class AssociationDonation : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets or sets the fund the donation is earmarked for.</summary>
    public Guid? FundProjectId { get; set; }

    /// <summary>Gets or sets the donor certificate that covers the donation.</summary>
    public Guid? CertificateId { get; set; }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the donor identifier.</summary>
    public Guid? DonorId { get; set; }

    /// <summary>Gets or sets the campaign identifier.</summary>
    public Guid? CampaignId { get; set; }

    /// <summary>Gets or sets the kind ("money", "in_kind").</summary>
    public string Kind { get; set; } = "money";

    /// <summary>Gets or sets the amount or value.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the encrypted description of the goods.</summary>
    public string? InKindDescriptionProtected { get; set; }

    /// <summary>Gets or sets the day of receipt.</summary>
    public DateOnly ReceivedOn { get; set; }

    /// <summary>Gets or sets the payment method.</summary>
    public string? PaymentMethod { get; set; }

    /// <summary>Gets or sets the channel the payment came through.</summary>
    public string? PaymentChannel { get; set; }

    /// <summary>Gets or sets a value indicating whether it can appear in the tax certificate of the donor.</summary>
    public bool IsTaxDeductible { get; set; }

    /// <summary>Gets or sets why it cannot.</summary>
    public string? NonDeductibleReason { get; set; }

    /// <summary>Gets or sets the purpose.</summary>
    public string? Purpose { get; set; }

    /// <summary>Gets or sets the revenue account.</summary>
    public Guid? RevenueAccountId { get; set; }

    /// <summary>Gets or sets the cost center.</summary>
    public Guid? CostCenterId { get; set; }

    /// <summary>Gets or sets the journal entry of the posting.</summary>
    public Guid? JournalEntryId { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = "recorded";

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
