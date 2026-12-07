// <copyright file="InputTaxAdjustmentValues.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.SwissVat;

/// <summary>
/// The changeable fields of an input tax adjustment, as one value so that a partial update can be merged onto the stored ones.
/// </summary>
/// <param name="AdjustmentType">The adjustment type.</param>
/// <param name="EffectiveDate">The day the adjustment takes effect.</param>
/// <param name="AssetCategory">The asset category, or <see langword="null"/>.</param>
/// <param name="Description">The description.</param>
/// <param name="ReferenceDocument">The reference document, or <see langword="null"/>.</param>
/// <param name="OriginalCostChf">The original cost (CHF), or <see langword="null"/>.</param>
/// <param name="OriginalVatRate">The VAT rate of the original purchase in percent, or <see langword="null"/>.</param>
/// <param name="YearsElapsed">The years elapsed since the purchase, or <see langword="null"/>.</param>
/// <param name="PrivateOrExemptRatio">The share of private or exempt use in percent, or <see langword="null"/>.</param>
/// <param name="AdjustmentAmountChf">The adjustment of the input tax (CHF).</param>
/// <param name="Notes">The notes, or <see langword="null"/>.</param>
public sealed record InputTaxAdjustmentValues(
    string AdjustmentType,
    DateOnly EffectiveDate,
    string? AssetCategory,
    string Description,
    string? ReferenceDocument,
    decimal? OriginalCostChf,
    decimal? OriginalVatRate,
    int? YearsElapsed,
    decimal? PrivateOrExemptRatio,
    decimal AdjustmentAmountChf,
    string? Notes);
