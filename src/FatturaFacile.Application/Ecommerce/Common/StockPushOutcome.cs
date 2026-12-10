// <copyright file="StockPushOutcome.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ecommerce.Common;

/// <summary>
/// The result of a stock update on a shop.
/// </summary>
/// <param name="Accepted">Whether the shop took the quantity.</param>
/// <param name="LearnedExtra">Platform specific ids discovered during the update, to remember on the mapping.</param>
public sealed record StockPushOutcome(bool Accepted, IReadOnlyDictionary<string, string?> LearnedExtra)
{
    /// <summary>Gets the outcome of an update that was not made because the record cannot be addressed.</summary>
    public static StockPushOutcome Skipped { get; } = new(Accepted: false, new Dictionary<string, string?>(StringComparer.Ordinal));

    /// <summary>Creates the outcome of an accepted update.</summary>
    /// <param name="learned">The ids discovered during the update.</param>
    /// <returns>The outcome.</returns>
    public static StockPushOutcome Done(IReadOnlyDictionary<string, string?>? learned = null) =>
        new(Accepted: true, learned ?? new Dictionary<string, string?>(StringComparer.Ordinal));
}
