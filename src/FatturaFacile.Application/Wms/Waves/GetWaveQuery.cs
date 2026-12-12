// <copyright file="GetWaveQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.Waves;

/// <summary>
/// Gets a WMS wave ("GET /api/v1/wms/waves/{id}").
/// </summary>
/// <param name="WaveId">The wave.</param>
public sealed record GetWaveQuery(Guid WaveId) : IQuery<WaveDto>;
