// <copyright file="GetPickingLookupsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.Lookups;

/// <summary>
/// Reads the lookups of the picking forms ("GET /api/v1/wms/picking/lookups").
/// </summary>
public sealed record GetPickingLookupsQuery : IQuery<PickingLookupsDto>;
