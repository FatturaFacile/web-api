// <copyright file="PosJurisdictions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PointOfSale;

/// <summary>Fiscal jurisdictions of a till.</summary>
public static class PosJurisdictions
{
    /// <summary>Italy.</summary>
    public const string Italy = "IT";

    /// <summary>Switzerland: the cash part is rounded to 0.05 CHF.</summary>
    public const string Switzerland = "CH";

    /// <summary>Gets every jurisdiction.</summary>
    public static IReadOnlyList<string> All { get; } = [Italy, Switzerland];
}
