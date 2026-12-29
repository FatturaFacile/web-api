// <copyright file="AssociationFeeCampaignItem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>The fee of one member in a campaign, with the discount applied and the assignment that carries its instalments.</summary>
public sealed class AssociationFeeCampaignItem : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Not charged yet.</summary>
    public const string PendingStatus = "pending";

    /// <summary>Charged.</summary>
    public const string InvoicedStatus = "invoiced";

    /// <summary>Every instalment is paid.</summary>
    public const string PaidStatus = "paid";

    /// <summary>Nothing to pay.</summary>
    public const string WaivedStatus = "waived";

    /// <summary>The charge failed and can be retried.</summary>
    public const string FailedStatus = "failed";

    /// <summary>Gets the company that owns the row.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the campaign.</summary>
    public Guid CampaignId { get; set; }

    /// <summary>Gets or sets the member.</summary>
    public Guid MemberId { get; set; }

    /// <summary>Gets or sets the fee assignment created by the run.</summary>
    public Guid? FeeAssignmentId { get; set; }

    /// <summary>Gets or sets the amount before the discount.</summary>
    public decimal BaseAmount { get; set; }

    /// <summary>Gets or sets the family discount.</summary>
    public decimal DiscountAmount { get; set; }

    /// <summary>Gets or sets the amount charged.</summary>
    public decimal FinalAmount { get; set; }

    /// <summary>Gets or sets the payment channel.</summary>
    public string PaymentChannel { get; set; } = "manual";

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = PendingStatus;

    /// <summary>Gets or sets the seed of the QR reference of the Swiss notices.</summary>
    public string? PaymentReference { get; set; }

    /// <summary>Gets or sets why the fee is waived ("honorary" or "no_fee").</summary>
    public string? WaiveReason { get; set; }

    /// <summary>Gets or sets why the charge failed.</summary>
    public string? FailureReason { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
