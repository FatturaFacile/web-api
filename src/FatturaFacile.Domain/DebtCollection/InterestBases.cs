// <copyright file="InterestBases.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DebtCollection;

/// <summary>The day-count bases of the late-payment interest.</summary>
public static class InterestBases
{
    /// <summary>Actual days over a 365-day year.</summary>
    public const string Actual365 = "actual_365";

    /// <summary>Actual days over a 360-day year.</summary>
    public const string Actual360 = "actual_360";

    /// <summary>Actual days over the length of the calendar year.</summary>
    public const string ActualActual = "actual_actual";

    /// <summary>Gets every basis.</summary>
    public static IReadOnlyList<string> All { get; } = [Actual365, Actual360, ActualActual];
}
