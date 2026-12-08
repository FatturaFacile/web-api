// <copyright file="ItalianVatRegisterEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.ItalianVat.Registers;

/// <summary>
/// A register line as the API shows it (Laravel "VatRegisterEntryResource"): amounts are decimal strings.
/// </summary>
/// <param name="Id">The line.</param>
/// <param name="SectionId">The sectional.</param>
/// <param name="RegisterType">The register.</param>
/// <param name="Year">The year.</param>
/// <param name="ProtocolNumber">The protocol number.</param>
/// <param name="EntryDate">The date of registration.</param>
/// <param name="DocumentDate">The date of the document.</param>
/// <param name="DocumentNumber">The number of the document.</param>
/// <param name="DocumentKind">The kind of the document.</param>
/// <param name="DocumentTypeCode">The FatturaPA document type.</param>
/// <param name="ContactId">The counterparty record.</param>
/// <param name="CounterpartyName">The name of the counterparty.</param>
/// <param name="CounterpartyVat">The VAT number of the counterparty.</param>
/// <param name="TaxableAmount">The taxable amount.</param>
/// <param name="VatRate">The VAT rate.</param>
/// <param name="VatAmount">The VAT.</param>
/// <param name="VatNature">The nature.</param>
/// <param name="GrossAmount">The gross amount.</param>
/// <param name="DeductionPercentage">The deductible percentage.</param>
/// <param name="DeductibleVat">The deductible VAT.</param>
/// <param name="NonDeductibleVat">The non-deductible VAT.</param>
/// <param name="NonDeductibleReason">The reason of the non-deductibility.</param>
/// <param name="PrintId">The definitive print.</param>
/// <param name="Notes">The notes.</param>
/// <param name="SourceType">The type of the source record.</param>
/// <param name="SourceId">The source record.</param>
/// <param name="IsLocked">Whether a definitive print locks the line.</param>
public sealed record ItalianVatRegisterEntryDto(
    Guid Id,
    Guid SectionId,
    string RegisterType,
    int Year,
    int ProtocolNumber,
    DateOnly EntryDate,
    DateOnly? DocumentDate,
    string? DocumentNumber,
    string DocumentKind,
    string? DocumentTypeCode,
    Guid? ContactId,
    string? CounterpartyName,
    string? CounterpartyVat,
    [property: FixedScaleDecimal(2)] decimal TaxableAmount,
    [property: FixedScaleDecimal(2)] decimal VatRate,
    [property: FixedScaleDecimal(2)] decimal VatAmount,
    string? VatNature,
    [property: FixedScaleDecimal(2)] decimal GrossAmount,
    [property: FixedScaleDecimal(2)] decimal DeductionPercentage,
    [property: FixedScaleDecimal(2)] decimal DeductibleVat,
    [property: FixedScaleDecimal(2)] decimal NonDeductibleVat,
    string? NonDeductibleReason,
    Guid? PrintId,
    string? Notes,
    string? SourceType,
    Guid? SourceId,
    bool IsLocked);
