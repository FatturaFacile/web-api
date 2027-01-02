// <copyright file="ReimbursementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Reimbursements;

/// <summary>An expense or a journey the association reimburses.</summary>
public sealed record ReimbursementDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the person.</summary>
    public Guid MemberId { get; init; }

    /// <summary>Gets the volunteer record.</summary>
    public Guid? VolunteerId { get; init; }

    /// <summary>Gets the kind: mileage or expense.</summary>
    public string Kind { get; init; } = string.Empty;

    /// <summary>Gets the day of the expense.</summary>
    public DateOnly IncurredOn { get; init; }

    /// <summary>Gets the description.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Gets the vehicle.</summary>
    public string? Vehicle { get; init; }

    /// <summary>Gets the plate.</summary>
    public string? Plate { get; init; }

    /// <summary>Gets the distance.</summary>
    public decimal? DistanceKm { get; init; }

    /// <summary>Gets the price of a kilometre.</summary>
    public decimal? UnitPrice { get; init; }

    /// <summary>Gets the amount.</summary>
    public decimal Amount { get; init; }

    /// <summary>Gets the project.</summary>
    public Guid? ProjectId { get; init; }

    /// <summary>Gets the campaign.</summary>
    public Guid? CampaignId { get; init; }

    /// <summary>Gets the cost centre.</summary>
    public Guid? CostCenterId { get; init; }

    /// <summary>Gets the expense account.</summary>
    public Guid? ExpenseAccountId { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets who decided.</summary>
    public Guid? DecidedBy { get; init; }

    /// <summary>Gets when it was decided (UTC).</summary>
    public DateTime? DecidedAt { get; init; }

    /// <summary>Gets why it was rejected.</summary>
    public string? RejectionReason { get; init; }

    /// <summary>Gets the day of the payment.</summary>
    public DateOnly? PaidOn { get; init; }

    /// <summary>Gets how it was paid.</summary>
    public string? PaymentMethod { get; init; }

    /// <summary>Gets the journal entry of the payment.</summary>
    public Guid? JournalEntryId { get; init; }

    /// <summary>Gets the proofs.</summary>
    public IReadOnlyList<ReimbursementAttachmentDto> Attachments { get; init; } = [];

    /// <summary>Gets the person with the names.</summary>
    public ReimbursementMemberDto? Member { get; init; }
}
