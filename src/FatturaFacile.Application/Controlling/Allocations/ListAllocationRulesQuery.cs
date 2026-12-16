// <copyright file="ListAllocationRulesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.Allocations;

/// <summary>Lists the allocation rules in the order they run, a page at a time.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListAllocationRulesQuery(GridRequest Grid) : IQuery<GridResult<AllocationRuleDto>>;
