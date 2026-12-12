// <copyright file="ListWaveRulesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.WaveRules;

/// <summary>
/// Lists the wave rules by priority, filtered by warehouse, state and search (Laravel "WaveRuleController::index").
/// </summary>
/// <param name="Grid">The paging, sorting and column filters.</param>
/// <param name="WarehouseId">The warehouse, as sent.</param>
/// <param name="IsActive">The state, as sent ("true", "false", "1" or "0").</param>
/// <param name="Search">Part of the name.</param>
public sealed record ListWaveRulesQuery(GridRequest Grid, string? WarehouseId, string? IsActive, string? Search)
    : IQuery<GridResult<WaveRuleDto>>;
