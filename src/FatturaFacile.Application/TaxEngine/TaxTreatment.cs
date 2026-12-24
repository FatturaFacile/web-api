// <copyright file="TaxTreatment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxEngine;

/// <summary>The treatment of a line before the national refinements.</summary>
/// <param name="Input">The line.</param>
/// <param name="Regime">The regime of the rule.</param>
/// <param name="ProRata">The allocation.</param>
/// <param name="Thresholds">The thresholds used.</param>
/// <param name="RuleFlags">The handling flags of the rule.</param>
public sealed record TaxTreatment(TaxDeterminationInput Input, string Regime, ProRataDto ProRata, TaxThresholdsDto Thresholds, IReadOnlyList<string> RuleFlags);
