// <copyright file="F24TaxCode.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Treasury;

/// <summary>A reference tributo or causale code of the Modello F24.</summary>
/// <param name="Section">The section.</param>
/// <param name="Code">The code.</param>
/// <param name="TranslationKey">The key of the description.</param>
/// <param name="RequiresInstallment">Whether the installment is required.</param>
/// <param name="PeriodFormat">The period of the code, "month" or "year".</param>
public sealed record F24TaxCode(string Section, string Code, string TranslationKey, bool RequiresInstallment, string PeriodFormat);
