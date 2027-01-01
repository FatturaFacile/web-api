// <copyright file="ListMatrixItemsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The list matrix items query.</summary>
/// <param name="WarehouseId">The warehouse id.</param>
/// <param name="Quadrant">The quadrant.</param>
/// <param name="Search">The search.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The per page.</param>
public sealed record ListMatrixItemsQuery(Guid? WarehouseId, string? Quadrant, string? Search, int? Page, int? PerPage) : IRequest<GridPagedResult<ClassificationDto>>;
