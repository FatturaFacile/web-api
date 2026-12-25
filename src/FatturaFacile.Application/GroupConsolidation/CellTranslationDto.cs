// <copyright file="CellTranslationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>The translation behind the cell of an entity.</summary>
/// <param name="LocalBalance">The balance in the currency of the entity.</param>
/// <param name="LocalCurrency">That currency.</param>
/// <param name="RateTypeApplied">The rate type; "cta" when there is only the translation difference.</param>
/// <param name="Rate">The rate.</param>
/// <param name="TranslatedBalance">The translated balance.</param>
public sealed record CellTranslationDto(string LocalBalance, string LocalCurrency, string RateTypeApplied, string Rate, string TranslatedBalance);
