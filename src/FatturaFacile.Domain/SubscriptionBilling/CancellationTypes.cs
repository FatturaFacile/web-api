// <copyright file="CancellationTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.SubscriptionBilling;

/// <summary>
/// The kinds of cancellation of a subscription.
/// </summary>
public static class CancellationTypes
{
    /// <summary>It takes effect now (or on the day stated).</summary>
    public const string Immediate = "immediate";

    /// <summary>It takes effect at the end of the term.</summary>
    public const string EndOfTerm = "end_of_term";

    /// <summary>Gets the kinds a request may state.</summary>
    public static IReadOnlyList<string> All { get; } = [Immediate, EndOfTerm];
}
