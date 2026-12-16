// <copyright file="ListRulesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticalAccounting.Rules;

/// <summary>Lists the derivation rules by priority and name, a page at a time.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListRulesQuery(GridRequest Grid) : IQuery<GridResult<DerivationRuleDto>>;
