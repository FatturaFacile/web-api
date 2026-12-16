// <copyright file="ProjectedDepreciation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Depreciation;

/// <summary>The projected depreciation of one period of a book.</summary>
/// <param name="PeriodCode">The period code.</param>
/// <param name="OpeningBookValue">The book value at the start of the period.</param>
/// <param name="DepreciationAmount">The charge.</param>
/// <param name="ClosingBookValue">The book value at the end of the period.</param>
/// <param name="AccumulatedDepreciation">The accumulated depreciation at the end of the period.</param>
public sealed record ProjectedDepreciation(string PeriodCode, decimal OpeningBookValue, decimal DepreciationAmount, decimal ClosingBookValue, decimal AccumulatedDepreciation);
