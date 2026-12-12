// <copyright file="GetPackingStationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PackingStations;

/// <summary>
/// Reads a packing station ("GET /api/v1/wms/packing/stations/{id}").
/// </summary>
/// <param name="PackingStationId">The station.</param>
public sealed record GetPackingStationQuery(Guid PackingStationId) : IQuery<PackingStationDto>;
