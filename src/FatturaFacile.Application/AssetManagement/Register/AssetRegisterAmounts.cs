// <copyright file="AssetRegisterAmounts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Register;

/// <summary>The money columns of one register row or of a sum of rows.</summary>
/// <param name="CostStart">Cost at the start of the year.</param>
/// <param name="Additions">Initial additions of the year.</param>
/// <param name="Improvements">Capital improvements of the year.</param>
/// <param name="DisposalsCost">Cost disposed in the year.</param>
/// <param name="CostEnd">Cost at the end of the year.</param>
/// <param name="AccumulatedStart">Accumulated depreciation at the start of the year.</param>
/// <param name="Depreciation">Depreciation of the year.</param>
/// <param name="DisposalsAccumulated">Depreciation released by the disposals of the year.</param>
/// <param name="AccumulatedEnd">Accumulated depreciation at the end of the year.</param>
/// <param name="ValueAdjustments">Impairments net of revaluations.</param>
/// <param name="NetBookValue">Net book value at the end of the year.</param>
public sealed record AssetRegisterAmounts(
    decimal CostStart,
    decimal Additions,
    decimal Improvements,
    decimal DisposalsCost,
    decimal CostEnd,
    decimal AccumulatedStart,
    decimal Depreciation,
    decimal DisposalsAccumulated,
    decimal AccumulatedEnd,
    decimal ValueAdjustments,
    decimal NetBookValue)
{
    /// <summary>Gets the amounts of nothing.</summary>
    public static AssetRegisterAmounts Zero { get; } = new(0m, 0m, 0m, 0m, 0m, 0m, 0m, 0m, 0m, 0m, 0m);

    /// <summary>Adds two sets of amounts.</summary>
    /// <param name="other">The amounts to add.</param>
    /// <returns>The sum.</returns>
    public AssetRegisterAmounts Plus(AssetRegisterAmounts other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return new(
            CostStart + other.CostStart,
            Additions + other.Additions,
            Improvements + other.Improvements,
            DisposalsCost + other.DisposalsCost,
            CostEnd + other.CostEnd,
            AccumulatedStart + other.AccumulatedStart,
            Depreciation + other.Depreciation,
            DisposalsAccumulated + other.DisposalsAccumulated,
            AccumulatedEnd + other.AccumulatedEnd,
            ValueAdjustments + other.ValueAdjustments,
            NetBookValue + other.NetBookValue);
    }
}
