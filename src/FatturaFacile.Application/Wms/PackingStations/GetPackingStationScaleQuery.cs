// <copyright file="GetPackingStationScaleQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PackingStations;

/// <summary>
/// Reads the scale of a packing station ("GET /api/v1/wms/packing/stations/{id}/scale"): a "network_tcp" station is read live and remembers the weight.
/// </summary>
/// <param name="PackingStationId">The station.</param>
public sealed record GetPackingStationScaleQuery(Guid PackingStationId) : IQuery<ScaleReadingDto>;
