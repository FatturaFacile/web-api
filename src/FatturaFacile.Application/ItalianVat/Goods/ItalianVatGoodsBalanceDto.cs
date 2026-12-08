// <copyright file="ItalianVatGoodsBalanceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.ItalianVat.Goods;

/// <summary>
/// The goods still held for a third party, per description and unit.
/// </summary>
/// <param name="ContactId">The owner.</param>
/// <param name="Description">The description.</param>
/// <param name="Unit">The unit.</param>
/// <param name="HeldQuantity">The quantity held.</param>
/// <param name="HeldValue">The value held.</param>
public sealed record ItalianVatGoodsBalanceDto(
    Guid ContactId,
    string Description,
    string Unit,
    [property: FixedScaleDecimal(2)] decimal HeldQuantity,
    [property: FixedScaleDecimal(2)] decimal HeldValue);
