// <copyright file="SkontoResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Payables;

/// <summary>
/// The cash discount of one open item at a reference date. The days remaining are negative once the deadline has passed and
/// <see langword="null"/> when the item has no terms.
/// </summary>
/// <param name="Eligible">Whether the discount can still be earned.</param>
/// <param name="Percentage">The discount percentage of the terms.</param>
/// <param name="DeadlineDate">The last day the discount applies.</param>
/// <param name="DaysRemaining">The days left to the deadline.</param>
/// <param name="SavingsAmount">The discount that can still be earned.</param>
/// <param name="NetPayableWithSkonto">The amount to pay taking the discount.</param>
/// <param name="StandardAmount">The amount to pay without the discount.</param>
/// <param name="TermsSource">Where the terms come from.</param>
/// <param name="NetDays">The net payment days of the terms.</param>
public sealed record SkontoResult(
    bool Eligible,
    decimal? Percentage,
    DateOnly? DeadlineDate,
    int? DaysRemaining,
    decimal SavingsAmount,
    decimal NetPayableWithSkonto,
    decimal StandardAmount,
    string? TermsSource,
    int? NetDays)
{
    /// <summary>
    /// Gets a value indicating whether the item has usable terms (an expired discount still shows them).
    /// </summary>
    public bool HasTerms => Percentage is not null;
}
