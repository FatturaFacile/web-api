// <copyright file="SwissVatBoxLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissVat.Returns;

/// <summary>
/// One AFC form box of the reconciliation.
/// </summary>
/// <param name="Code">The box number.</param>
/// <param name="Section">The form section.</param>
/// <param name="LabelKey">The translation key of the label.</param>
/// <param name="Label">The localized label.</param>
/// <param name="Amount">The amount of the box.</param>
/// <param name="BaseAmount">The taxable base of a rate box.</param>
/// <param name="RatePercent">The rate of a rate box.</param>
/// <param name="TaxAmount">The tax of a rate box.</param>
/// <param name="SourceCount">The number of source documents (always zero, as in Laravel).</param>
/// <param name="EpochBoxAlias">The box of the other rate period.</param>
public sealed record SwissVatBoxLineDto(
    string Code,
    string Section,
    string LabelKey,
    string Label,
    string Amount,
    string? BaseAmount,
    string? RatePercent,
    string? TaxAmount,
    int SourceCount,
    string? EpochBoxAlias);
