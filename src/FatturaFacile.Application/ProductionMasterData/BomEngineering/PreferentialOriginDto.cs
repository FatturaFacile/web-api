// <copyright file="PreferentialOriginDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>The EUR.1 origin test of a revision.</summary>
/// <param name="BomId">The revision.</param>
/// <param name="ItemId">The product.</param>
/// <param name="Quantity">The tested quantity.</param>
/// <param name="ExwPrice">The ex-works value.</param>
/// <param name="OriginatingValue">The originating materials.</param>
/// <param name="NonOriginatingValue">The non-originating materials.</param>
/// <param name="NonOriginatingPercentage">Their share of the ex-works value.</param>
/// <param name="ThresholdPercentage">The admitted share.</param>
/// <param name="Eligible">Whether the product is eligible.</param>
/// <param name="Lines">The tested materials.</param>
public sealed record PreferentialOriginDto(
    Guid BomId,
    Guid ItemId,
    decimal Quantity,
    decimal ExwPrice,
    decimal OriginatingValue,
    decimal NonOriginatingValue,
    decimal NonOriginatingPercentage,
    decimal ThresholdPercentage,
    bool Eligible,
    IReadOnlyList<PreferentialOriginLineDto> Lines);
