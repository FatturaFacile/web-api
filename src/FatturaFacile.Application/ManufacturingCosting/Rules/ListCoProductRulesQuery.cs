// <copyright file="ListCoProductRulesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ManufacturingCosting.Rules;

/// <summary>Lists the allocation rules.</summary>
/// <param name="BomId">The bill of materials filter.</param>
public sealed record ListCoProductRulesQuery(string? BomId) : IQuery<IReadOnlyList<CoProductRuleDto>>;
