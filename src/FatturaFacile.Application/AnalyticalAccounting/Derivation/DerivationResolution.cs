// <copyright file="DerivationResolution.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticalAccounting.Derivation;

/// <summary>The outcome of the derivation of the dimensions of a posting line.</summary>
/// <param name="Dimensions">The resolved dimensions.</param>
/// <param name="Provenance">How each resolved dimension was found (MANUAL, RULE or MASTER_DEFAULT), by dimension name.</param>
/// <param name="Source">The strongest source among the dimensions: MANUAL, then RULE, then MASTER_DEFAULT.</param>
/// <param name="RuleIds">The rules that supplied at least one dimension, in the order they were applied.</param>
public sealed record DerivationResolution(
    DerivationDimensions Dimensions,
    IReadOnlyDictionary<string, string> Provenance,
    string Source,
    IReadOnlyList<Guid> RuleIds);
