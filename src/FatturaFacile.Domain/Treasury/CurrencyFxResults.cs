// <copyright file="CurrencyFxResults.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Treasury;

/// <summary>The outcome of the revaluation of a line.</summary>
public static class CurrencyFxResults
{
    /// <summary>The value rose.</summary>
    public const string Gain = "gain";

    /// <summary>The value fell.</summary>
    public const string Loss = "loss";

    /// <summary>Nothing changed.</summary>
    public const string Neutral = "neutral";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Gain, Loss, Neutral];
}
