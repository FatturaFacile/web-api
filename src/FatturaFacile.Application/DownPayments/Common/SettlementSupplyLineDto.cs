// <copyright file="SettlementSupplyLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// A line of the supply the final invoice bills.
/// </summary>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitPrice">The unit price.</param>
/// <param name="VatRate">The VAT rate in percent.</param>
public sealed record SettlementSupplyLineDto(
    string Description,
    [property: FixedScaleDecimal(4)] decimal Quantity,
    [property: FixedScaleDecimal(4)] decimal UnitPrice,
    [property: FixedScaleDecimal(2)] decimal VatRate);
