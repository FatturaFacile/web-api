// <copyright file="GetAssetHistoryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Lifecycle;

/// <summary>Reads the latest transfers, valuations, improvements and disposals of an asset.</summary>
/// <param name="AssetId">The asset.</param>
public sealed record GetAssetHistoryQuery(Guid AssetId) : IQuery<AssetHistoryDto>;
