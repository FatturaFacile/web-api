// <copyright file="TaxVstRefundClaimDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxPayments;

/// <summary>A Verrechnungssteuer refund claim.</summary>
public sealed record TaxVstRefundClaimDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the declaration.</summary>
    public Guid? DeclarationId { get; init; }

    /// <summary>Gets the claimant.</summary>
    public string? ClaimantName { get; init; }

    /// <summary>Gets the year of the claim.</summary>
    public int ClaimYear { get; init; }

    /// <summary>Gets the due date of the benefit.</summary>
    public DateOnly DueDate { get; init; }

    /// <summary>Gets the gross income.</summary>
    public decimal GrossIncome { get; init; }

    /// <summary>Gets the rate.</summary>
    public decimal RatePercent { get; init; }

    /// <summary>Gets the tax withheld.</summary>
    public decimal WithheldAmount { get; init; }

    /// <summary>Gets the amount claimed.</summary>
    public decimal RefundAmount { get; init; }

    /// <summary>Gets the day the right expires.</summary>
    public DateOnly ClaimDeadline { get; init; }

    /// <summary>Gets the days left while not refunded.</summary>
    public int? DaysRemaining { get; init; }

    /// <summary>Gets a value indicating whether a draft claim can no longer be filed.</summary>
    public bool Expired { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the instant of the filing.</summary>
    public DateTime? FiledAt { get; init; }

    /// <summary>Gets the day of the refund.</summary>
    public DateOnly? RefundedOn { get; init; }

    /// <summary>Gets the amount received.</summary>
    public decimal? RefundedAmount { get; init; }

    /// <summary>Gets the fields of the form.</summary>
    public System.Text.Json.JsonElement? FormData { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
