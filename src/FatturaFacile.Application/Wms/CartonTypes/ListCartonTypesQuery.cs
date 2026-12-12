// <copyright file="ListCartonTypesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.CartonTypes;

/// <summary>
/// Lists the carton types by code, filtered by state and search (Laravel "CartonTypeController::index").
/// </summary>
/// <param name="Grid">The paging, sorting and column filters.</param>
/// <param name="IsActive">The state, as sent ("true", "false", "1" or "0").</param>
/// <param name="Search">Part of the code or the name.</param>
public sealed record ListCartonTypesQuery(GridRequest Grid, string? IsActive, string? Search) : IQuery<GridResult<CartonTypeDto>>;
