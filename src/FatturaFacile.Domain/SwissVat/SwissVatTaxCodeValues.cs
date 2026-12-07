// <copyright file="SwissVatTaxCodeValues.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.SwissVat;

/// <summary>
/// The changeable settings of a Swiss VAT tax code, as one value so that a partial update can be merged onto the stored ones.
/// </summary>
/// <param name="Name">The name.</param>
/// <param name="Description">The description, or <see langword="null"/>.</param>
/// <param name="RateType">The rate type.</param>
/// <param name="ExemptionType">The exemption type.</param>
/// <param name="RatePercent">The rate in percent.</param>
/// <param name="AfcBox">The box of the VAT form.</param>
/// <param name="IsBezugsteuer">Whether the code is an acquisition tax code.</param>
/// <param name="IsInputTaxDeductible">Whether the input tax of the code is deductible.</param>
/// <param name="SssSectorCode">The flat rate sector, or <see langword="null"/>.</param>
/// <param name="EffectiveFrom">The first day the code applies.</param>
/// <param name="EffectiveTo">The last day the code applies, or <see langword="null"/>.</param>
/// <param name="IsActive">Whether the code can be used.</param>
public sealed record SwissVatTaxCodeValues(
    string Name,
    string? Description,
    string RateType,
    string ExemptionType,
    decimal RatePercent,
    string AfcBox,
    bool IsBezugsteuer,
    bool IsInputTaxDeductible,
    string? SssSectorCode,
    DateOnly EffectiveFrom,
    DateOnly? EffectiveTo,
    bool IsActive);
