// <copyright file="F24TaxCodeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>A tax code offered by the workspace.</summary>
/// <param name="Section">The section.</param>
/// <param name="Code">The code.</param>
/// <param name="TranslationKey">The key of the description.</param>
/// <param name="RequiresInstallment">Whether the installment is required.</param>
/// <param name="PeriodFormat">The period of the code.</param>
public sealed record F24TaxCodeDto(
    string Section,
    string Code,
    string TranslationKey,
    bool RequiresInstallment,
    string PeriodFormat);
