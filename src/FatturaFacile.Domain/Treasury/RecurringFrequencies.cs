// <copyright file="RecurringFrequencies.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// The frequencies of a recurring cash item (Laravel "RecurringCashItem::Frequencies").
/// </summary>
public static class RecurringFrequencies
{
    /// <summary>Every week.</summary>
    public const string Weekly = "weekly";

    /// <summary>Every month.</summary>
    public const string Monthly = "monthly";

    /// <summary>Every three months.</summary>
    public const string Quarterly = "quarterly";

    /// <summary>Every year.</summary>
    public const string Yearly = "yearly";

    /// <summary>Gets every frequency.</summary>
    public static IReadOnlyList<string> All { get; } = [Weekly, Monthly, Quarterly, Yearly];
}
