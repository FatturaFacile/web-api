// <copyright file="ListManifestsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.Manifests;

/// <summary>
/// Lists carrier manifests, newest first.
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="WarehouseId">The warehouse filter.</param>
/// <param name="ShippingCarrierId">The carrier filter.</param>
/// <param name="Status">The state filter.</param>
public sealed record ListManifestsQuery(GridRequest Grid, string? WarehouseId, string? ShippingCarrierId, string? Status) : IQuery<GridResult<ManifestDto>>;
