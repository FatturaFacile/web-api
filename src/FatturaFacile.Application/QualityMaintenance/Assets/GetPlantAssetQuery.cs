// <copyright file="GetPlantAssetQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.QualityMaintenance.Assets;

/// <summary>Reads the plant profile of an asset.</summary>
/// <param name="AssetId">The asset.</param>
public sealed record GetPlantAssetQuery(Guid AssetId) : IRequest<PlantAssetDto>;
