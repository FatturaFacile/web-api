// <copyright file="CguCurrencyDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// The guarantee of the active customs warehouses in one currency.
/// </summary>
/// <param name="Currency">The currency.</param>
/// <param name="Ceiling">The ceiling.</param>
/// <param name="Utilized">In use.</param>
/// <param name="Available">Available.</param>
/// <param name="UtilizationPercent">Share in use.</param>
public sealed record CguCurrencyDto(
    string Currency,
    [property: FixedScaleDecimal(2)] decimal Ceiling,
    [property: FixedScaleDecimal(2)] decimal Utilized,
    [property: FixedScaleDecimal(2)] decimal Available,
    decimal UtilizationPercent);
