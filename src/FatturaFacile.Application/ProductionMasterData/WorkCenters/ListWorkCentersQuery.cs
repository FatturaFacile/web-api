// <copyright file="ListWorkCentersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.WorkCenters;

/// <summary>Lists the work centers.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">The status.</param>
public sealed record ListWorkCentersQuery(GridRequest Grid, string? Status) : IQuery<GridResult<WorkCenterDto>>;
