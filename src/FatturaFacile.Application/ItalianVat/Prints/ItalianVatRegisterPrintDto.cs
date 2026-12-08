// <copyright file="ItalianVatRegisterPrintDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.ItalianVat.Prints;

/// <summary>
/// A definitive print as the API shows it (Laravel "VatRegisterPrintResource").
/// </summary>
/// <param name="Id">The print.</param>
/// <param name="SectionId">The sectional.</param>
/// <param name="Year">The year.</param>
/// <param name="PeriodFrom">The date of the first printed line.</param>
/// <param name="PeriodTo">The date the print closes.</param>
/// <param name="FirstProtocol">The first protocol.</param>
/// <param name="LastProtocol">The last protocol.</param>
/// <param name="EntriesCount">The number of lines.</param>
/// <param name="PageFrom">The first page.</param>
/// <param name="PageTo">The last page.</param>
/// <param name="TotalTaxable">The taxable total.</param>
/// <param name="TotalVat">The VAT total.</param>
/// <param name="TotalDeductibleVat">The deductible VAT total.</param>
/// <param name="ContentHash">The hash of the printed lines.</param>
/// <param name="StampReference">The virtual stamp reference.</param>
/// <param name="PrintedAt">The instant of the print (ISO 8601).</param>
/// <param name="PrintedBy">The user who printed.</param>
public sealed record ItalianVatRegisterPrintDto(
    Guid Id,
    Guid SectionId,
    int Year,
    DateOnly PeriodFrom,
    DateOnly PeriodTo,
    int FirstProtocol,
    int LastProtocol,
    int EntriesCount,
    int PageFrom,
    int PageTo,
    [property: FixedScaleDecimal(2)] decimal TotalTaxable,
    [property: FixedScaleDecimal(2)] decimal TotalVat,
    [property: FixedScaleDecimal(2)] decimal TotalDeductibleVat,
    string ContentHash,
    string StampReference,
    string PrintedAt,
    Guid? PrintedBy);
