// <copyright file="ExpenseCardTransactionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>A corporate card statement line as returned to clients.</summary>
public sealed record ExpenseCardTransactionDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the card.</summary>
    public Guid CardAccountId { get; init; }

    /// <summary>Gets the merchant.</summary>
    public string MerchantName { get; init; } = string.Empty;

    /// <summary>Gets the day of the purchase.</summary>
    public DateOnly TransactionDate { get; init; }

    /// <summary>Gets the day the purchase was posted.</summary>
    public DateOnly? PostingDate { get; init; }

    /// <summary>Gets the amount.</summary>
    public decimal Amount { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the last four digits of the card.</summary>
    public string? CardLast4 { get; init; }

    /// <summary>Gets the name of the card holder.</summary>
    public string? HolderName { get; init; }

    /// <summary>Gets the reconciliation status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the part of the amount covered by expense lines.</summary>
    public decimal MatchedAmount { get; init; }

    /// <summary>Gets the part of the amount that is not covered yet.</summary>
    public decimal RemainingAmount { get; init; }

    /// <summary>Gets the expense lines matched to the statement line.</summary>
    public IReadOnlyList<ExpenseMatchedLineDto> MatchedLines { get; init; } = [];
}
