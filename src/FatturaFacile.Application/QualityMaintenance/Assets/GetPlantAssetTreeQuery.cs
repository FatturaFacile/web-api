// <copyright file="GetPlantAssetTreeQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Assets;

/// <summary>Lists the plant assets nested by parent.</summary>
/// <param name="Filters">The filters.</param>
public sealed record GetPlantAssetTreeQuery(PlantAssetFilters Filters) : IRequest<IReadOnlyList<PlantAssetDto>>;
