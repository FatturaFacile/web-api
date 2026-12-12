// <copyright file="ListPickingWaveRulesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PickingWaveRules;

/// <summary>
/// Lists the picking wave rules by priority and name, filtered by warehouse, state and search (Laravel "PickingWaveRuleController::index").
/// </summary>
/// <param name="Grid">The paging, sorting and column filters.</param>
/// <param name="WarehouseId">The warehouse, as sent.</param>
/// <param name="IsActive">The state, as sent ("true", "false", "1" or "0").</param>
/// <param name="Search">Part of the name or the code.</param>
public sealed record ListPickingWaveRulesQuery(GridRequest Grid, string? WarehouseId, string? IsActive, string? Search)
    : IQuery<GridResult<PickingWaveRuleDto>>;
