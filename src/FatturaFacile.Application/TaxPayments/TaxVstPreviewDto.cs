// <copyright file="TaxVstPreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Tax, net amount and deadlines of a benefit.</summary>
public sealed record TaxVstPreviewDto
{
    /// <summary>Gets the gross benefit.</summary>
    public decimal Gross { get; init; }

    /// <summary>Gets the rate percentage.</summary>
    public decimal Rate { get; init; }

    /// <summary>Gets the tax.</summary>
    public decimal Tax { get; init; }

    /// <summary>Gets the net amount.</summary>
    public decimal Net { get; init; }

    /// <summary>Gets the due date of the benefit.</summary>
    public DateOnly DueDate { get; init; }

    /// <summary>Gets the last day to pay.</summary>
    public DateOnly PaymentDeadline { get; init; }

    /// <summary>Gets the day the refund right expires.</summary>
    public DateOnly ClaimDeadline { get; init; }
}
