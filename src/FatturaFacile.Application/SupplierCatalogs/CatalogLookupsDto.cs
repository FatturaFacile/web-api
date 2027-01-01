// <copyright file="CatalogLookupsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierCatalogs;

/// <summary>The vocabularies of the module.</summary>
/// <param name="ImportFormats">The import formats.</param>
/// <param name="ImportStatuses">The import statuses.</param>
/// <param name="DiscountRuleTypes">The discount rule types.</param>
/// <param name="ComparisonStrategies">The comparison strategies.</param>
/// <param name="PriceUnits">The price units.</param>
/// <param name="DefaultDiffThreshold">The default diff threshold.</param>
public sealed record CatalogLookupsDto(
    IReadOnlyList<string> ImportFormats,
    IReadOnlyList<string> ImportStatuses,
    IReadOnlyList<string> DiscountRuleTypes,
    IReadOnlyList<string> ComparisonStrategies,
    IReadOnlyList<int> PriceUnits,
    decimal DefaultDiffThreshold);
