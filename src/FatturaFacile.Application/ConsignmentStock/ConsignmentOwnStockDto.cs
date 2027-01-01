// <copyright file="ConsignmentOwnStockDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// The balance sheet block of the valuation.
/// </summary>
/// <param name="OurStockAtThirdPartiesValue">The value of our goods at third parties.</param>
public sealed record ConsignmentOwnStockDto(decimal OurStockAtThirdPartiesValue);
