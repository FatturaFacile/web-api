// <copyright file="RebateTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Rebates;

/// <summary>
/// The kinds of rebate programme.
/// </summary>
public static class RebateTypes
{
    /// <summary>Tiered volume rebate: the scale of tiers earns a percentage and/or a flat amount.</summary>
    public const string TieredVolume = "tiered_volume";

    /// <summary>Fixed bonus unlocked when the qualifying spend reaches the target.</summary>
    public const string FixedBonus = "fixed_bonus";

    /// <summary>Marketing, co-marketing and listing contributions planned by date, independent from the volume.</summary>
    public const string MarketingContribution = "marketing_contribution";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [TieredVolume, FixedBonus, MarketingContribution];
}
