// <copyright file="ListBudgetActualVolumesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.Actuals;

/// <summary>Lists the actual volumes.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Filter">The filter.</param>
public sealed record ListBudgetActualVolumesQuery(GridRequest Grid, BudgetActualVolumeFilter Filter) : IQuery<GridResult<BudgetActualVolumeDto>>;
