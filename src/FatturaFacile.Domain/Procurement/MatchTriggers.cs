// <copyright file="MatchTriggers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// What started a matching run (Laravel "MatchTrigger").
/// </summary>
public static class MatchTriggers
{
    /// <summary>
    /// The system matched a new invoice.
    /// </summary>
    public const string Auto = "auto";

    /// <summary>
    /// A person ran the match.
    /// </summary>
    public const string Manual = "manual";

    /// <summary>
    /// The batch run.
    /// </summary>
    public const string Batch = "batch";

    /// <summary>
    /// A re-match of a blocked invoice.
    /// </summary>
    public const string Rematch = "rematch";

    /// <summary>
    /// Determines whether the run is an unattended one, which keeps a decision a person already took.
    /// </summary>
    /// <param name="trigger">The trigger.</param>
    /// <returns><see langword="true"/> for the automatic and the batch run.</returns>
    public static bool IsUnattended(string? trigger) => string.Equals(trigger, Auto, StringComparison.Ordinal) || string.Equals(trigger, Batch, StringComparison.Ordinal);
}
