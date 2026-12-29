// <copyright file="BondedMrnLotInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// The data of an entry of goods under an MRN.
/// </summary>
/// <param name="AuthorizationId">The authorization.</param>
/// <param name="MrnNumber">The MRN.</param>
/// <param name="MrnItemNumber">The declaration item; 1 when omitted.</param>
/// <param name="DeclarationType">The declaration type.</param>
/// <param name="EntryDate">The entry date.</param>
/// <param name="ProductId">The product.</param>
/// <param name="WmsLotId">The warehouse management lot.</param>
/// <param name="TaricHsCode">The TARIC code.</param>
/// <param name="CountryOfOrigin">The country of origin.</param>
/// <param name="PreferentialOrigin">Whether the origin is preferential.</param>
/// <param name="PreferentialAgreementCode">The preferential agreement.</param>
/// <param name="InitialQuantity">The quantity.</param>
/// <param name="UnitOfMeasure">The unit; "EA" when omitted.</param>
/// <param name="InitialNetWeightKg">The net weight.</param>
/// <param name="InitialGrossWeightKg">The gross weight; the net weight when omitted.</param>
/// <param name="CustomsStatisticalValue">The customs value.</param>
/// <param name="DutyRatePercent">The duty rate.</param>
/// <param name="VatRatePercent">The VAT rate.</param>
/// <param name="SuspendedDutyAmount">The suspended duty; computed when omitted.</param>
/// <param name="SuspendedVatAmount">The suspended VAT; computed when omitted.</param>
public sealed record BondedMrnLotInput(
    Guid? AuthorizationId,
    string? MrnNumber,
    int? MrnItemNumber,
    string? DeclarationType,
    DateOnly? EntryDate,
    Guid? ProductId,
    Guid? WmsLotId,
    string? TaricHsCode,
    string? CountryOfOrigin,
    bool? PreferentialOrigin,
    string? PreferentialAgreementCode,
    decimal? InitialQuantity,
    string? UnitOfMeasure,
    decimal? InitialNetWeightKg,
    decimal? InitialGrossWeightKg,
    decimal? CustomsStatisticalValue,
    decimal? DutyRatePercent,
    decimal? VatRatePercent,
    decimal? SuspendedDutyAmount,
    decimal? SuspendedVatAmount);
