// <copyright file="DischargePart.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.BondedWarehouses;

/// <summary>
/// The part of a discharge taken from one lot, with its apportioned amounts.
/// </summary>
/// <param name="Lot">The lot.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="NetWeightKg">The net weight.</param>
/// <param name="ReleasedCustomsValue">The customs value released.</param>
/// <param name="DutyAmount">The suspended duty of the quantity.</param>
/// <param name="VatAmount">The suspended VAT of the quantity.</param>
/// <param name="CguReleaseAmount">The guarantee released.</param>
/// <param name="PaidDutyAmount">The duty that becomes due.</param>
/// <param name="PaidVatAmount">The VAT that becomes due.</param>
/// <param name="ExtinguishedDutyAmount">The duty extinguished.</param>
/// <param name="ExtinguishedVatAmount">The VAT extinguished.</param>
public sealed record DischargePart(
    BondedMrnLot Lot,
    decimal Quantity,
    decimal NetWeightKg,
    decimal ReleasedCustomsValue,
    decimal DutyAmount,
    decimal VatAmount,
    decimal CguReleaseAmount,
    decimal PaidDutyAmount,
    decimal PaidVatAmount,
    decimal ExtinguishedDutyAmount,
    decimal ExtinguishedVatAmount);
