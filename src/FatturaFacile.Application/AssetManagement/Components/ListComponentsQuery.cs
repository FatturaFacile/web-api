// <copyright file="ListComponentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Components;

/// <summary>Lists the components of an asset by code, at most 200 (Laravel "AssetOperationsController::components").</summary>
/// <param name="AssetId">The asset.</param>
public sealed record ListComponentsQuery(Guid AssetId) : IQuery<IReadOnlyList<AssetComponentDto>>;
