// <copyright file="ListSlottingRulesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.SlottingRules;

/// <summary>
/// Lists the slotting rules by priority, filtered by warehouse, ABC class, state and search (Laravel "SlottingRuleController::index").
/// </summary>
/// <param name="Grid">The paging, sorting and column filters.</param>
/// <param name="WarehouseId">The warehouse, as sent.</param>
/// <param name="AbcClass">The ABC class.</param>
/// <param name="IsActive">The state, as sent ("true", "false", "1" or "0").</param>
/// <param name="Search">Part of the name.</param>
public sealed record ListSlottingRulesQuery(GridRequest Grid, string? WarehouseId, string? AbcClass, string? IsActive, string? Search)
    : IQuery<GridResult<SlottingRuleDto>>;
