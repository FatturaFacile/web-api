// <copyright file="DischargeLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// The part of a discharge taken from one lot.
/// </summary>
/// <param name="MrnLotId">The lot.</param>
/// <param name="MrnNumber">The MRN.</param>
/// <param name="MrnItemNumber">The item.</param>
/// <param name="TaricHsCode">The TARIC code.</param>
/// <param name="CountryOfOrigin">The origin.</param>
/// <param name="EntryDate">The entry date.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="NetWeightKg">The net weight.</param>
/// <param name="RemainingQuantityAfter">The balance after the discharge.</param>
/// <param name="ReleasedCustomsValue">The customs value released.</param>
/// <param name="DutyAmount">The duty.</param>
/// <param name="VatAmount">The VAT.</param>
/// <param name="PaidDutyAmount">The duty due.</param>
/// <param name="PaidVatAmount">The VAT due.</param>
/// <param name="ExtinguishedDutyAmount">The duty extinguished.</param>
/// <param name="ExtinguishedVatAmount">The VAT extinguished.</param>
/// <param name="CguReleaseAmount">The guarantee released.</param>
public sealed record DischargeLineDto(
    Guid MrnLotId,
    string MrnNumber,
    int MrnItemNumber,
    string TaricHsCode,
    string CountryOfOrigin,
    DateOnly EntryDate,
    decimal Quantity,
    decimal NetWeightKg,
    decimal RemainingQuantityAfter,
    decimal ReleasedCustomsValue,
    decimal DutyAmount,
    decimal VatAmount,
    decimal PaidDutyAmount,
    decimal PaidVatAmount,
    decimal ExtinguishedDutyAmount,
    decimal ExtinguishedVatAmount,
    decimal CguReleaseAmount);
