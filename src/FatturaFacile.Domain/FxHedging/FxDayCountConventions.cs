// <copyright file="FxDayCountConventions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.FxHedging;

/// <summary>The day count conventions of the intercompany interest (Laravel "DayCountConvention").</summary>
public static class FxDayCountConventions
{
    /// <summary>The value "act_360".</summary>
    public const string Act360 = "act_360";

    /// <summary>The value "act_365".</summary>
    public const string Act365 = "act_365";

    /// <summary>The value "thirty_360".</summary>
    public const string Thirty360 = "thirty_360";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [Act360, Act365, Thirty360];
}
