// <copyright file="ExpenseClaimPayoutDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>The payment of an expense report.</summary>
public sealed record ExpenseClaimPayoutDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the report.</summary>
    public Guid ExpenseReportId { get; init; }

    /// <summary>Gets the channel.</summary>
    public string Channel { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the identifier of the message sent to the bank.</summary>
    public string? MessageId { get; init; }

    /// <summary>Gets the amount paid.</summary>
    public decimal TotalAmount { get; init; }

    /// <summary>Gets the taxable part.</summary>
    public decimal TaxableAmount { get; init; }

    /// <summary>Gets the exempt part.</summary>
    public decimal ExemptAmount { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the execution day.</summary>
    public DateOnly? ExecutionDate { get; init; }

    /// <summary>Gets the name of the exported file.</summary>
    public string? FileName { get; init; }

    /// <summary>Gets when the payout was created.</summary>
    public DateTime? CreatedAt { get; init; }
}
