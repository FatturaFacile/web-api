// <copyright file="CurrencyRevaluationStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Treasury;

/// <summary>The life of a period-end revaluation.</summary>
public static class CurrencyRevaluationStatuses
{
    /// <summary>Simulated, nothing posted.</summary>
    public const string Draft = "draft";

    /// <summary>Posted to the ledger.</summary>
    public const string Posted = "posted";

    /// <summary>The entry was reversed.</summary>
    public const string Reversed = "reversed";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Draft, Posted, Reversed];
}
