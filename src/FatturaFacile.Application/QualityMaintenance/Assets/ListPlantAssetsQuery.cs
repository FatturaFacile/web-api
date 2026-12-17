// <copyright file="ListPlantAssetsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Assets;

/// <summary>Lists the plant assets.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Filters">The filters.</param>
public sealed record ListPlantAssetsQuery(GridRequest Grid, PlantAssetFilters Filters) : IRequest<GridResult<PlantAssetDto>>;
