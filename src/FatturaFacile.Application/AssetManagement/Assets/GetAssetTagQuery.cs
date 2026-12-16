// <copyright file="GetAssetTagQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Assets;

/// <summary>Reads the tag data of an asset.</summary>
/// <param name="Id">The asset.</param>
public sealed record GetAssetTagQuery(Guid Id) : IQuery<AssetTagDto>;
