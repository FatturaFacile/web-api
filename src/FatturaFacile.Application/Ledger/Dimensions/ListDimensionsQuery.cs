// <copyright file="ListDimensionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Dimensions;

/// <summary>
/// Lists the cost centers or the profit centers of the tenant by code (Laravel "DimensionController@indexCostCenters" and
/// "@indexProfitCenters").
/// </summary>
/// <param name="Kind">The kind of dimension.</param>
/// <param name="Grid">The grid request.</param>
/// <param name="IsActive">When set, only the centers with this active flag.</param>
public sealed record ListDimensionsQuery(DimensionKind Kind, GridRequest Grid, bool? IsActive = null) : IQuery<GridResult<DimensionDto>>;
