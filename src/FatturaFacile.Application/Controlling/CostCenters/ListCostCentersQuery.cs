// <copyright file="ListCostCentersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.CostCenters;

/// <summary>Lists the cost centers by code, a page at a time.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListCostCentersQuery(GridRequest Grid) : IQuery<GridResult<CostCenterDto>>;
