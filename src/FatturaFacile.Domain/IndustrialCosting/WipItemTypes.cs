// <copyright file="WipItemTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.IndustrialCosting;

/// <summary>What a valuation line values.</summary>
public static class WipItemTypes
{
    /// <summary>Work in process and semi-finished goods.</summary>
    public const string WorkInProcess = "WIP_SEMILAVORATO";

    /// <summary>Finished goods.</summary>
    public const string FinishedGood = "FINISHED_GOOD";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [WorkInProcess, FinishedGood];
}
