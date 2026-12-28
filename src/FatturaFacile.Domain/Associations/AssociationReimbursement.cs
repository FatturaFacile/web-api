// <copyright file="AssociationReimbursement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>An expense reimbursement of a member or volunteer.</summary>
public sealed class AssociationReimbursement : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the member.</summary>
    public Guid MemberId { get; set; }

    /// <summary>Gets or sets the volunteer.</summary>
    public Guid? VolunteerId { get; set; }

    /// <summary>Gets or sets the kind.</summary>
    public string Kind { get; set; } = "expense";

    /// <summary>Gets or sets the day of the expense.</summary>
    public DateOnly IncurredOn { get; set; }

    /// <summary>Gets or sets the description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the vehicle.</summary>
    public string? Vehicle { get; set; }

    /// <summary>Gets or sets the encrypted plate.</summary>
    public string? PlateProtected { get; set; }

    /// <summary>Gets or sets the distance in kilometres.</summary>
    public decimal? DistanceKm { get; set; }

    /// <summary>Gets or sets the price per kilometre.</summary>
    public decimal? UnitPrice { get; set; }

    /// <summary>Gets or sets the amount.</summary>
    public decimal Amount { get; set; }

    /// <summary>Gets or sets the fund project.</summary>
    public Guid? ProjectId { get; set; }

    /// <summary>Gets or sets the campaign.</summary>
    public Guid? CampaignId { get; set; }

    /// <summary>Gets or sets the cost center.</summary>
    public Guid? CostCenterId { get; set; }

    /// <summary>Gets or sets the expense account.</summary>
    public Guid? ExpenseAccountId { get; set; }

    /// <summary>Gets or sets the status; paid once reimbursed.</summary>
    public string Status { get; set; } = "submitted";

    /// <summary>Gets or sets who decided.</summary>
    public Guid? DecidedBy { get; set; }

    /// <summary>Gets or sets when it was decided.</summary>
    public DateTime? DecidedAt { get; set; }

    /// <summary>Gets or sets why it was rejected.</summary>
    public string? RejectionReason { get; set; }

    /// <summary>Gets or sets the day of payment.</summary>
    public DateOnly? PaidOn { get; set; }

    /// <summary>Gets or sets the payment method.</summary>
    public string? PaymentMethod { get; set; }

    /// <summary>Gets or sets the ledger entry.</summary>
    public Guid? JournalEntryId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
