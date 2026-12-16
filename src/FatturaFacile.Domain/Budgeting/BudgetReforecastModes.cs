// <copyright file="BudgetReforecastModes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Budgeting;

/// <summary>How a reforecast fills the open periods.</summary>
public static class BudgetReforecastModes
{
    /// <summary>What is left of the annual amount is spread over the open periods.</summary>
    public const string KeepAnnualTarget = "keep_annual_target";

    /// <summary>The open periods keep the amounts of the base version.</summary>
    public const string KeepRemaining = "keep_remaining";

    /// <summary>Gets every mode.</summary>
    public static IReadOnlyList<string> All { get; } = [KeepAnnualTarget, KeepRemaining];
}
