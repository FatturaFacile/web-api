// <copyright file="RateRuleInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FxHedging.CashPools;

/// <summary>The rule of an intercompany rate as it is sent.</summary>
public sealed record RateRuleInput
{
    /// <summary>Gets the name of the reference rate.</summary>
    public Optional<string?> ReferenceRate { get; init; }

    /// <summary>Gets the reference rate, in percent.</summary>
    public Optional<decimal?> ReferenceRatePercent { get; init; }

    /// <summary>Gets the spread, in basis points.</summary>
    public Optional<int?> SpreadBps { get; init; }

    /// <summary>Gets the lowest rate, in percent.</summary>
    public Optional<decimal?> FloorPercent { get; init; }

    /// <summary>Gets a value indicating whether the rule has any field, an empty object being as good as none.</summary>
    public bool HasAnyField => ReferenceRate.HasValue || ReferenceRatePercent.HasValue || SpreadBps.HasValue || FloorPercent.HasValue;

    /// <summary>Normalises the rule the way Laravel stores it: the reference rate "FIXED" and the percent and spread zero when not sent.</summary>
    /// <returns>The rule.</returns>
    public FxRateRule ToRule() => new()
    {
        ReferenceRate = ReferenceRate.Value ?? "FIXED",
        ReferenceRatePercent = Common.FxFormat.Round(ReferenceRatePercent.Value ?? 0m, Common.FxFormat.PercentDecimals),
        SpreadBps = SpreadBps.Value ?? 0,
        FloorPercent = FloorPercent.Value is { } floor ? Common.FxFormat.Round(floor, Common.FxFormat.PercentDecimals) : null,
    };
}
