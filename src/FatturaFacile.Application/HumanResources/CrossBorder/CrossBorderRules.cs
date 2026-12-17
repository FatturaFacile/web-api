// <copyright file="CrossBorderRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;

namespace FatturaFacile.Application.HumanResources.CrossBorder;

/// <summary>Italy-Switzerland cross-border regime.</summary>
public static class CrossBorderRules
{
    private static readonly DateOnly NewAgreement = new(2023, 7, 17);

    /// <summary>Resolves the tax regime from the start of the cross-border work.</summary>
    /// <param name="firstEmployment">The first day of cross-border employment.</param>
    /// <param name="withinBorderZone">Whether the domicile is within 20 km of the border.</param>
    /// <returns>The regime.</returns>
    public static string Regime(DateOnly? firstEmployment, bool withinBorderZone)
    {
        var current = firstEmployment < NewAgreement ? CrossBorderRegimes.Old : CrossBorderRegimes.New;
        return !withinBorderZone || firstEmployment is null ? CrossBorderRegimes.NotApplicable : current;
    }
}
