// <copyright file="GetPlantAssetHistoryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Assets;

/// <summary>Reads the maintenance history of an asset.</summary>
/// <param name="AssetId">The asset.</param>
public sealed record GetPlantAssetHistoryQuery(Guid AssetId) : IRequest<PlantAssetHistoryDto>;
