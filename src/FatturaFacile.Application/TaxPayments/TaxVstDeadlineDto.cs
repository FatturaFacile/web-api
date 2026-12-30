// <copyright file="TaxVstDeadlineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxPayments;

/// <summary>An open payment or refund claim deadline.</summary>
public sealed record TaxVstDeadlineDto
{
    /// <summary>Gets the kind, declaration_payment or refund_claim.</summary>
    public string Kind { get; init; } = string.Empty;

    /// <summary>Gets the record.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the deadline.</summary>
    public DateOnly Deadline { get; init; }

    /// <summary>Gets the amount at stake.</summary>
    public decimal Amount { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the days left, negative when overdue.</summary>
    public int DaysRemaining { get; init; }

    /// <summary>Gets a value indicating whether the deadline passed.</summary>
    public bool Overdue { get; init; }
}
