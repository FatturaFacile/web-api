// <copyright file="FxHedgePurposes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.FxHedging;

/// <summary>The accounting designation of a derivative (OIC 32 / Swiss GAAP FER 27, Laravel "HedgePurpose").</summary>
public static class FxHedgePurposes
{
    /// <summary>A cash flow hedge.</summary>
    public const string CashFlowHedge = "cash_flow_hedge";

    /// <summary>A fair value hedge.</summary>
    public const string FairValueHedge = "fair_value_hedge";

    /// <summary>A speculative derivative that is not a hedge.</summary>
    public const string SpeculativeNonHedge = "speculative_non_hedge";

    /// <summary>Gets every purpose.</summary>
    public static IReadOnlyList<string> All { get; } = [CashFlowHedge, FairValueHedge, SpeculativeNonHedge];
}
