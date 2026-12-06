// <copyright file="ListSupplierCostRulesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Purchases.CostRules;

/// <summary>
/// Lists every supplier cost rule, ordered by supplier ("GET /api/v1/purchases/cost-rules"; Laravel returns the plain list,
/// without a grid).
/// </summary>
public sealed record ListSupplierCostRulesQuery : IQuery<IReadOnlyList<SupplierCostRuleDto>>;
