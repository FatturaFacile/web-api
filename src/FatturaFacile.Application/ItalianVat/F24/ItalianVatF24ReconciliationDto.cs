// <copyright file="ItalianVatF24ReconciliationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.ItalianVat.F24;

/// <summary>
/// Certified, due and paid amounts of a year with their differences.
/// </summary>
/// <param name="Year">The year.</param>
/// <param name="CertifiedWithheld">Tax and contributions certified in the CU.</param>
/// <param name="Due">The F24 due.</param>
/// <param name="Paid">The F24 paid.</param>
/// <param name="DueDifference">Certified less due.</param>
/// <param name="Unpaid">Due less paid.</param>
/// <param name="Status">"balanced" or "unbalanced".</param>
/// <param name="ByTaxCode">The detail per tax code.</param>
public sealed record ItalianVatF24ReconciliationDto(
    int Year,
    [property: FixedScaleDecimal(2)] decimal CertifiedWithheld,
    [property: JsonPropertyName("f24_due"), FixedScaleDecimal(2)] decimal Due,
    [property: JsonPropertyName("f24_paid"), FixedScaleDecimal(2)] decimal Paid,
    [property: FixedScaleDecimal(2)] decimal DueDifference,
    [property: FixedScaleDecimal(2)] decimal Unpaid,
    string Status,
    IReadOnlyList<ItalianVatF24TaxCodeDto> ByTaxCode);
