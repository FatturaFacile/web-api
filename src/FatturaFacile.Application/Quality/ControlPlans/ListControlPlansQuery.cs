// <copyright file="ListControlPlansQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Quality.ControlPlans;

/// <summary>Lists the control plans.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Stage">The trigger stage.</param>
/// <param name="ProductId">The product.</param>
/// <param name="ProductCategoryId">The product category.</param>
/// <param name="Active">The active flag.</param>
/// <param name="Search">A part of the code or name.</param>
public sealed record ListControlPlansQuery(GridRequest Grid, string? Stage, Guid? ProductId, Guid? ProductCategoryId, bool? Active, string? Search) : IRequest<GridResult<ControlPlanDto>>;
